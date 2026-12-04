import { Component, effect, input, signal } from '@angular/core';
import { Image, LucideAngularModule } from 'lucide-angular';

@Component({
  imports: [LucideAngularModule],
  selector: 'app-image-preview',
  styles: ``,
  templateUrl: './image-preview.html',
})
export class ImagePreview {
  private readonly imageIcon = Image;
  url = input<string | null>();
  alt = input<string>('Image preview');
  loadError = signal<boolean>(false);

  constructor() {
    // Si la URL cambia, reseteamos el estado de error
    effect(() => {
      this.url(); 
      this.loadError.set(false);
    });
  }

  onLoad(): void {
    this.loadError.set(false);
  }

  onLoadError(): void {
    console.error('Image failed to load:', this.url());
    this.loadError.set(true);
  }
}
