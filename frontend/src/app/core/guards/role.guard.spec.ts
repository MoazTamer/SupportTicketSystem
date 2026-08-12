import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { roleGuard } from './role.guard';

describe('roleGuard', () => {
  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: Router, useValue: { createUrlTree: (commands: any[]) => ({ commands }) } }
      ]
    });
  });

  afterEach(() => localStorage.clear());

  it('allows access when the user has one of the allowed roles', () => {
    localStorage.setItem('stms_user', JSON.stringify({ id: 1, firstName: 'A', lastName: 'B', email: 'a@b.com', role: 'Admin' }));

    const guard = roleGuard('Admin', 'SupportAgent');
    const result = TestBed.runInInjectionContext(() => guard({} as any, {} as any));

    expect(result).toBeTrue();
  });

  it('redirects to /forbidden when the user role is not allowed', () => {
    localStorage.setItem('stms_user', JSON.stringify({ id: 1, firstName: 'A', lastName: 'B', email: 'a@b.com', role: 'Customer' }));

    const guard = roleGuard('Admin');
    const result = TestBed.runInInjectionContext(() => guard({} as any, {} as any)) as any;

    expect(result.commands).toEqual(['/forbidden']);
  });

  it('redirects to /forbidden when there is no logged-in user at all', () => {
    const guard = roleGuard('Admin');
    const result = TestBed.runInInjectionContext(() => guard({} as any, {} as any)) as any;

    expect(result.commands).toEqual(['/forbidden']);
  });
});
