import { Component, computed, inject } from '@angular/core';
import { Router } from '@angular/router';
import { PlantsService } from '@features/plants/services/plants.service';
import { ChevronLeft, ChevronRight, LucideAngularModule } from 'lucide-angular';

@Component({
  imports: [LucideAngularModule],
  selector: 'app-plants-pagination-control',
  styleUrl: './plants-pagination-control.css',
  templateUrl: './plants-pagination-control.html',
})
export class PlantsPaginationControl {
  private router = inject(Router);
  readonly plantsService = inject(PlantsService);

  readonly ChevronLeft = ChevronLeft;
  readonly ChevronRight = ChevronRight;

  pages = computed<(number | '...')[]>(() => {
    const total = this.plantsService.totalPages();
    const current = this.plantsService.pageNumber();

    if (total <= 7) return Array.from({ length: total }, (_, i) => i + 1);

    const result: (number | '...')[] = [1];
    const start = Math.max(2, current - 1);
    const end = Math.min(total - 1, current + 1);

    if (start > 2) result.push('...');
    for (let i = start; i <= end; i++) result.push(i);
    if (end < total - 1) result.push('...');
    result.push(total);

    return result;
  });

  goToPage(page: number): void {
    this.router.navigate([], {
      queryParams: { page },
      queryParamsHandling: 'merge',
    });
  }
}
