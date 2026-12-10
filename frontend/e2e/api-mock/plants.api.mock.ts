import { Page } from '@playwright/test';
import { PlantResponseDto } from '../../src/app/core/api/models';
import { setupCrudApiMock } from './crud-mock.helper';

const DEFAULT_PLANTS: PlantResponseDto[] = [
  {
    id: '11111111-1111-1111-1111-111111111111',
    name: 'Monstera Deliciosa',
    scientificName: 'Monstera deliciosa',
    description: 'Planta de interior con hojas grandes.',
    price: 25.0,
    stock: 10,
    imageUrl: '',
  },
];

const plantsApiMock = async (
  page: Page,
  options?: { empty?: boolean; failOnGet?: boolean },
): Promise<PlantResponseDto[]> => {
  return setupCrudApiMock(page, {
    endpoint: 'Plants',
    initialData: DEFAULT_PLANTS,
    ...options,
  });
};

export default plantsApiMock;
