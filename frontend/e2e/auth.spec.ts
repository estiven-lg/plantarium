import { expect, test } from '@playwright/test';
import authApiMock from './api-mock/auth.api.mock';
import fruitsApiMock from './api-mock/fruits.api.mock';

test.describe('Módulo de Autenticación - Flujo E2E', () => {
  test.describe('Inicio de sesión (/auth/sign-in)', () => {
    test('debe validar campos obligatorios y formato de correo', async ({ page }) => {
      await authApiMock(page);
      await page.goto('/auth/sign-in');

      await page.locator('#email').fill('correo-invalido');
      await page.locator('#password').fill('123');
      await page.getByRole('button', { name: 'Iniciar sesión' }).click();

      await expect(page.getByText('Ingresa un correo electrónico válido.')).toBeVisible();
      await expect(page.getByText('La contraseña debe tener al menos 6 caracteres.')).toBeVisible();
      await expect(page).toHaveURL(/\/auth\/sign-in$/);
    });

    test('debe mostrar alerta de error cuando las credenciales son inválidas', async ({ page }) => {
      await authApiMock(page, { failOnSignIn: true });
      await page.goto('/auth/sign-in');

      await page.locator('#email').fill('admin@plantarium.local');
      await page.locator('#password').fill('clave-incorrecta');
      await page.getByRole('button', { name: 'Iniciar sesión' }).click();

      await expect(page.getByRole('alert')).toContainText(
        'Login failed. Please check your credentials and try again.',
      );
      await expect(page).toHaveURL(/\/auth\/sign-in$/);
    });

    test('debe iniciar sesión exitosamente y redirigir a frutas', async ({ page }) => {
      await authApiMock(page);
      await fruitsApiMock(page);
      await page.goto('/auth/sign-in');

      await page.locator('#email').fill('admin@plantarium.local');
      await page.locator('#password').fill('Plantarium123');
      await page.getByRole('button', { name: 'Iniciar sesión' }).click();

      await expect(page).toHaveURL(/\/fruits$/);
      await expect(page.getByText('Mis Frutas')).toBeVisible();

      const token = await page.evaluate(() => localStorage.getItem('auth_token'));
      expect(token).toBe('e2e-mock-jwt-token');
    });

    test('debe navegar al registro desde el enlace correspondiente', async ({ page }) => {
      await page.goto('/auth/sign-in');

      await page.getByRole('link', { name: 'Regístrate aquí' }).click();
      await expect(page).toHaveURL(/\/auth\/sign-up$/);
      await expect(page.getByRole('heading', { name: 'Crear cuenta' })).toBeVisible();
    });
  });

  test.describe('Registro (/auth/sign-up)', () => {
    test('debe validar campos obligatorios y coincidencia de contraseñas', async ({ page }) => {
      await authApiMock(page);
      await page.goto('/auth/sign-up');

      await page.locator('#username').fill('A');
      await page.locator('#email').fill('invalido');
      await page.locator('#password').fill('123');
      await page.locator('#confirmPassword').fill('456');
      await page.getByRole('button', { name: 'Registrarse' }).click();

      await expect(page.getByText('El nombre es obligatorio (mínimo 2 caracteres).')).toBeVisible();
      await expect(page.getByText('Ingresa un correo electrónico válido.')).toBeVisible();
      await expect(page.getByText('Mínimo 6 caracteres.')).toBeVisible();
      await expect(page.getByText('Las contraseñas no coinciden.')).toBeVisible();
      await expect(page).toHaveURL(/\/auth\/sign-up$/);
    });

    test('debe mostrar alerta de error cuando el registro falla', async ({ page }) => {
      await authApiMock(page, { failOnSignUp: true });
      await page.goto('/auth/sign-up');

      await page.locator('#username').fill('Estiven');
      await page.locator('#email').fill('estiven@plantarium.dev');
      await page.locator('#password').fill('secret123');
      await page.locator('#confirmPassword').fill('secret123');
      await page.getByRole('button', { name: 'Registrarse' }).click();

      await expect(page.getByRole('alert')).toContainText(
        'No se pudo crear la cuenta. Verifica tus datos e inténtalo de nuevo.',
      );
      await expect(page).toHaveURL(/\/auth\/sign-up$/);
    });

    test('debe registrar una cuenta exitosamente y redirigir a frutas', async ({ page }) => {
      await authApiMock(page);
      await fruitsApiMock(page);
      await page.goto('/auth/sign-up');

      await page.locator('#username').fill('Estiven');
      await page.locator('#email').fill('estiven@plantarium.dev');
      await page.locator('#password').fill('secret123');
      await page.locator('#confirmPassword').fill('secret123');
      await page.getByRole('button', { name: 'Registrarse' }).click();

      await expect(page).toHaveURL(/\/fruits$/);
      await expect(page.getByText('Mis Frutas')).toBeVisible();

      const token = await page.evaluate(() => localStorage.getItem('auth_token'));
      expect(token).toBe('e2e-mock-jwt-token');
    });

    test('debe navegar al inicio de sesión desde el enlace correspondiente', async ({ page }) => {
      await page.goto('/auth/sign-up');

      await page.getByRole('link', { name: 'Inicia sesión' }).click();
      await expect(page).toHaveURL(/\/auth\/sign-in$/);
      await expect(page.getByRole('heading', { name: 'Bienvenido de nuevo' })).toBeVisible();
    });
  });
});
