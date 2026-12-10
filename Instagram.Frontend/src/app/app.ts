
import { Component, inject } from '@angular/core';
import { Router, RouterOutlet, NavigationEnd } from '@angular/router';
import { filter } from 'rxjs';
import { Sidebar } from './layout/sidebar/sidebar';
import { AuthService } from './core/services/auth.service';
import { CommonModule } from '@angular/common';
@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, RouterOutlet, Sidebar],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {
  private router = inject(Router);
  private authService = inject(AuthService);

  showSidebar = false;

  constructor() {
    this.updateSidebar();

    this.router.events
      .pipe(filter(event => event instanceof NavigationEnd))
      .subscribe(() => this.updateSidebar());
  }

  private updateSidebar(): void {
    const currentUrl = this.router.url;

    const isAuthPage =
      currentUrl === '/login' ||
      currentUrl === '/register' ||
      currentUrl === '/';

    this.showSidebar = !isAuthPage && this.authService.isLoggedIn();
  }
}
