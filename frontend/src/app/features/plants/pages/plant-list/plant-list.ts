import { Component, OnInit, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute } from '@angular/router';
import { PlantCard } from '@features/plants/components/plant-card/plant-card';
import { PlantListHeader } from '@features/plants/components/plant-list-header/plant-list-header';
import { PlantCardSkeleton } from '@features/plants/components/plant-list-skeleton/plant-card-skeleton';
import { PlantsService } from '@features/plants/services/plants.service';
import { distinctUntilChanged, map, switchMap } from 'rxjs';

@Component({
  selector: 'app-plant-list',
  imports: [PlantCard, PlantListHeader, PlantCardSkeleton],
  templateUrl: './plant-list.html',
  styleUrl: './plant-list.css',
})
export class PlantList implements OnInit {
  // 1. Inyectamos el servicio usando la función moderna inject()
  private readonly plantsService = inject(PlantsService);
  private route = inject(ActivatedRoute);

  // 2. Estado reactivo con Signals
  readonly plants = toSignal(
    this.route.queryParamMap.pipe(
      map((params) => ({
        page: Number(params.get('page')) || 1,
        size: Number(params.get('size')) || 10,
      })),
      // Evita recargar si otro query param irrelevante cambia
      distinctUntilChanged((a, b) => a.page === b.page && a.size === b.size),
      // Cancela la petición anterior si el usuario cambia de página rápido
      switchMap(({ page, size }) => this.plantsService.getPaginated(page, size)),
    ),
    { initialValue: [] },
  );
  isLoading = signal<boolean>(false);
  errorMessage = signal<string | null>(null);

  // 3. Se ejecuta automáticamente una sola vez cuando el componente se monta en pantalla
  ngOnInit(): void {
    console.log('Componente PlantList montado');
  }
}
