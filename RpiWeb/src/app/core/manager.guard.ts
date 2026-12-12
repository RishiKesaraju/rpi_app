import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { SessionService } from './session.service';

/** Only managers may open the team pages. Employees are sent to their own goals. The API enforces this too. */
export const managerGuard: CanActivateFn = () => {
  const session = inject(SessionService);
  const router = inject(Router);

  if (!session.isSignedIn()) {
    return router.createUrlTree(['/login']);
  }

  return session.currentUser()?.isManager ? true : router.createUrlTree(['/goals']);
};
