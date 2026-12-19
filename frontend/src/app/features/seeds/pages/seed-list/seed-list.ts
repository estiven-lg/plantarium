import { Component, OnInit, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute } from '@angular/router';
import { SeedCard } from '@features/seeds/components/seed-card/seed-card';
import { SeedListHeader } from '@features/seeds/components/seed-list-header/seed-list-header';
import { SeedCardSkeleton } from '@features/seeds/components/seed-list-skeleton/seed-card-skeleton';
import { SeedsService } from '@features/seeds/services/seeds.service';
import { distinctUntilChanged, map, switchMap } from 'rxjs';

@Component({
  selector: 'app-seed-list',
  imports: [SeedCard, SeedListHeader, SeedCardSkeleton],
  templateUrl: './seed-list.html',
  styleUrl: './seed-list.css',
})
export class SeedList implements OnInit {
  // 1. Inyectamos el servicio usando la función moderna inject()
  private readonly seedsService = inject(SeedsService);
  private route = inject(ActivatedRoute);

  readonly seeds = toSignal(
    this.route.queryParamMap.pipe(
      map((params) => ({
        page: Number(params.get('page')) || 1,
        size: Number(params.get('size')) || 10,
        search: params.get('search') ?? '',
      })),
      distinctUntilChanged(
        (a, b) => a.page === b.page && a.size === b.size && a.search === b.search,
      ),
      switchMap(({ page, size, search }) => this.seedsService.getPaginated(page, size, search)),
    ),
    { initialValue: [] },
  );
  isLoading = signal<boolean>(false);
  errorMessage = signal<string | null>(null);

  // 3. Se ejecuta automáticamente una sola vez cuando el componente se monta en pantalla
  ngOnInit(): void {
    console.log('Componente SeedList montado');
  }

  private loadSeeds(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);
  }
}
