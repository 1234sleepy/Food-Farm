import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';
import { map } from 'rxjs';
import { Toast, ToastrService } from 'ngx-toastr';
import { AuthStoreService } from '../features/auth/services/stores/auth.store.service';

export const isAdminGuard: CanActivateFn = (route, state) => {
  const accountService = inject(AuthStoreService);
  const toastr = inject(ToastrService);
  const roater = inject(Router);

  return accountService.getAuthState().pipe(
    map((user) => {
      if (user && user.role === 'Admin') {
        return true;
      } else {
        toastr.error('You are not an admin');
        return false;
      }
    }),
  );
};
