import { inject, Injectable, signal } from '@angular/core';
import { PlantsService as OrvalPlantsApi } from '@core/api/endpoints/plants/plants.service';
import { PlantResponseDto } from '@core/api/models';
import { map, Observable, tap } from 'rxjs';

export type Plant = PlantResponseDto;

@Injectable({ providedIn: 'root' })
export class PlantsService {
  private api = inject(OrvalPlantsApi);

  readonly totalCount = signal(0);
  readonly pageNumber = signal(1);
  readonly pageSize = signal(10);
  readonly totalPages = signal(0);
  readonly hasPreviousPage = signal(false);
  readonly hasNextPage = signal(false);

  getPaginated(pageNumber: number, pageSize: number, search: string): Observable<Plant[]> {
    return this.api
      .getApiPlants({ PageNumber: pageNumber, PageSize: pageSize, Search: search })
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

  getAll(): Observable<Plant[]> {
    return this.api.getApiPlantsAll();
  }

  getById(id: string): Observable<Plant> {
    return this.api.getApiPlantsId(id);
  }

  update(id: string, plant: Plant): Observable<Plant> {
    return this.api.putApiPlantsId(id, plant);
  }

  create(plant: Plant): Observable<Plant> {
    return this.api.postApiPlants(plant);
  }

  delete(id: string): Observable<void> {
    return this.api.deleteApiPlantsId(id);
  }
}
