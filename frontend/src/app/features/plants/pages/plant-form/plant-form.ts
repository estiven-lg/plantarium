import { Component, OnInit, inject, input, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ArrowLeft, LucideAngularModule, Save, Sprout, Trash } from 'lucide-angular';
import { PlantsService } from '@features/plants/services/plants.service';
import { PlantFormSkeleton } from '@features/plants/components/plant-form-skeleton/plant-form-skeleton';
import { PlantDeleteModal } from '@features/plants/components/plant-delete-modal/plant-delete-modal';
import { ToastService } from '@core/services/toast.service';
import { BreakpointService } from '@core/services/breakpoint.service';
import { ImagePreview } from '@shared/components/image-preview/image-preview';

@Component({
  selector: 'app-plant-form',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    RouterLink,
    LucideAngularModule,
    PlantFormSkeleton,
    PlantDeleteModal,
    ImagePreview,
  ],
  templateUrl: './plant-form.html',
})
export class PlantForm implements OnInit {
  readonly arrowLeftIcon = ArrowLeft;
  readonly plantsIcon = Sprout;
  readonly deleteIcon = Trash;
  readonly saveIcon = Save;
  private readonly breakpointService = inject(BreakpointService);
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly plantsService = inject(PlantsService);
  private readonly router = inject(Router);
  private readonly toast = inject(ToastService);

  isMobile = this.breakpointService.isMobile;
  showDeleteModal = signal<boolean>(false);
  isDeleting = signal<boolean>(false);
  previewImageUrl = signal<string | null>(null);

  id = input.required<string>();
  isSubmitting = signal<boolean>(false);
  isLoading = signal<boolean>(false);

  // form structure with validation rules
  form = this.fb.group({
    name: ['', [Validators.required, Validators.minLength(3)]],
    scientificName: ['', [Validators.required]],
    description: ['', []],
    price: [0, [Validators.required, Validators.min(0)]],
    imageUrl: ['', []],
  });

  ngOnInit(): void {
    const plantId = this.id();

    // if plantId is not 'new', we are in edit mode, so we fetch the plant data and populate the form
    if (plantId && plantId !== 'new') {
      this.isLoading.set(true);
      this.plantsService.getById(plantId).subscribe({
        next: (plant) => {
          this.form.patchValue({
            name: plant.name ?? '',
            scientificName: plant.scientificName ?? '',
            description: plant.description ?? '',
            price: plant.price ?? 0,
            imageUrl: plant.imageUrl ?? '',
          });

          this.previewImageUrl.set(plant.imageUrl ?? null);
          this.isLoading.set(false);
        },
        error: (err) => {
          console.error('Error al cargar la planta:', err);
          this.isLoading.set(false);
        },
      });
    }
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);

    const payload = this.form.getRawValue();
    const plantId = this.id();

    let request$;
    console.log('Plant ID:', plantId);

    if (plantId == 'new') {
      // Modo Creación
      request$ = this.plantsService.create(payload);
    } else {
      // Modo Edición
      request$ = this.plantsService.update(plantId, payload);
    }

    request$.subscribe({
      next: () => {
        this.router.navigate(['/plants']);
        this.toast.success('Planta guardada exitosamente');
      },
      error: () => {
        this.isSubmitting.set(false);
        this.toast.error('Error al guardar la planta. Por favor, inténtalo de nuevo.');
      },
    });
  }

  onConfirmDelete(): void {
    const plantId = this.id();
    if (!plantId) return;

    this.isDeleting.set(true);

    this.plantsService.delete(plantId).subscribe({
      next: () => {
        this.isDeleting.set(false);
        this.showDeleteModal.set(false);
        this.toast.success('Planta eliminada exitosamente');
        this.router.navigate(['/plants']);
      },
      error: () => {
        this.isDeleting.set(false);
        this.showDeleteModal.set(false);
        this.toast.error('Error al eliminar la planta. Por favor, inténtalo de nuevo.');
      },
    });
  }

  onBlurImageUrl(): void {
    const imageUrl = this.form.get('imageUrl')?.value;
    this.previewImageUrl.set(imageUrl || null);
  }
}
