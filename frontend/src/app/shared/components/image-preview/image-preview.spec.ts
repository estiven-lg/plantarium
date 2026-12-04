import { ComponentFixture, TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser';
import { describe, it, expect, beforeEach } from 'vitest';
import { ImagePreview } from './image-preview';

describe('ImagePreview', () => {
    let fixture: ComponentFixture<ImagePreview>;

    beforeEach(async () => {
        await TestBed.configureTestingModule({
            // Como es standalone y ya importa LucideAngularModule internamente, basta con importarlo aquí
            imports: [ImagePreview],
        }).compileComponents();

        fixture = TestBed.createComponent(ImagePreview);

    });

    it('debe mostrar el estado de respaldo (@else) cuando no se proporciona URL', () => {
        // Arrange: dejamos el input() vacío o null
        fixture.componentRef.setInput('url', '');
        fixture.detectChanges();

        // Assert: no debe existir <img> y sí el ícono de respaldo
        const img = fixture.debugElement.query(By.css('img'));
        const fallbackIcon = fixture.debugElement.query(By.css('lucide-icon'));

        expect(img).toBeNull();
        expect(fallbackIcon).toBeTruthy();
    });

    it('debe renderizar la etiqueta <img> con el src y alt asignados mediante input()', () => {
        // Arrange
        fixture.componentRef.setInput('url', 'https://ejemplo.com/aguacate.jpg');
        fixture.componentRef.setInput('alt', 'Vista previa de aguacate');
        fixture.detectChanges();

        // Assert
        const img = fixture.debugElement.query(By.css('img'));
        expect(img).toBeTruthy();
        expect(img.nativeElement.getAttribute('src')).toBe('https://ejemplo.com/aguacate.jpg');
        expect(img.nativeElement.getAttribute('alt')).toBe('Vista previa de aguacate');
    });



    it('debe reiniciar el estado de error automáticamente cuando cambia el input() de url (linkedSignal)', () => {
        // Arrange: 1) cargamos una URL rota y provocamos el error
        fixture.componentRef.setInput('url', 'https://ejemplo.com/rota.jpg');
        fixture.detectChanges();

        expect(fixture.debugElement.query(By.css('img'))).toBeTruthy();

        fixture.debugElement.query(By.css('img')).triggerEventHandler('error', new Event('error'));
        fixture.detectChanges();
        expect(fixture.debugElement.query(By.css('img'))).toBeNull();

        // Act: 2) el usuario corrige la URL en el formulario padre
        fixture.componentRef.setInput('url', 'https://ejemplo.com/valida.jpg');
        fixture.detectChanges();

        // Assert: linkedSignal reseteó loadError a false y vuelve a renderizar <img>
        const nuevaImg = fixture.debugElement.query(By.css('img'));
        expect(nuevaImg).toBeTruthy();
        expect(nuevaImg.nativeElement.getAttribute('src')).toBe('https://ejemplo.com/valida.jpg');
    });
});