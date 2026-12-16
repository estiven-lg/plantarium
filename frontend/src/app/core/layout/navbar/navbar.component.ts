import { Component } from '@angular/core';
import { LucideAngularModule } from 'lucide-angular';
import { ThemeToggle } from '@shared/components/theme-toggle/theme-toggle';
import { CurrentUser } from '@shared/components/current-user/current-user';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [LucideAngularModule, ThemeToggle, CurrentUser],
  templateUrl: './navbar.component.html',
  styleUrl: './navbar.component.css',
})
export class NavbarComponent {}
