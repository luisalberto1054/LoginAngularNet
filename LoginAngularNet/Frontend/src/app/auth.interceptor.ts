import { HttpInterceptorFn } from '@angular/common/http';

// This interceptor exists to keep the code scalable. For now, it just passes through.
export const authInterceptor: HttpInterceptorFn = (req, next) => {
  return next(req);
};
