import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { SessionService } from './session.service';

/** Adds the signed-in user's id to every API call (stand-in for a bearer token). */
export const userIdInterceptor: HttpInterceptorFn = (request, next) => {
  const user = inject(SessionService).currentUser();
  if (!user) {
    return next(request);
  }

  return next(request.clone({ setHeaders: { 'X-User-Id': String(user.userId) } }));
};
