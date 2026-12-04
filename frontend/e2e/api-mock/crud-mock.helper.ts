import { Page, Route } from '@playwright/test';

export interface CrudMockOptions<T extends { id?: string }> {
  endpoint: string;
  initialData: T[];
  empty?: boolean;
  failOnGet?: boolean;
}

export async function setupCrudApiMock<T extends { id?: string }>(
  page: Page,
  options: CrudMockOptions<T>,
): Promise<T[]> {
  const items: T[] = options.empty ? [] : options.initialData.map((item) => ({ ...item }));
  let nextIdCounter = 2;

  await page.route(`**/api/${options.endpoint}**`, async (route: Route) => {
    const request = route.request();
    const method = request.method();
    const pathname = new URL(request.url()).pathname.replace(/\/+$/, '');
    const baseSegment = `/api/${options.endpoint}`;
    const isCollection = pathname.endsWith(baseSegment);

    if (isCollection) {
      if (method === 'GET') {
        if (options.failOnGet) {
          await route.fulfill({ status: 500, body: 'Internal Server Error' });
          return;
        }
        await route.fulfill({
          status: 200,
          contentType: 'application/json',
          body: JSON.stringify(items),
        });
        return;
      }

      if (method === 'POST') {
        const payload = request.postDataJSON() as Partial<T>;
        const created = {
          id: `${String(nextIdCounter++).repeat(8)}-0000-0000-0000-000000000000`,
          ...payload,
        } as T;
        items.push(created);
        await route.fulfill({
          status: 201,
          contentType: 'application/json',
          body: JSON.stringify(created),
        });
        return;
      }
    } else {
      const id = pathname.split('/').pop();
      const index = items.findIndex((item) => item.id === id);

      if (method === 'GET') {
        if (index === -1) {
          await route.fulfill({ status: 404 });
          return;
        }
        await route.fulfill({
          status: 200,
          contentType: 'application/json',
          body: JSON.stringify(items[index]),
        });
        return;
      }

      if (method === 'PUT') {
        if (index === -1) {
          await route.fulfill({ status: 404 });
          return;
        }
        const payload = request.postDataJSON() as Partial<T>;
        items[index] = { ...items[index], ...payload };
        await route.fulfill({
          status: 200,
          contentType: 'application/json',
          body: JSON.stringify(items[index]),
        });
        return;
      }

      if (method === 'DELETE') {
        if (index === -1) {
          await route.fulfill({ status: 404 });
          return;
        }
        items.splice(index, 1);
        await route.fulfill({ status: 204 });
        return;
      }
    }

    await route.continue();
  });

  return items;
}
