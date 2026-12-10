// src/app/shared/components/toast-container/toast-container.ts
import { Component, inject } from '@angular/core';
import { ToastService, ToastType } from '@core/services/toast.service';
import { LucideAngularModule, CircleCheck, CircleX, TriangleAlert, Info, X } from 'lucide-angular';

@Component({
  selector: 'app-toast-container',
  standalone: true,
  imports: [LucideAngularModule],
  styleUrl: './toast-container.css',
  template: `
    <!-- Contenedor fijo en la esquina inferior derecha -->
    <div
      class="animate- pointer-events-none fixed right-5 bottom-5 z-50 flex w-full max-w-sm flex-col gap-2.5"
    >
      @for (toast of toastService.toasts(); track toast.id) {
        <div
          animate.enter="animate-toast-in"
          animate.leave="animate-toast-out"
          class="bg-surface pointer-events-auto flex items-center gap-3 rounded-xl border p-4 shadow-lg transition-all"
          [class]="getBorderClass(toast.type)"
        >
          <lucide-icon
            [img]="getIcon(toast.type)"
            class="h-5 w-5 shrink-0"
            [class]="getColorClass(toast.type)"
          ></lucide-icon>

          <p class="text-text flex-1 text-sm font-medium">{{ toast.message }}</p>

          <button
            type="button"
            (click)="toastService.dismiss(toast.id)"
            class="rounded-lg p-1 opacity-60 transition-opacity hover:opacity-100"
            aria-label="Cerrar notificación"
          >
            <lucide-icon [img]="closeIcon" class="h-4 w-4"></lucide-icon>
          </button>
        </div>
      }
    </div>
  `,
})
export class ToastContainer {
  readonly toastService = inject(ToastService);
  readonly closeIcon = X;

  getIcon(type: ToastType) {
    const icons = {
      success: CircleCheck,
      error: CircleX,
      warning: TriangleAlert,
      info: Info,
    };
    return icons[type];
  }

  getColorClass(type: ToastType): string {
    const colors = {
      success: 'text-primary',
      error: 'text-red-500',
      warning: 'text-amber-500',
      info: 'text-sky-500',
    };
    return colors[type];
  }

  getBorderClass(type: ToastType): string {
    const borders = {
      success: 'border-primary/40',
      error: 'border-red-500/40',
      warning: 'border-amber-500/40',
      info: 'border-sky-500/40',
    };
    return borders[type];
  }
}
