import { Injectable } from '@angular/core';
import { HttpClientService } from '../http-client.service';
import { CustomToastrService, ToastrMessageType, ToastrPosition } from '../../ui/custom-toastr.service';
import { BehaviorSubject, firstValueFrom, Observable, Subject, takeUntil } from 'rxjs';
import { TokenResponse } from '../../../contracts/token/tokenResponse';
import { SocialAuthService, SocialUser } from '@abacritt/angularx-social-login';
import { IdentityCheck } from '../../../contracts/auth/identity_check';
import { SilentRefreshService } from '../silent-refresh.service';
import { Router } from '@angular/router';
import { AuthService } from '../auth.service';
import { Log_Out_Response } from '../../../contracts/auth/log_out';
import { AuthorizationEndpointService } from './authorization-endpoint.service';
import { HttpErrorResponse } from '@angular/common/http';
import { ElementAccessControlService } from '../element-access-control.service';
import { MatDialog } from '@angular/material/dialog';

declare var $: any;

@Injectable({
  providedIn: 'root'
})
export class UserAuthService {
  private _isAdmin: boolean;
  private _username: string;
  private _userId: string;
  private isAdminSubject = new BehaviorSubject<boolean>(null);
  private _accessibleMenus: string[] = [];
  private lifecycle = 0;
  private loggedOut = false;
  private cancelAuthRequests = new Subject<void>();
  private refreshRequest: Promise<boolean> | null = null;
  private logoutRequest: Promise<Log_Out_Response | undefined> | null = null;
  private expirationTimer: ReturnType<typeof setTimeout> | null = null;
  private retryTimer: ReturnType<typeof setTimeout> | null = null;
  private refreshRetries = 0;

  // GET-SET Sidebar Menu Items Info
  get accessibleMenus(): string[] {
    return this._accessibleMenus;
  }
  setAccessibleMenus(menus: string[]) {
    this._accessibleMenus = menus;
  }

  // GET-SET isAdmin Info - USED BY INTERCEPTOR
  get isAdmin$(): Observable<boolean> {
    return this.isAdminSubject.asObservable();
  }
  setIsAdmin$(value: boolean) {
    this.isAdminSubject.next(value);
  }

  // GET-SET userId - USED BY whole app
  get isAdmin(): boolean {
    return this._isAdmin;
  }
  setIsAdmin(value: boolean) {
    this._isAdmin = value;
  }

  // GET-SET userId
  get userId(): string {
    return this._userId;
  }
  setUserId(value: string) {
    this._userId = value;
  }

  // GET-SET username
  get username(): string {
    return this._username;
  }
  setUsername(value: string) {
    this._username = value;
  }

  constructor(
    private httpClientService: HttpClientService,
    private toastrService: CustomToastrService,
    private silentRefreshService: SilentRefreshService,
    private router: Router,
    public authService: AuthService,
    private socialAuthService: SocialAuthService,
    private authorizationEndpointService: AuthorizationEndpointService,
    private elementAccessControlService: ElementAccessControlService,
    private dialog: MatDialog
  ) {
    this.silentRefreshService.refreshNeeded$.subscribe(() => {
      this.refreshTokenLogin();
    });
    authService.identityCheck();
  }

  // Called by APP_INITIALIZER to fetch authorization-required sidebar menu items.
  async preloadAccessibleMenus(): Promise<void> {
    const lifecycle = this.lifecycle;
    const menus = await this.authorizationEndpointService.fetchAccessibleMenus();
    if (this.isCurrent(lifecycle)) this.setAccessibleMenus(menus);
  }

