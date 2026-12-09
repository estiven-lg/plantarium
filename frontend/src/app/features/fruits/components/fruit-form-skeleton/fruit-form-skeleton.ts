import { Component } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-fruit-form-skeleton',
  styles: ``,
  template: `
    <div
      class="bg-surface border-primary/20 max-w-xl animate-pulse space-y-5 rounded-xl border p-6"
    >
      <!-- Cabecera: botón regresar + título -->
      <div class="flex items-center gap-3">
        <div class="bg-primary/15 h-9 w-9 shrink-0 rounded-lg"></div>
        <div class="bg-primary/15 h-7 w-36 rounded-md"></div>
      </div>

      <!-- Campo: Nombre común -->
      <div class="space-y-1.5">
        <div class="bg-primary/10 h-4 w-28 rounded"></div>
        <div class="bg-background border-primary/20 h-10 w-full rounded-lg border"></div>
      </div>

      <!-- Campo: Nombre científico -->
      <div class="space-y-1.5">
        <div class="bg-primary/10 h-4 w-32 rounded"></div>
        <div class="bg-background border-primary/20 h-10 w-full rounded-lg border"></div>
      </div>

      <!-- Campo: Descripción (textarea) -->
      <div class="space-y-1.5">
        <div class="bg-primary/10 h-4 w-24 rounded"></div>
        <div class="bg-background border-primary/20 h-20 w-full rounded-lg border"></div>
      </div>

      <!-- Campo: Precio -->
      <div class="space-y-1.5">
        <div class="bg-primary/10 h-4 w-16 rounded"></div>
        <div class="bg-background border-primary/20 h-10 w-full rounded-lg border"></div>
      </div>

      <!-- Campo: Stock -->
      <div class="space-y-1.5">
        <div class="bg-primary/10 h-4 w-16 rounded"></div>
        <div class="bg-background border-primary/20 h-10 w-full rounded-lg border"></div>
      </div>

      <!-- Botones de acción (Cancelar + Guardar Fruta) -->
      <div class="flex justify-end gap-3 pt-4">
        <div class="bg-primary/10 h-10 w-24 rounded-lg"></div>
        <div class="bg-primary/20 h-10 w-36 rounded-lg"></div>
      </div>
    </div>
  `,
})
export class FruitFormSkeleton {}
