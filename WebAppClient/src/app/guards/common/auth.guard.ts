import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { CustomToastrService, ToastrMessageType, ToastrPosition } from '../../services/ui/custom-toastr.service';
import { NgxSpinnerService } from 'ngx-spinner';
import { SpinnerType } from '../../base/base.component';
import { AuthService } from '../../services/common/auth.service';

export const authGuard: CanActivateFn = async (route, state) => {

  const router: Router = inject(Router);
  const toastrService: CustomToastrService = inject(CustomToastrService);
  const spinner: NgxSpinnerService = inject(NgxSpinnerService);
  const authService: AuthService = inject(AuthService);

  spinner.show(SpinnerType.BallAtom);

  try {
    authService.identityCheck();

    if (authService.isAuthenticated) return true;

    toastrService.message("Please log in to continue.", "Unauthorized Access!", {
      messageType: ToastrMessageType.Warning,
      position: ToastrPosition.TopRight
    });

    return router.createUrlTree(['/login'], {
      queryParams: { returnUrl: state.url }
    });
  } finally {
    spinner.hide(SpinnerType.BallAtom);
  }
};
