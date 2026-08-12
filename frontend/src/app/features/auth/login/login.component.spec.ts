import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { LoginComponent } from './login.component';

describe('LoginComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [LoginComponent],
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])]
    }).compileComponents();
  });

  it('creates the component with an invalid, empty form', () => {
    const fixture = TestBed.createComponent(LoginComponent);
    const component = fixture.componentInstance;

    expect(component).toBeTruthy();
    expect(component.form.valid).toBeFalse();
  });

  it('marks the form valid once a well-formed email and non-empty password are entered', () => {
    const fixture = TestBed.createComponent(LoginComponent);
    const component = fixture.componentInstance;

    component.form.setValue({ email: 'admin@supportdesk.com', password: 'Admin@123' });

    expect(component.form.valid).toBeTrue();
  });

  it('fillDemoAccount() populates the form fields', () => {
    const fixture = TestBed.createComponent(LoginComponent);
    const component = fixture.componentInstance;

    component.fillDemoAccount('customer1@supportdesk.com', 'Customer@123');

    expect(component.form.getRawValue()).toEqual({
      email: 'customer1@supportdesk.com',
      password: 'Customer@123'
    });
  });

  it('does not call login() when submitting an invalid form', () => {
    const fixture = TestBed.createComponent(LoginComponent);
    const component = fixture.componentInstance;
    const authServiceSpy = spyOn((component as any).authService, 'login');

    component.submit();

    expect(authServiceSpy).not.toHaveBeenCalled();
    expect(component.form.touched).toBeTrue();
  });
});