  // Internal Login
  async login(usernameOrEmail: string, password: string, callBackFunction?: () => void): Promise<any> {
    const lifecycle = await this.beginLogin();
    let authenticated = false;
    const observable: Observable<any | TokenResponse> = this.httpClientService.post<any | TokenResponse>({
      controller: "auth",
      action: "login"
    }, { usernameOrEmail, password });

    await firstValueFrom(observable.pipe(takeUntil(this.cancelAuthRequests)), { defaultValue: null });
    if (!this.isCurrent(lifecycle)) return;

    await this.identityCheck(async state => {
      if (!this.isCurrent(lifecycle)) return;
      if (state.isAuthenticated) {
        if (state.isAdmin) {
          await this.preloadAccessibleMenus();
          if (!this.isCurrent(lifecycle)) return;
          await this.elementAccessControlService.preloadPermissions(this.userId);
          if (!this.isCurrent(lifecycle)) return;
        }
        this.toastrService.message("You have successfully logged in.", "Welcome Back!", {
          messageType: ToastrMessageType.Success,
          position: ToastrPosition.TopRight
        });
        authenticated = true;
      } else {
        this.toastrService.message("Login failed due to invalid token.", "Login Failed!", {
          messageType: ToastrMessageType.Error,
          position: ToastrPosition.TopRight
        });
      }
    });
    if (authenticated && this.isCurrent(lifecycle)) callBackFunction?.();
  }

  // Callback callers (including APP_INITIALIZER) always receive a settled result.
  async identityCheck(callBackFunction?: (state: IdentityCheck) => void | Promise<void>): Promise<void> {
    const lifecycle = this.lifecycle;
    let state = this.failedIdentity();
    try {
      if (this.isCurrent(lifecycle)) {
        const result = await firstValueFrom(this.identityCheck$().pipe(takeUntil(this.cancelAuthRequests)));
        if (this.isCurrent(lifecycle)) {
          this.applyIdentity(result);
          if (this.isCurrent(lifecycle)) state = result;
        }
      }
    } catch (error) {
      if (this.isCurrent(lifecycle) && (this.isAuthRejection(error) || !this.hasKnownSession())) {
        this.clearLocalSession();
      } else if (this.isCurrent(lifecycle)) {
        this.ensureExpirationTimer();
      }
      // A failed check is not proof that a still-valid known session ended.
    }
    await callBackFunction?.(state);
  }

  // Used by Resolver
  identityCheck$(): Observable<IdentityCheck> {
    return this.httpClientService.get<IdentityCheck>({
      controller: "auth",
      action: "identity-check"
    });
  }

  checkPageAccess(url: string): Observable<any> {
    return this.httpClientService.get({
      controller: 'authorization',
      action: 'check-access',
      queryString: `url=${encodeURIComponent(url)}`
    });
  }

  // All callers in this tab share one refresh, including its identity check.
  refreshTokenLogin(callBackFunction?: (state: boolean) => void): Promise<boolean> {
    if (!this.refreshRequest) {
      if (this.loggedOut || this.logoutRequest) {
        callBackFunction?.(false);
        return Promise.resolve(false);
      }
      const lifecycle = this.lifecycle;
      const request = this.performRefresh(lifecycle).finally(() => {
        if (this.refreshRequest === request) this.refreshRequest = null;
      });
      this.refreshRequest = request;
    }
    return this.refreshRequest.then(state => {
      callBackFunction?.(state);
      return state;
    });
  }

  private async performRefresh(lifecycle: number): Promise<boolean> {
    this.stopRetry();
    try {
      await firstValueFrom(this.httpClientService.post<unknown>({
        controller: 'auth', action: 'refresh-token-login', withCredentials: true
      }, {}).pipe(takeUntil(this.cancelAuthRequests)));
      if (!this.isCurrent(lifecycle)) return false;

      const state = await firstValueFrom(this.identityCheck$().pipe(takeUntil(this.cancelAuthRequests)));
      if (!this.isCurrent(lifecycle)) return false;
      this.applyIdentity(state, true);
      this.refreshRetries = 0;
      return this.isCurrent(lifecycle) && state.isAuthenticated;
    } catch (error) {
      if (!this.isCurrent(lifecycle)) return false;
      if (this.isAuthRejection(error) || !this.hasKnownSession()) {
        this.expireSession();
      } else {
        this.ensureExpirationTimer();
        if (!(error instanceof HttpErrorResponse) || (error.status !== 0 && error.status < 500)) return false;
        // Keep the known expiry, and retry at most twice without an immediate timer loop.
        if (this.refreshRetries++ < 2) {
          this.retryTimer = setTimeout(() => {
            this.retryTimer = null;
            if (this.isCurrent(lifecycle)) void this.refreshTokenLogin();
          }, 2000);
        }
      }
      return false;
    }
  }

