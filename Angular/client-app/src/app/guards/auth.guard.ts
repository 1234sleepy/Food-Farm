import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';
import { catchError, map, of } from 'rxjs';
import { Toast, ToastrService } from 'ngx-toastr';
import { AuthStoreService } from '../features/auth/services/stores/auth.store.service';

export const authGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthStoreService);
  const toastr = inject(ToastrService);
  const roater = inject(Router);

  return authService.getAuthState().pipe(
    map((user) => {
      console.log('Guard works');
      if (user) {
        return true;
      } else {
        toastr.error('You are not logged in');
        return false;
      }
    }),
    catchError((error) => {
      console.log('Guard error');
      roater.navigateByUrl('/main');
      return of(false);
    }),
  );
};
