import { TestBed } from '@angular/core/testing';
import { ToastService } from './toast.service';
import { describe, it, expect, beforeEach } from 'vitest';

describe('ToastService', () => {
  let service: ToastService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ToastService);
  });

  it('debe agregarse un toast a la señal cuando se llama a show()', () => {
    // Act
    service.show('Semilla guardada', 'success');

    // Assert
    const lista = service.toasts(); // leemos la signal
    expect(lista.length).toBe(1);
    expect(lista[0].message).toBe('Semilla guardada');
    expect(lista[0].type).toBe('success');
  });

  it('debe eliminar el toast manualmente al llamar a dismiss()', () => {
    // Arrange
    service.show('Error al cargar', 'error');
    const id = service.toasts()[0].id;

    // Act
    service.dismiss(id);

    // Assert
    expect(service.toasts().length).toBe(0);
  });
});
