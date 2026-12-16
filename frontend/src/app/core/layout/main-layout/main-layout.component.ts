import { Component, computed, inject } from '@angular/core';
import { Data, NavigationEnd, Router, RouterOutlet } from '@angular/router';
import { NavbarComponent } from '../navbar/navbar.component';
import { SidebarComponent } from '../sidebar/sidebar.component';
import { FooterComponent } from '../footer/footer.component';
import { toSignal } from '@angular/core/rxjs-interop';
import { filter, map, startWith } from 'rxjs';

@Component({
  selector: 'app-main-layout',
  imports: [NavbarComponent, SidebarComponent, FooterComponent, RouterOutlet],
  templateUrl: './main-layout.component.html',
  styleUrl: './main-layout.component.css',
})
export class MainLayoutComponent {
  private router = inject(Router);

  private routeData = toSignal(
    this.router.events.pipe(
      filter((e) => e instanceof NavigationEnd),
      startWith(null),
      map(() => {
        let route = this.router.routerState.snapshot.root;
        const data: Data = { ...route.data };
        while (route.firstChild) {
          route = route.firstChild;
          Object.assign(data, route.data);
        }
        return data;
      }),
    ),
    { initialValue: {} as Data },
  );

  showHeader = computed(() => this.routeData()['header'] !== false);
  showSidebar = computed(() => this.routeData()['sidebar'] !== false);
  showFooter = computed(() => this.routeData()['footer'] !== false);
}
