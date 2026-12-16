import { test, expect } from '@playwright/test';
import { seedAuthSession } from './api-mock/auth.api.mock';
import seedsApiMock from './api-mock/seeds.api.mock';

test.describe('Módulo de Semillas - Flujo E2E', () => {
  test('debe mostrar el listado de semillas', async ({ page }) => {
    await seedsApiMock(page);
    await page.goto('/seeds');

    await expect(page.getByText('Mis Semillas')).toBeVisible();
    await expect(page.getByText('Semillas de Girasol')).toBeVisible();
  });

  test('debe mostrar el estado vacío cuando no hay semillas', async ({ page }) => {
    await seedsApiMock(page, { empty: true });
    await page.goto('/seeds');

    await expect(page.getByText('Aún no tienes semillas registradas.')).toBeVisible();
  });

  test('debe validar el nombre obligatorio y crear una nueva semilla', async ({ page }) => {
    await seedAuthSession(page);
    await seedsApiMock(page);
    await page.goto('/seeds');

    await page.getByTestId('add-seed-button').click();
    await expect(page).toHaveURL(/\/seeds\/new$/);

    await page.getByTestId('save-seed-button').click();
    await expect(page.getByText('El nombre es obligatorio.')).toBeVisible();

    await page.locator('#name').fill('Semillas de Albahaca');
    await page.locator('#description').fill('Ideal para huertos urbanos.');
    await page.getByTestId('save-seed-button').click();

    await expect(page).toHaveURL(/\/seeds$/);
    await expect(page.getByText('Semilla guardada exitosamente')).toBeVisible();
    await expect(page.getByText('Semillas de Albahaca')).toBeVisible();
  });

  test('debe editar una semilla existente', async ({ page }) => {
    await seedAuthSession(page);
    await seedsApiMock(page);
    await page.goto('/seeds');

    await page.getByText('Semillas de Girasol').click();
    await expect(page).toHaveURL(/\/seeds\/11111111-1111-1111-1111-111111111111$/);

    await page.locator('#name').fill('Semillas de Girasol Gigante');
    await page.getByTestId('save-seed-button').click();

    await expect(page).toHaveURL(/\/seeds$/);
    await expect(page.getByText('Semilla guardada exitosamente')).toBeVisible();
    await expect(page.getByText('Semillas de Girasol Gigante')).toBeVisible();
  });

  test('debe eliminar una semilla con confirmación', async ({ page }) => {
    await seedAuthSession(page);
    await seedsApiMock(page);
    await page.goto('/seeds');

    await page.getByText('Semillas de Girasol').click();
    await page.getByTestId('delete-seed-button').click();

    await expect(page.getByText('¿Eliminar semilla?')).toBeVisible();
    await page.getByTestId('confirm-delete-button').click();

    await expect(page).toHaveURL(/\/seeds$/);
    await expect(page.getByText('Semilla eliminada exitosamente')).toBeVisible();
    await expect(page.getByText('Aún no tienes semillas registradas.')).toBeVisible();
  });
});
