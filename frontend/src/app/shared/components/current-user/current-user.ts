import { Component, computed, ElementRef, HostListener, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthServices } from '@features/auth/services/auth.service';
import { ChevronDown, LogIn, LogOut, LucideAngularModule, User } from 'lucide-angular';

@Component({
  imports: [RouterLink, LucideAngularModule],
  selector: 'app-current-user',
  styleUrl: './current-user.css',
  templateUrl: './current-user.html',
})
export class CurrentUser {
  private readonly auth = inject(AuthServices);
  private readonly elementRef = inject(ElementRef<HTMLElement>);

  readonly isLoggedIn = this.auth.isLoggedIn;
  readonly user = this.auth.user;
  readonly isMenuOpen = signal(false);

  readonly displayName = computed(() => {
    const current = this.user();
    return current?.username || current?.email || 'Usuario';
  });

  readonly UserIcon = User;
  readonly ChevronDownIcon = ChevronDown;
  readonly LogInIcon = LogIn;
  readonly LogOutIcon = LogOut;

  toggleMenu(): void {
    this.isMenuOpen.update((open) => !open);
  }

  closeMenu(): void {
    this.isMenuOpen.set(false);
  }

  logout(): void {
    this.closeMenu();
    this.auth.logout();
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent): void {
    if (this.isMenuOpen() && !this.elementRef.nativeElement.contains(event.target as Node)) {
      this.closeMenu();
    }
  }

  @HostListener('document:keydown.escape')
  onEscapeKey(): void {
    if (this.isMenuOpen()) {
      this.closeMenu();
    }
  }
}
