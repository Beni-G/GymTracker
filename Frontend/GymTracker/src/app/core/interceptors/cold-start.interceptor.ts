import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { finalize } from 'rxjs';
import { BackendStatusService } from '../services/backend-status.service';
import { environment } from '../../../environments/environment';

export const coldStartInterceptor: HttpInterceptorFn = (req, next) => {
  if (!req.url.startsWith(environment.apiBaseUrl)) {
    return next(req);
  }

  const status = inject(BackendStatusService);
  status.requestStarted();

  return next(req).pipe(
    finalize(() => status.requestFinished()),
  );
};