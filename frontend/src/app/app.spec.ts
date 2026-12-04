import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { By } from '@angular/platform-browser';
import { App } from './app'; // Ajusta el nombre si tu clase se llama AppComponent

describe('App', () => {
    beforeEach(async () => {
        await TestBed.configureTestingModule({
            imports: [App],
            providers: [
                provideRouter([]), // Necesario porque el template usa <router-outlet> y routerLink
            ],
        }).compileComponents();
    });

    it('debe crear el componente principal', () => {
        const fixture = TestBed.createComponent(App);
        const app = fixture.componentInstance;
        expect(app).toBeTruthy();
    });

    it('debe renderizar el router-outlet y el contenedor de notificaciones', () => {
        const fixture = TestBed.createComponent(App);
        fixture.detectChanges();

        const routerOutlet = fixture.debugElement.query(By.css('router-outlet'));
        const toastContainer = fixture.debugElement.query(By.css('app-toast-container'));

        expect(routerOutlet).toBeTruthy();
        expect(toastContainer).toBeTruthy();
    });
});