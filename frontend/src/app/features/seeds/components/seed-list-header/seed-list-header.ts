import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { BreakpointService } from '@core/services/breakpoint.service';
import { AuthServices } from '@features/auth/services/auth.service';
import { LucideAngularModule, Plus } from 'lucide-angular';
import { SeedsPaginationControl } from '../seeds-pagination-control/seeds-pagination-control';
import { SeedsSearchControl } from '../seeds-search-control/seeds-search-control';

@Component({
  imports: [LucideAngularModule, RouterLink, SeedsPaginationControl, SeedsSearchControl],
  selector: 'app-seed-list-header',
  styleUrl: './seed-list-header.css',
  templateUrl: './seed-list-header.html',
})
export class SeedListHeader {
  readonly plusIcon = Plus;
  private readonly breakpointService = inject(BreakpointService);
  private readonly authService = inject(AuthServices);

  isMobile = this.breakpointService.isMobile;
  readonly isLoggedIn = this.authService.isLoggedIn;
}
