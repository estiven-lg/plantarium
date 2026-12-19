import { Component, inject, input } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { debounceTime, distinctUntilChanged, map } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { LucideAngularModule, Search, X } from 'lucide-angular';

@Component({
  imports: [ReactiveFormsModule, LucideAngularModule],
  selector: 'app-seeds-search-control',
  styleUrl: './seeds-search-control.css',
  templateUrl: './seeds-search-control.html',
})
export class SeedsSearchControl {
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  readonly Search = Search;
  readonly X = X;

  readonly placeholder = input('Buscar...');
  readonly searchControl = new FormControl('', { nonNullable: true });

  constructor() {
    // 1. Si el usuario llega con ?search=tomate (o da Atrás), sincroniza el input
    const initialSearch = this.route.snapshot.queryParamMap.get('search') ?? '';
    this.searchControl.setValue(initialSearch, { emitEvent: false });

    // 2. Cuando el usuario escribe, espera 300ms y actualiza la URL
    this.searchControl.valueChanges
      .pipe(
        debounceTime(300),
        map((value) => value.trim()),
        distinctUntilChanged(),
        takeUntilDestroyed(),
      )
      .subscribe((search) => {
        this.router.navigate([], {
          queryParams: {
            search: search || null, // null borra el param de la URL si queda vacío
            page: 1, // siempre vuelve a la página 1 al buscar
          },
          queryParamsHandling: 'merge',
        });
      });
  }

  clear(): void {
    this.searchControl.setValue('');
  }
}
