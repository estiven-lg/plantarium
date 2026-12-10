import { Component } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-fruit-card-skeleton',
  styles: ``,
  template: `
    <article class="bg-surface border-primary/20 h-24 animate-pulse rounded-xl border p-4">
      <div class="flex h-full w-full items-center gap-4">
        <div class="bg-primary/15 aspect-square h-full shrink-0 rounded-lg"></div>

        <div class="flex-1 space-y-2">
          <div class="bg-primary/15 h-5 w-1/2 rounded-md"></div>
          <div class="space-y-1">
            <div class="bg-primary/10 h-2.5 w-full rounded"></div>
            <div class="bg-primary/10 h-2.5 w-4/5 rounded"></div>
          </div>
        </div>
      </div>
    </article>
  `,
})
export class FruitCardSkeleton {}
