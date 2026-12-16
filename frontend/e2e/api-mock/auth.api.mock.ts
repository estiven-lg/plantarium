import { Page, Route } from '@playwright/test';
import { AuthResponse } from '../../src/app/core/api/models';

export interface AuthMockOptions {
  failOnSignIn?: boolean;
  failOnSignUp?: boolean;
}

export async function seedAuthSession(page: Page): Promise<void> {
  await page.addInitScript(() => {
    localStorage.setItem('auth_token', 'e2e-mock-jwt-token');
    localStorage.setItem(
      'auth_user',
      JSON.stringify({
        id: 'user-1',
        username: 'Admin Plantarium',
        email: 'admin@plantarium.local',
      }),
    );
  });
}

const authApiMock = async (page: Page, options?: AuthMockOptions): Promise<void> => {
  await page.route('**/api/auth/**', async (route: Route) => {
    const request = route.request();
    const method = request.method();
    const pathname = new URL(request.url()).pathname.replace(/\/+$/, '');

    if (pathname.endsWith('/api/auth/sign-in') && method === 'POST') {
      if (options?.failOnSignIn) {
        await route.fulfill({
          status: 401,
          contentType: 'application/json',
          body: JSON.stringify({ message: 'Unauthorized' }),
        });
        return;
      }

      const payload = request.postDataJSON() as { email?: string };
      const response: AuthResponse = {
        result: {
          accessToken: 'e2e-mock-jwt-token',
          expiresAt: new Date(Date.now() + 3600_000).toISOString(),
          user: {
            id: 'user-1',
            username: 'Admin Plantarium',
            email: payload.email ?? 'admin@plantarium.local',
          },
        },
        errors: [],
      };

      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify(response),
      });
      return;
    }

    if (pathname.endsWith('/api/auth/sign-up') && method === 'POST') {
      if (options?.failOnSignUp) {
        await route.fulfill({
          status: 400,
          contentType: 'application/json',
          body: JSON.stringify({ errors: ['Email already registered'] }),
        });
        return;
      }

      const payload = request.postDataJSON() as { username?: string; email?: string };
      const response: AuthResponse = {
        result: {
          accessToken: 'e2e-mock-jwt-token',
          expiresAt: new Date(Date.now() + 3600_000).toISOString(),
          user: {
            id: 'user-2',
            username: payload.username ?? 'Nuevo Usuario',
            email: payload.email ?? 'nuevo@plantarium.dev',
          },
        },
        errors: [],
      };

      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify(response),
      });
      return;
    }

    await route.continue();
  });
};

export default authApiMock;
