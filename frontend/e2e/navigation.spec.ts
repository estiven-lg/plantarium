import { test, expect } from '@playwright/test';
import fruitsApiMock from './api-mock/fruits.api.mock';
import plantsApiMock from './api-mock/plants.api.mock';
import seedsApiMock from './api-mock/seeds.api.mock';

test.describe('Navegación principal - Flujo E2E', () => {
  test('debe redirigir la ruta raíz a /fruits y permitir navegar entre módulos', async ({ page }) => {
    await fruitsApiMock(page);
    await seedsApiMock(page);
    await plantsApiMock(page);

    await page.goto('/');
    await expect(page).toHaveURL(/\/fruits$/);
    await expect(page.getByText('Mis Frutas')).toBeVisible();

    await page.getByTestId('nav-seeds').click();
    await expect(page).toHaveURL(/\/seeds$/);
    await expect(page.getByText('Mis Semillas')).toBeVisible();

    await page.getByTestId('nav-plants').click();
    await expect(page).toHaveURL(/\/plants$/);
    await expect(page.getByText('Mis Plantas')).toBeVisible();

    await page.getByTestId('nav-fruits').click();
    await expect(page).toHaveURL(/\/fruits$/);
    await expect(page.getByText('Mis Frutas')).toBeVisible();
  });
});
