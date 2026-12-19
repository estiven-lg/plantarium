import { Component, OnInit, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute } from '@angular/router';
import { FruitCard } from '@features/fruits/components/fruit-card/fruit-card';
import { FruitListHeader } from '@features/fruits/components/fruit-list-header/fruit-list-header';
import { FruitCardSkeleton } from '@features/fruits/components/fruit-list-skeleton/fruit-card-skeleton';
import { FruitsService } from '@features/fruits/services/fruits.service';
import { distinctUntilChanged, map, switchMap } from 'rxjs';

@Component({
  selector: 'app-fruit-list',
  imports: [FruitCard, FruitListHeader, FruitCardSkeleton],
  templateUrl: './fruit-list.html',
  styleUrl: './fruit-list.css',
})
export class FruitList implements OnInit {
  // 1. Inyectamos el servicio usando la función moderna inject()
  private readonly fruitsService = inject(FruitsService);
  private route = inject(ActivatedRoute);

  // 2. Estado reactivo con Signals
  readonly fruits = toSignal(
    this.route.queryParamMap.pipe(
      map((params) => ({
        page: Number(params.get('page')) || 1,
        size: Number(params.get('size')) || 10,
        search: params.get('search') ?? '',
      })),
      // Evita recargar si otro query param irrelevante cambia
      distinctUntilChanged(
        (a, b) => a.page === b.page && a.size === b.size && a.search === b.search,
      ),
      // Cancela la petición anterior si el usuario cambia de página rápido
      switchMap(({ page, size, search }) => this.fruitsService.getPaginated(page, size, search)),
    ),
    { initialValue: [] },
  );
  isLoading = signal<boolean>(false);
  errorMessage = signal<string | null>(null);

  // 3. Se ejecuta automáticamente una sola vez cuando el componente se monta en pantalla
  ngOnInit(): void {
    console.log('Componente FruitList montado');
  }
}
