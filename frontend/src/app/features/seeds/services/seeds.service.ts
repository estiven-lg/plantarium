import { inject, Injectable, signal } from '@angular/core';
import { SeedsService as OrvalSeedsApi } from '@core/api/endpoints/seeds/seeds.service';
import { CreateSeedDto, SeedResponseDto, UpdateSeedDto } from '@core/api/models';
import { map, Observable, tap } from 'rxjs';

export type Seed = SeedResponseDto;

@Injectable({ providedIn: 'root' })
export class SeedsService {
  private api = inject(OrvalSeedsApi);

  readonly totalCount = signal(0);
  readonly pageNumber = signal(1);
  readonly pageSize = signal(10);
  readonly totalPages = signal(0);
  readonly hasPreviousPage = signal(false);
  readonly hasNextPage = signal(false);

  getPaginated(pageNumber: number, pageSize: number, search: string): Observable<Seed[]> {
    return this.api
      .getApiSeeds({ PageNumber: pageNumber, PageSize: pageSize, Search: search })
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

  getAll(): Observable<Seed[]> {
    return this.api.getApiSeedsAll();
  }

  getById(id: string): Observable<Seed> {
    return this.api.getApiSeedsId(id);
  }

  update(id: string, seed: UpdateSeedDto): Observable<Seed> {
    return this.api.putApiSeedsId(id, seed);
  }

  create(seed: CreateSeedDto): Observable<Seed> {
    return this.api.postApiSeeds(seed);
  }

  delete(id: string): Observable<void> {
    return this.api.deleteApiSeedsId(id);
  }
}