  // External Login - Google
  async googleLogin(user: SocialUser, callBackFunction?: () => void): Promise<any> {
    const lifecycle = await this.beginLogin();
    let authenticated = false;
    const observable: Observable<any> = this.httpClientService.post({
      controller: "auth",
      action: "google-login"
    }, user);

    await firstValueFrom(observable.pipe(takeUntil(this.cancelAuthRequests)), { defaultValue: null });
    if (!this.isCurrent(lifecycle)) return;

    await this.identityCheck(async state => {
      if (!this.isCurrent(lifecycle)) return;
      if (state.isAuthenticated) {
        if (state.isAdmin) {
          await this.preloadAccessibleMenus();
          if (!this.isCurrent(lifecycle)) return;
          await this.elementAccessControlService.preloadPermissions(this.userId);
          if (!this.isCurrent(lifecycle)) return;
        }
        this.toastrService.message("Google login has been successful.", "Successfully Logged In!", {
          messageType: ToastrMessageType.Success,
          position: ToastrPosition.BottomRight
        });
        authenticated = true;
      } else {
        this.toastrService.message("Google login failed.", "Login Error", {
          messageType: ToastrMessageType.Error,
          position: ToastrPosition.BottomRight
        });
      }
    });
    if (authenticated && this.isCurrent(lifecycle)) callBackFunction?.();
  }

  // External Login - Facebook
  async facebookLogin(user: SocialUser, callBackFunction?: () => void): Promise<any> {
    const lifecycle = await this.beginLogin();
    let authenticated = false;
    const observable: Observable<any> = this.httpClientService.post({
      controller: "auth",
      action: "facebook-login"
    }, user);

    await firstValueFrom(observable.pipe(takeUntil(this.cancelAuthRequests)), { defaultValue: null });
    if (!this.isCurrent(lifecycle)) return;

    await this.identityCheck(async state => {
      if (!this.isCurrent(lifecycle)) return;
      if (state.isAuthenticated) {
        if (state.isAdmin) {
          await this.preloadAccessibleMenus();
          if (!this.isCurrent(lifecycle)) return;
          await this.elementAccessControlService.preloadPermissions(this.userId);
          if (!this.isCurrent(lifecycle)) return;
        }
        this.toastrService.message("Facebook login has been successful.", "Successfully Logged In!", {
          messageType: ToastrMessageType.Success,
          position: ToastrPosition.BottomRight
        });
        authenticated = true;
      } else {
        this.toastrService.message("Facebook login failed.", "Login Error", {
          messageType: ToastrMessageType.Error,
          position: ToastrPosition.BottomRight
        });
      }
    });
    if (authenticated && this.isCurrent(lifecycle)) callBackFunction?.();
  }

  // Stop local work immediately; all concurrent callers share the server request.
  logout(callback?: (response?: Log_Out_Response) => void): Promise<void> {
    if (!this.logoutRequest) {
      this.clearLocalSession();
      const request = this.performLogout().finally(() => {
        if (this.logoutRequest === request) this.logoutRequest = null;
      });
      this.logoutRequest = request;
    }
    return this.logoutRequest.then(response => { callback?.(response); });
  }

  private async performLogout(): Promise<Log_Out_Response | undefined> {
    let response: Log_Out_Response | undefined;
    try {
      response = await firstValueFrom(this.httpClientService.post<Log_Out_Response>({
        controller: 'auth', action: 'logout', withCredentials: true
      }, {}));
    } catch (error) {
      console.error('Logout failed:', error);
      this.toastrService.message('Server logout could not be confirmed. Please try again.', 'Logout Error', {
        messageType: ToastrMessageType.Warning, position: ToastrPosition.TopLeft
      });
    } finally {
      try {
        await this.socialAuthService.signOut();
      } catch (error) {
        // Provider logout must not interrupt local cleanup or navigation callbacks.
        console.warn('Social provider logout did not complete.');
      }
      this.dialog.closeAll();
      $('.modal').modal('hide');
    }
    return response;
  }

  private async beginLogin(): Promise<number> {
    if (this.logoutRequest) await this.logoutRequest;
    this.lifecycle++;
    this.cancelAuthRequests.next();
    this.stopTimers();
    this.elementAccessControlService.clearPermissions();
    this.refreshRequest = null;
    this.refreshRetries = 0;
    this.loggedOut = false;
    return this.lifecycle;
  }

