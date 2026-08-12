import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { authGuard } from './auth.guard';
import { AuthService } from '../services/auth.service';

describe('authGuard', () => {
  let router: Router;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), { provide: Router, useValue: { createUrlTree: (commands: any[], extras: any) => ({ commands, extras }) } }]
    });
    router = TestBed.inject(Router);
  });

  afterEach(() => localStorage.clear());

  it('allows navigation when authenticated', () => {
    localStorage.setItem('stms_user', JSON.stringify({ id: 1, firstName: 'A', lastName: 'B', email: 'a@b.com', role: 'Admin' }));
    localStorage.setItem('stms_access_token', 'token');

    const result = TestBed.runInInjectionContext(() =>
      authGuard({} as any, { url: '/tickets' } as any)
    );

    expect(result).toBeTrue();
  });

  it('redirects to /login with returnUrl when NOT authenticated', () => {
    const result = TestBed.runInInjectionContext(() =>
      authGuard({} as any, { url: '/tickets/5' } as any)
    ) as any;

    expect(result.commands).toEqual(['/login']);
    expect(result.extras.queryParams.returnUrl).toBe('/tickets/5');
  });
});
