import { Component, inject, signal } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { AuthService } from './core/auth/services/auth.service';
import { LoginPageComponent } from './features/auth/pages/login-page/login-page';
import { BackendStatusService } from './core/services/backend-status.service';

interface NavItem {
  label: string;
  icon: string;
  route: string;
}

@Component({
  imports: [
    RouterOutlet,
    RouterLink,
    RouterLinkActive,
    ButtonModule,
    DialogModule,
    LoginPageComponent,
  ],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  private readonly router = inject(Router);
  protected readonly authService = inject(AuthService);
  protected readonly backendStatus = inject(BackendStatusService);

  protected readonly title = signal('GymTracker');

  protected readonly navItems: NavItem[] = [
    { label: 'Workouts', icon: 'pi pi-bolt', route: '/workouts' },
    { label: 'Routines', icon: 'pi pi-list-check', route: '/routines' },
    { label: 'Exercises', icon: 'pi pi-sliders-h', route: '/exercises' },
  ];

  openLoginDialog(): void {
    this.authService.openLoginDialog();
  }

  onAuthenticated(): void {
    this.authService.closeLoginDialog();
    this.refreshActiveRoute();
  }

  logout(openLoginAfter = false): void {
    this.authService.logout();

    if (openLoginAfter) {
      this.authService.openLoginDialog();
    }

    this.refreshActiveRoute();
  }

  private refreshActiveRoute(): void {
    const currentUrl = this.router.url;
    this.router.navigateByUrl('/', { skipLocationChange: true }).then(() => {
      this.router.navigateByUrl(currentUrl || '/workouts');
    });
  }
}