  private isCurrent(lifecycle: number): boolean {
    return lifecycle === this.lifecycle && !this.loggedOut;
  }

  private hasKnownSession(): boolean {
    const expiration = new Date(localStorage.getItem('accessTokenExpiration') || '').getTime();
    return Number.isFinite(expiration) && expiration > Date.now();
  }

  private isAuthRejection(error: unknown): boolean {
    return error instanceof HttpErrorResponse && (error.status === 401 || error.status === 403);
  }

  private failedIdentity(): IdentityCheck {
    return { userId: null, username: null, isAuthenticated: false,
      expiration: null, refreshBeforeTime: null, isAdmin: null };
  }

  private applyIdentity(state: IdentityCheck, fromRefresh = false): void {
    if (!state.isAuthenticated) {
      this.clearLocalSession();
      return;
    }
    this.setIsAdmin$(state.isAdmin);
    this.setIsAdmin(state.isAdmin);
    this.setUserId(state.userId);
    this.setUsername(state.username);
    if (this.expirationTimer === null ||
        localStorage.getItem('accessTokenExpiration') !== state.expiration.toString()) {
      this.scheduleSession(state, fromRefresh);
    }
  }

  private scheduleSession(state: IdentityCheck, fromRefresh: boolean): void {
    this.stopTimers();
    const remaining = new Date(state.expiration).getTime() - Date.now();
    if (!Number.isFinite(remaining) || remaining <= 0) {
      this.expireSession();
      return;
    }
    localStorage.setItem('accessTokenExpiration', state.expiration.toString());
    localStorage.setItem('refreshBeforeTime', state.refreshBeforeTime.toString());
    this.authService.identityCheck();
    this.ensureExpirationTimer();
    if (!fromRefresh || remaining > Number(state.refreshBeforeTime) * 1000) {
      this.silentRefreshService.start();
    }
  }

  private ensureExpirationTimer(): void {
    if (this.expirationTimer !== null) return;
    const remaining = new Date(localStorage.getItem('accessTokenExpiration') || '').getTime() - Date.now();
    if (!Number.isFinite(remaining) || remaining <= 0) {
      this.expireSession();
      return;
    }
    const lifecycle = this.lifecycle;
    this.expirationTimer = setTimeout(() => {
      this.expirationTimer = null;
      if (this.isCurrent(lifecycle)) this.expireSession();
    }, remaining);
  }

  private stopRetry(): void {
    if (this.retryTimer !== null) clearTimeout(this.retryTimer);
    this.retryTimer = null;
  }

  private stopTimers(): void {
    this.silentRefreshService.stop();
    this.stopRetry();
    if (this.expirationTimer !== null) clearTimeout(this.expirationTimer);
    this.expirationTimer = null;
  }

  private clearLocalSession(): void {
    this.loggedOut = true;
    this.lifecycle++;
    this.cancelAuthRequests.next();
    this.stopTimers();
    this.refreshRequest = null;
    this.refreshRetries = 0;
    localStorage.removeItem('accessTokenExpiration');
    localStorage.removeItem('refreshBeforeTime');
    this.authService.identityCheck();
    this.setUserId(null);
    this.setUsername(null);
    this.setIsAdmin(false);
    this.setIsAdmin$(false);
    this.setAccessibleMenus([]);
    this.elementAccessControlService.clearPermissions();
  }

  private expireSession(): void {
    this.clearLocalSession();
    const url = this.router.url;
    if (url.startsWith('/admin')) {
      void this.router.navigate(['/login'], { queryParams: { returnUrl: url } });
    } else {
      void this.router.navigate([url]);
    }
  }

  // Password Reset Request
  async passwordReset(email: string, callBackFunction?: () => void) {

    const observable: Observable<any> = this.httpClientService.post({
      controller: "auth",
      action: "password-reset"
    }, email);

    await firstValueFrom(observable);
    callBackFunction();
  }

  // Verify Reset Token
  async verifyResetToken(resetToken: string, userId: string, callBackFunction?: () => void): Promise<boolean> {
    const observable: Observable<any> = this.httpClientService.post({
      controller: "auth",
      action: "verify-reset-token"
    }, {
      resetToken: resetToken,
      userId: userId
    });

    const state = await firstValueFrom(observable);
    callBackFunction();
    return state?.state === true;
  }
}
