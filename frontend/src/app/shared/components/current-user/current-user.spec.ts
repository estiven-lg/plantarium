import { signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AuthServices, User } from '@features/auth/services/auth.service';
import { vi } from 'vitest';
import { CurrentUser } from './current-user';

describe('CurrentUser', () => {
  let component: CurrentUser;
  let fixture: ComponentFixture<CurrentUser>;
  let isLoggedInSignal: ReturnType<typeof signal<boolean>>;
  let userSignal: ReturnType<typeof signal<User | null>>;
  let logoutSpy: ReturnType<typeof vi.fn>;

  beforeEach(async () => {
    isLoggedInSignal = signal(false);
    userSignal = signal<User | null>(null);
    logoutSpy = vi.fn();

    await TestBed.configureTestingModule({
      imports: [CurrentUser],
      providers: [
        provideRouter([]),
        {
          provide: AuthServices,
          useValue: {
            isLoggedIn: isLoggedInSignal.asReadonly(),
            user: userSignal.asReadonly(),
            logout: logoutSpy,
          },
        },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(CurrentUser);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should show sign-in link when there is no user', () => {
    const link: HTMLAnchorElement | null =
      fixture.nativeElement.querySelector('a[href="/auth/sign-in"]');
    expect(link).toBeTruthy();
    expect(link?.textContent).toContain('Iniciar sesión');
  });

  it('should open dropdown menu with Mi usuario and Cerrar sesión when clicked', () => {
    userSignal.set({ id: '1', username: 'estiven', email: 'estiven@plantarium.dev' });
    isLoggedInSignal.set(true);
    fixture.detectChanges();

    const trigger: HTMLButtonElement | null = fixture.nativeElement.querySelector(
      'button[aria-haspopup="menu"]',
    );
    expect(trigger).toBeTruthy();
    expect(trigger?.textContent).toContain('estiven');
    expect(fixture.nativeElement.querySelector('[role="menu"]')).toBeNull();

    trigger?.click();
    fixture.detectChanges();

    const menu: HTMLElement | null = fixture.nativeElement.querySelector('[role="menu"]');
    expect(menu).toBeTruthy();
    expect(menu?.textContent).toContain('estiven@plantarium.dev');
    expect(menu?.textContent).toContain('Mi usuario');
    expect(menu?.textContent).toContain('Cerrar sesión');

    const menuItems = Array.from(
      fixture.nativeElement.querySelectorAll('[role="menuitem"]'),
    ) as HTMLButtonElement[];
    const logoutItem = menuItems.find((item) => item.textContent?.includes('Cerrar sesión'));
    expect(logoutItem).toBeTruthy();

    logoutItem?.click();
    fixture.detectChanges();

    expect(logoutSpy).toHaveBeenCalledTimes(1);
    expect(fixture.nativeElement.querySelector('[role="menu"]')).toBeNull();
  });
});
