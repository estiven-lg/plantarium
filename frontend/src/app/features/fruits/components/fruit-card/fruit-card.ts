import { NgTemplateOutlet } from '@angular/common';
import { Component, inject, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthServices } from '@features/auth/services/auth.service';
import { Fruit } from '@features/fruits/services/fruits.service';
import { Citrus, LucideAngularModule } from 'lucide-angular';

@Component({
  imports: [LucideAngularModule, NgTemplateOutlet, RouterLink],
  selector: 'app-fruit-card',
  styleUrl: './fruit-card.css',
  templateUrl: './fruit-card.html',
})
export class FruitCard {
  private readonly authService = inject(AuthServices);

  readonly fruit = input.required<Fruit>();
  readonly fruitIcon = Citrus;
  readonly isLoggedIn = this.authService.isLoggedIn;
}
