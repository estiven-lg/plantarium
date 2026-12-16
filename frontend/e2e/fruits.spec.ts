import { test, expect } from '@playwright/test';
import { seedAuthSession } from './api-mock/auth.api.mock';
import fruitsApiMock from './api-mock/fruits.api.mock';

test.describe('Módulo de Frutas - Flujo E2E', () => {
  test('debe mostrar el listado de frutas', async ({ page }) => {
    await fruitsApiMock(page);
    await page.goto('/fruits');

    await expect(page.getByText('Mis Frutas')).toBeVisible();
    await expect(page.getByText('Mango Tommy')).toBeVisible();
  });

  test('debe mostrar el estado vacío cuando no hay frutas', async ({ page }) => {
    await fruitsApiMock(page, { empty: true });
    await page.goto('/fruits');

    await expect(page.getByText('Aún no tienes frutas registradas.')).toBeVisible();
  });

  test('debe validar campos obligatorios y crear una nueva fruta', async ({ page }) => {
    await seedAuthSession(page);
    await fruitsApiMock(page);
    await page.goto('/fruits');

    await page.getByTestId('add-fruit-button').click();
    await expect(page).toHaveURL(/\/fruits\/new$/);

    // Intentar enviar vacío para verificar validaciones
    await page.getByTestId('save-fruit-button').click();
    await expect(page.getByText('El nombre es obligatorio.')).toBeVisible();
    await expect(page.getByText('El nombre científico es obligatorio.')).toBeVisible();

    // Llenar formulario y guardar
    await page.locator('#name').fill('Manzana Roja');
    await page.locator('#scientificName').fill('Malus domestica');
    await page.locator('#description').fill('Fruta dulce y crujiente.');
    await page.locator('#price').fill('2.5');
    await page.locator('#stock').fill('15');
    await page.getByTestId('save-fruit-button').click();

    await expect(page).toHaveURL(/\/fruits$/);
    await expect(page.getByText('Fruta guardada exitosamente')).toBeVisible();
    await expect(page.getByText('Manzana Roja')).toBeVisible();
  });

  test('debe editar una fruta existente', async ({ page }) => {
    await seedAuthSession(page);
    await fruitsApiMock(page);
    await page.goto('/fruits');

    await page.getByText('Mango Tommy').click();
    await expect(page).toHaveURL(/\/fruits\/11111111-1111-1111-1111-111111111111$/);

    // Nombre común y científico son solo lectura al editar
    await expect(page.locator('#name')).toHaveAttribute('readonly', '');
    await expect(page.locator('#scientificName')).toHaveAttribute('readonly', '');

    await page.locator('#price').fill('4.75');
    await page.locator('#stock').fill('30');
    await page.getByTestId('save-fruit-button').click();

    await expect(page).toHaveURL(/\/fruits$/);
    await expect(page.getByText('Fruta guardada exitosamente')).toBeVisible();

    // Verificar que los cambios persistieron en el mock
    await page.getByText('Mango Tommy').click();
    await expect(page.locator('#price')).toHaveValue('4.75');
    await expect(page.locator('#stock')).toHaveValue('30');
  });

  test('debe permitir cancelar y confirmar la eliminación de una fruta', async ({ page }) => {
    await seedAuthSession(page);
    await fruitsApiMock(page);
    await page.goto('/fruits');

    await page.getByText('Mango Tommy').click();
    await page.getByTestId('delete-fruit-button').click();

    // Cancelar eliminación mantiene el modal cerrado y no borra el registro
    await expect(page.getByText('¿Eliminar fruta?')).toBeVisible();
    await page.getByTestId('cancel-delete-button').click();
    await expect(page.getByText('¿Eliminar fruta?')).not.toBeVisible();

    // Confirmar eliminación
    await page.getByTestId('delete-fruit-button').click();
    await page.getByTestId('confirm-delete-button').click();

    await expect(page).toHaveURL(/\/fruits$/);
    await expect(page.getByText('Fruta eliminada exitosamente')).toBeVisible();
    await expect(page.getByText('Aún no tienes frutas registradas.')).toBeVisible();
  });
});
