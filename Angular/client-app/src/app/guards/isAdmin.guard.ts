import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';
import { catchError, map, of } from 'rxjs';
import { Toast, ToastrService } from 'ngx-toastr';
import { AuthStoreService } from '../features/auth/services/stores/auth.store.service';

export function roleGuardWrapper(roles: string[]) {
  const guard: CanActivateFn = (route, state) => {
    const authService = inject(AuthStoreService);

    return authService.getAuthState().pipe(
      map((user) => {
        return !!user && roles.every((role) => user.roles.includes(role));
      }),
      catchError((error) => {
        return of(false);
      }),
    );
  };

  return guard;
}
