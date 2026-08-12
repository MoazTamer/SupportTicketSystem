import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, switchMap, throwError } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthService } from '../services/auth.service';
import { NotificationService } from '../services/notification.service';
import { TokenRefreshCoordinator } from '../services/token-refresh-coordinator.service';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const router = inject(Router);
  const notifications = inject(NotificationService);
  const coordinator = inject(TokenRefreshCoordinator);

  const isApiRequest = req.url.startsWith(environment.apiBaseUrl);
  const isAuthEndpoint = req.url.includes('/auth/');

  return next(req).pipe(
    catchError((error: unknown) => {
      if (!(error instanceof HttpErrorResponse) || !isApiRequest) {
        return throwError(() => error);
      }

      if (error.status === 401 && !isAuthEndpoint && authService.getRefreshToken()) {
        if (!coordinator.isRefreshing()) {
          coordinator.startRefresh().subscribe({
            next: (response) => coordinator.completeRefresh(response.accessToken),
            error: () => {
              coordinator.failRefresh();
              authService.logout();
              router.navigate(['/login']);
            }
          });
        }

        return coordinator.waitForNewToken().pipe(
          switchMap((token) => next(req.clone({ setHeaders: { Authorization: `Bearer ${token}` } })))
        );
      }

      if (error.status === 401) {
        authService.logout();
        router.navigate(['/login']);
        return throwError(() => error);
      }

      notifications.showError(extractMessage(error));
      return throwError(() => error);
    })
  );
};

function extractMessage(error: HttpErrorResponse): string {
  const body = error.error;

  if (body?.errors && typeof body.errors === 'object') {
    const messages = Object.values(body.errors).flat() as string[];
    return messages.join(' ');
  }

  if (typeof body?.detail === 'string') return body.detail;
  if (typeof body?.message === 'string') return body.message;
  if (typeof body === 'string' && body.length > 0) return body;

  return `Something went wrong (HTTP ${error.status}). Please try again.`;
}
