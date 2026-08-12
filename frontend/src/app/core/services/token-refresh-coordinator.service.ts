import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable, filter, take } from 'rxjs';
import { AuthService } from './auth.service';

@Injectable({ providedIn: 'root' })
export class TokenRefreshCoordinator {
  private refreshing = false;
  private readonly newTokenSubject = new BehaviorSubject<string | null>(null);

  constructor(private authService: AuthService) {}

  isRefreshing(): boolean {
    return this.refreshing;
  }

  startRefresh(): Observable<import('../models').AuthResponse> {
    this.refreshing = true;
    this.newTokenSubject.next(null);
    return this.authService.refresh();
  }

  completeRefresh(accessToken: string): void {
    this.refreshing = false;
    this.newTokenSubject.next(accessToken);
  }

  failRefresh(): void {
    this.refreshing = false;
    this.newTokenSubject.next(null);
  }

  waitForNewToken(): Observable<string> {
    return this.newTokenSubject.pipe(
      filter((token): token is string => token !== null),
      take(1)
    );
  }
}
