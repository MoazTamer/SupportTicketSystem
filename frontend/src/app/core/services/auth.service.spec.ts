import { TestBed } from '@angular/core/testing';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { AuthService } from './auth.service';
import { environment } from '../../../environments/environment';
import { AuthResponse } from '../models';

describe('AuthService', () => {
  let service: AuthService;
  let httpMock: HttpTestingController;

  const fakeResponse: AuthResponse = {
    accessToken: 'fake-access-token',
    accessTokenExpiresAtUtc: new Date().toISOString(),
    refreshToken: 'fake-refresh-token',
    user: { id: 1, firstName: 'Sara', lastName: 'Ahmed', email: 'agent1@supportdesk.com', role: 'SupportAgent' }
  };

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service = TestBed.inject(AuthService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
    localStorage.clear();
  });

  it('starts unauthenticated when localStorage is empty', () => {
    expect(service.isAuthenticated()).toBeFalse();
    expect(service.currentUser()).toBeNull();
  });

  it('login() stores tokens and updates currentUser/isAuthenticated', () => {
    service.login({ email: 'agent1@supportdesk.com', password: 'Agent@123' }).subscribe();

    const req = httpMock.expectOne(`${environment.apiBaseUrl}/auth/login`);
    expect(req.request.method).toBe('POST');
    req.flush(fakeResponse);

    expect(service.isAuthenticated()).toBeTrue();
    expect(service.currentUser()?.email).toBe('agent1@supportdesk.com');
    expect(service.getAccessToken()).toBe('fake-access-token');
    expect(service.getRefreshToken()).toBe('fake-refresh-token');
  });

  it('hasRole() reflects the current user role correctly', () => {
    service.login({ email: 'agent1@supportdesk.com', password: 'Agent@123' }).subscribe();
    httpMock.expectOne(`${environment.apiBaseUrl}/auth/login`).flush(fakeResponse);

    expect(service.hasRole('SupportAgent')).toBeTrue();
    expect(service.hasRole('Admin')).toBeFalse();
    expect(service.hasRole('Admin', 'SupportAgent')).toBeTrue();
  });

  it('logout() clears session state even if the server call fails', () => {
    service.login({ email: 'agent1@supportdesk.com', password: 'Agent@123' }).subscribe();
    httpMock.expectOne(`${environment.apiBaseUrl}/auth/login`).flush(fakeResponse);

    service.logout();
    const logoutReq = httpMock.expectOne(`${environment.apiBaseUrl}/auth/logout`);
    logoutReq.flush(null, { status: 500, statusText: 'Server Error' });

    expect(service.isAuthenticated()).toBeFalse();
    expect(service.currentUser()).toBeNull();
    expect(service.getAccessToken()).toBeNull();
  });
});
