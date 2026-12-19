import { Component, computed, inject } from '@angular/core';
import { Router } from '@angular/router';
import { SeedsService } from '@features/seeds/services/seeds.service';
import { ChevronLeft, ChevronRight, LucideAngularModule } from 'lucide-angular';

@Component({
  imports: [LucideAngularModule],
  selector: 'app-seeds-pagination-control',
  styleUrl: './seeds-pagination-control.css',
  templateUrl: './seeds-pagination-control.html',
})
export class SeedsPaginationControl {
  private router = inject(Router);
  readonly seedsService = inject(SeedsService);

  readonly ChevronLeft = ChevronLeft;
  readonly ChevronRight = ChevronRight;

  pages = computed<(number | '...')[]>(() => {
    const total = this.seedsService.totalPages();
    const current = this.seedsService.pageNumber();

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
      queryParamsHandling: 'merge', // conserva ?size=10 u otros filtros
    });
  }
}
