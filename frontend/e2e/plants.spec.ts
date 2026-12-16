import { test, expect } from '@playwright/test';
import { seedAuthSession } from './api-mock/auth.api.mock';
import plantsApiMock from './api-mock/plants.api.mock';

test.describe('Módulo de Plantas - Flujo E2E', () => {
  test('debe mostrar el listado de plantas', async ({ page }) => {
    await plantsApiMock(page);
    await page.goto('/plants');

    await expect(page.getByText('Mis Plantas')).toBeVisible();
    await expect(page.getByText('Monstera Deliciosa')).toBeVisible();
  });

  test('debe mostrar el estado vacío cuando no hay plantas', async ({ page }) => {
    await plantsApiMock(page, { empty: true });
    await page.goto('/plants');

    await expect(page.getByText('Aún no tienes plantas registradas.')).toBeVisible();
  });

  test('debe validar campos obligatorios y crear una nueva planta', async ({ page }) => {
    await seedAuthSession(page);
    await plantsApiMock(page);
    await page.goto('/plants');

    await page.getByTestId('add-plant-button').click();
    await expect(page).toHaveURL(/\/plants\/new$/);

    await page.getByTestId('save-plant-button').click();
    await expect(page.getByText('El nombre es obligatorio.')).toBeVisible();
    await expect(page.getByText('El nombre científico es obligatorio.')).toBeVisible();

    await page.locator('#name').fill('Ficus Lyrata');
    await page.locator('#scientificName').fill('Ficus lyrata');
    await page.locator('#description').fill('Planta ornamental de hojas en forma de violín.');
    await page.locator('#price').fill('32.5');
    await page.getByTestId('save-plant-button').click();

    await expect(page).toHaveURL(/\/plants$/);
    await expect(page.getByText('Planta guardada exitosamente')).toBeVisible();
    await expect(page.getByText('Ficus Lyrata')).toBeVisible();
  });

  test('debe editar una planta existente', async ({ page }) => {
    await seedAuthSession(page);
    await plantsApiMock(page);
    await page.goto('/plants');

    await page.getByText('Monstera Deliciosa').click();
    await expect(page).toHaveURL(/\/plants\/11111111-1111-1111-1111-111111111111$/);

    await page.locator('#name').fill('Monstera Adansonii');
    await page.locator('#price').fill('29.99');
    await page.getByTestId('save-plant-button').click();

    await expect(page).toHaveURL(/\/plants$/);
    await expect(page.getByText('Planta guardada exitosamente')).toBeVisible();
    await expect(page.getByText('Monstera Adansonii')).toBeVisible();
  });

  test('debe eliminar una planta con confirmación', async ({ page }) => {
    await seedAuthSession(page);
    await plantsApiMock(page);
    await page.goto('/plants');

    await page.getByText('Monstera Deliciosa').click();
    await page.getByTestId('delete-plant-button').click();

    await expect(page.getByText('¿Eliminar planta?')).toBeVisible();
    await page.getByTestId('confirm-delete-button').click();

    await expect(page).toHaveURL(/\/plants$/);
    await expect(page.getByText('Planta eliminada exitosamente')).toBeVisible();
    await expect(page.getByText('Aún no tienes plantas registradas.')).toBeVisible();
  });
});
