import { Page } from '@playwright/test';
import { FruitResponseDto } from '../../src/app/core/api/models';
import { setupCrudApiMock } from './crud-mock.helper';

const DEFAULT_FRUITS: FruitResponseDto[] = [
  {
    id: '11111111-1111-1111-1111-111111111111',
    name: 'Mango Tommy',
    scientificName: 'Mangifera indica',
    description: 'Fruta tropical dulce y jugosa.',
    price: 3.5,
    stock: 20,
    imageUrl: '',
  },
];

const fruitsApiMock = async (
  page: Page,
  options?: { empty?: boolean; failOnGet?: boolean },
): Promise<FruitResponseDto[]> => {
  return setupCrudApiMock(page, {
    endpoint: 'Fruits',
    initialData: DEFAULT_FRUITS,
    ...options,
  });
};

export default fruitsApiMock;
