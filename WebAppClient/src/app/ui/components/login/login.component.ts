import { Location } from '@angular/common';
import { AfterViewInit, Component, OnInit } from '@angular/core';
import { BaseComponent, SpinnerType } from '../../../base/base.component';
import { NgxSpinnerService } from 'ngx-spinner';
import { AuthService } from '../../../services/common/auth.service';
import { ActivatedRoute, Router } from '@angular/router';
import { FormBuilder, FormGroup } from '@angular/forms';
import { UserLogin } from '../../../entities/user-login';
import { FacebookLoginProvider, GoogleLoginProvider, SocialAuthService, SocialUser } from '@abacritt/angularx-social-login';
import { UserAuthService } from '../../../services/common/models/user-auth.service';
import { environment } from '../../../../environments/environment';

declare const bootstrap: any;

@Component({
  selector: 'app-login',
  standalone: false,
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss'
})
export class LoginComponent extends BaseComponent implements OnInit, AfterViewInit {

  user: Promise<SocialUser>;
  googleEnabled = !!environment.googleClientId;
  facebookEnabled = !!environment.facebookClientId;
  private loginAttempt = 0;

  constructor(
    private location: Location,
    private formBuilder: FormBuilder,
    private userAuthService: UserAuthService,
    spinner: NgxSpinnerService,
    private authService: AuthService,
    private activatedRoute: ActivatedRoute,
    private router: Router,
    private socialAuthService: SocialAuthService
  ) {
    super(spinner);
  }

  goBack() {
    this.location.back();
  }

  form: FormGroup;

  ngAfterViewInit(): void {
    document.querySelectorAll('[data-bs-toggle="tooltip"]')
      .forEach((el: any) => new bootstrap.Tooltip(el));
  }
  ngOnInit(): void {
    this.form = this.formBuilder.group({
      usernameOrEmail: [""],
      password: [""]
    });

    // Google Login
    this.user = this.socialAuthService.signIn(GoogleLoginProvider.PROVIDER_ID);
    this.socialAuthService.authState.subscribe(async (user) => {
      if (user) {
        const attempt = ++this.loginAttempt;
        this.showSpinner(SpinnerType.BallAtom);

        try {
          await this.userAuthService.googleLogin(user, () => {
            if (attempt !== this.loginAttempt) return;
            this.authService.identityCheck();
            const returnUrl = this.activatedRoute.snapshot.queryParamMap.get('returnUrl');
            if (returnUrl)
              this.router.navigate([returnUrl]);
            else
              this.goBack();
          });
        } finally {
          if (attempt === this.loginAttempt) this.hideSpinner(SpinnerType.BallAtom);
        }
      }
    });
  }

  passwordVisible = false;

  togglePasswordVisibility(): void {
    this.passwordVisible = !this.passwordVisible;
  }

  // Internal Login
  async onSubmit(user: UserLogin) {
    const attempt = ++this.loginAttempt;
    this.showSpinner(SpinnerType.BallAtom);

    try {
      await this.userAuthService.login(user.usernameOrEmail, user.password, () => {
        if (attempt !== this.loginAttempt) return;
        this.authService.identityCheck();
        const returnUrl = this.activatedRoute.snapshot.queryParamMap.get('returnUrl');

        if (returnUrl != null)
          this.router.navigate([returnUrl]);
        else
          this.router.navigate(["home"]);
      });
    } finally {
      if (attempt === this.loginAttempt) this.hideSpinner(SpinnerType.BallAtom);
    }
  }

  // Facebook Login
  facebookLogin() {
    this.socialAuthService.signIn(FacebookLoginProvider.PROVIDER_ID);
    this.socialAuthService.authState.subscribe(async (user: SocialUser) => {
      if (!user) return;
      const attempt = ++this.loginAttempt;
      this.showSpinner(SpinnerType.BallAtom);

      try {
        await this.userAuthService.facebookLogin(user, () => {
          if (attempt !== this.loginAttempt) return;
          this.authService.identityCheck();
          const returnUrl = this.activatedRoute.snapshot.queryParamMap.get('returnUrl');
          if (returnUrl)
            this.router.navigate([returnUrl]);
          else
            this.goBack();
        });
      } finally {
        if (attempt === this.loginAttempt) this.hideSpinner(SpinnerType.BallAtom);
      }
    });
  }
}
