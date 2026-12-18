import { Component, computed, inject } from '@angular/core';
import { Router } from '@angular/router';
import { FruitsService } from '@features/fruits/services/fruits.service';
import { ChevronLeft, ChevronRight, LucideAngularModule } from 'lucide-angular';

@Component({
  imports: [LucideAngularModule],
  selector: 'app-fruits-pagination-control',
  styleUrl: './fruits-pagination-control.css',
  templateUrl: './fruits-pagination-control.html',
})
export class FruitsPaginationControl {
  private router = inject(Router);
  readonly fruitsService = inject(FruitsService);

  readonly ChevronLeft = ChevronLeft;
  readonly ChevronRight = ChevronRight;

  pages = computed<(number | '...')[]>(() => {
    const total = this.fruitsService.totalPages();
    const current = this.fruitsService.pageNumber();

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
