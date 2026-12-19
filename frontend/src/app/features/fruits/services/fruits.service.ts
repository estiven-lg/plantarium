import { inject, Injectable, signal } from '@angular/core';
import { FruitsService as OrvalFruitsApi } from '@core/api/endpoints/fruits/fruits.service';
import { CreateFruitDto, FruitResponseDto, UpdateFruitDto } from '@core/api/models';
import { map, Observable, tap } from 'rxjs';

export type Fruit = FruitResponseDto;

@Injectable({ providedIn: 'root' })
export class FruitsService {
  private api = inject(OrvalFruitsApi);

  readonly totalCount = signal(0);
  readonly pageNumber = signal(1);
  readonly pageSize = signal(10);
  readonly totalPages = signal(0);
  readonly hasPreviousPage = signal(false);
  readonly hasNextPage = signal(false);

  getPaginated(pageNumber: number, pageSize: number, search: string): Observable<Fruit[]> {
    return this.api
      .getApiFruits({ PageNumber: pageNumber, PageSize: pageSize, Search: search })
      .pipe(
        tap((result) => {
          this.totalCount.set(result.totalCount ?? 0);
          this.pageNumber.set(result.pageNumber ?? pageNumber);
          this.pageSize.set(result.pageSize ?? pageSize);
          this.totalPages.set(result.totalPages ?? 0);
          this.hasPreviousPage.set(result.hasPreviousPage ?? false);
          this.hasNextPage.set(result.hasNextPage ?? false);
        }),
        map((result) => result.items ?? []),
      );
  }

  getAll(): Observable<Fruit[]> {
    return this.api.getApiFruitsAll();
  }

  getById(id: string): Observable<Fruit> {
    return this.api.getApiFruitsId(id);
  }

  update(id: string, fruit: UpdateFruitDto): Observable<Fruit> {
    return this.api.putApiFruitsId(id, fruit);
  }

  create(fruit: CreateFruitDto): Observable<Fruit> {
    return this.api.postApiFruits(fruit);
  }

  delete(id: string): Observable<void> {
    return this.api.deleteApiFruitsId(id);
  }
}
