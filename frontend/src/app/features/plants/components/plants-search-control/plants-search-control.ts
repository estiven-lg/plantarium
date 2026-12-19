import { Component, inject, input } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { debounceTime, distinctUntilChanged, map } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { LucideAngularModule, Search, X } from 'lucide-angular';

@Component({
  imports: [ReactiveFormsModule, LucideAngularModule],
  selector: 'app-plants-search-control',
  styleUrl: './plants-search-control.css',
  templateUrl: './plants-search-control.html',
})
export class PlantsSearchControl {
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  readonly Search = Search;
  readonly X = X;

  readonly placeholder = input('Buscar...');
  readonly searchControl = new FormControl('', { nonNullable: true });

  constructor() {
    const initialSearch = this.route.snapshot.queryParamMap.get('search') ?? '';
    this.searchControl.setValue(initialSearch, { emitEvent: false });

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
            search: search || null,
            page: 1,
          },
          queryParamsHandling: 'merge',
        });
      });
  }

  clear(): void {
    this.searchControl.setValue('');
  }
}
