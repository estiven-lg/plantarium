import { NgTemplateOutlet } from '@angular/common';
import { Component, inject, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthServices } from '@features/auth/services/auth.service';
import { Seed } from '@features/seeds/services/seeds.service';
import { Bean, LucideAngularModule } from 'lucide-angular';

@Component({
  imports: [LucideAngularModule, NgTemplateOutlet, RouterLink],
  selector: 'app-seed-card',
  styleUrl: './seed-card.css',
  templateUrl: './seed-card.html',
})
export class SeedCard {
  private readonly authService = inject(AuthServices);

  readonly seed = input.required<Seed>();
  readonly seedIcon = Bean;
  readonly isLoggedIn = this.authService.isLoggedIn;
}
