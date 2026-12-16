import { NgTemplateOutlet } from '@angular/common';
import { Component, inject, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthServices } from '@features/auth/services/auth.service';
import { Plant } from '@features/plants/services/plants.service';
import { LucideAngularModule, Sprout } from 'lucide-angular';

@Component({
  imports: [LucideAngularModule, NgTemplateOutlet, RouterLink],
  selector: 'app-plant-card',
  styleUrl: './plant-card.css',
  templateUrl: './plant-card.html',
})
export class PlantCard {
  private readonly authService = inject(AuthServices);

  readonly plant = input.required<Plant>();
  readonly plantsIcon = Sprout;
  readonly isLoggedIn = this.authService.isLoggedIn;
}
