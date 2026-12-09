import { Page } from '@playwright/test';
import { SeedResponseDto } from '../../src/app/core/api/models';
import { setupCrudApiMock } from './crud-mock.helper';

const DEFAULT_SEEDS: SeedResponseDto[] = [
  {
    id: '11111111-1111-1111-1111-111111111111',
    name: 'Semillas de Girasol',
    description: 'Semillas orgánicas de rápida germinación.',
    imageUrl: '',
  },
];

const seedsApiMock = async (
  page: Page,
  options?: { empty?: boolean; failOnGet?: boolean },
): Promise<SeedResponseDto[]> => {
  return setupCrudApiMock(page, {
    endpoint: 'Seeds',
    initialData: DEFAULT_SEEDS,
    ...options,
  });
};

export default seedsApiMock;
