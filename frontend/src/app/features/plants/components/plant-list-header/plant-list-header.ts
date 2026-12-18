import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { BreakpointService } from '@core/services/breakpoint.service';
import { AuthServices } from '@features/auth/services/auth.service';
import { LucideAngularModule, Plus } from 'lucide-angular';
import { PlantsPaginationControl } from '../plants-pagination-control/plants-pagination-control';

@Component({
  imports: [LucideAngularModule, RouterLink, PlantsPaginationControl],
  selector: 'app-plant-list-header',
  styleUrl: './plant-list-header.css',
  templateUrl: './plant-list-header.html',
})
export class PlantListHeader {
  private readonly plusIcon = Plus;
  private readonly breakpointService = inject(BreakpointService);
  private readonly authService = inject(AuthServices);

  isMobile = this.breakpointService.isMobile;
  readonly isLoggedIn = this.authService.isLoggedIn;
}
