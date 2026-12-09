import { PLATFORM_ID } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { describe, it, expect, vi, beforeEach } from 'vitest';
import { BreakpointService } from './breakpoint.service';

describe('BreakpointService', () => {
  // Guardamos el callback que el servicio registra en addEventListener('change', callback)
  let changeListener: ((event: MediaQueryListEvent) => void) | null = null;

  function configMatchMedia(matchesInicial: boolean) {
    changeListener = null;

    Object.defineProperty(window, 'matchMedia', {
      writable: true,
      value: vi.fn().mockImplementation((query: string) => ({
        matches: matchesInicial,
        media: query,
        addEventListener: vi.fn((evento: string, callback: (e: MediaQueryListEvent) => void) => {
          if (evento === 'change') {
            changeListener = callback;
          }
        }),
        removeEventListener: vi.fn(),
      })),
    });
  }

  beforeEach(() => {
    TestBed.resetTestingModule();
  });

  it('debe iniciar isMobile en false cuando la pantalla es de escritorio (>= 768px)', () => {
    // Arrange
    configMatchMedia(false);

    // Act
    const service = TestBed.inject(BreakpointService);

    // Assert
    expect(window.matchMedia).toHaveBeenCalledWith('(max-width: 767px)');
    expect(service.isMobile()).toBe(false);
  });

  it('debe iniciar isMobile en true cuando la pantalla es móvil (<= 767px)', () => {
    // Arrange
    configMatchMedia(true);

    // Act
    const service = TestBed.inject(BreakpointService);

    // Assert
    expect(service.isMobile()).toBe(true);
  });

  it('debe actualizar isMobile dinámicamente cuando cambia el tamaño de ventana', () => {
    // Arrange: arrancamos en escritorio
    configMatchMedia(false);
    const service = TestBed.inject(BreakpointService);
    expect(service.isMobile()).toBe(false);

    // Act: simulamos que la ventana se encoge a móvil disparando el evento 'change'
    expect(changeListener).not.toBeNull();
    changeListener!({ matches: true } as MediaQueryListEvent);

    // Assert
    expect(service.isMobile()).toBe(true);

    // Act: simulamos volver a escritorio
    changeListener!({ matches: false } as MediaQueryListEvent);

    // Assert
    expect(service.isMobile()).toBe(false);
  });

  it('debe mantener isMobile en false sin tocar window cuando no es navegador (SSR)', () => {
    // Arrange: simulamos entorno de servidor
    const matchMediaSpy = vi.fn();
    Object.defineProperty(window, 'matchMedia', {
      writable: true,
      value: matchMediaSpy,
    });

    TestBed.configureTestingModule({
      providers: [{ provide: PLATFORM_ID, useValue: 'server' }],
    });

    // Act
    const service = TestBed.inject(BreakpointService);

    // Assert
    expect(matchMediaSpy).not.toHaveBeenCalled();
    expect(service.isMobile()).toBe(false);
  });
});
