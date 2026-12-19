import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { BreakpointService } from '@core/services/breakpoint.service';
import { AuthServices } from '@features/auth/services/auth.service';
import { LucideAngularModule, Plus } from 'lucide-angular';
import { FruitsPaginationControl } from '../fruits-pagination-control/fruits-pagination-control';
import { FruitsSearchControl } from '../fruits-search-control/fruits-search-control';

@Component({
  imports: [LucideAngularModule, RouterLink, FruitsPaginationControl, FruitsSearchControl],
  selector: 'app-fruit-list-header',
  styleUrl: './fruit-list-header.css',
  templateUrl: './fruit-list-header.html',
})
export class FruitListHeader {
  readonly plusIcon = Plus;
  private readonly breakpointService = inject(BreakpointService);
  private readonly authService = inject(AuthServices);

  isMobile = this.breakpointService.isMobile;
  readonly isLoggedIn = this.authService.isLoggedIn;
}
