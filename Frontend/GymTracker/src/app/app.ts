import { Component, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';

interface NavItem {
  label: string;
  icon: string;
  route: string;
}

@Component({
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('GymTracker');

  protected readonly navItems: NavItem[] = [
    { label: 'Workouts', icon: 'pi pi-bolt', route: '/workouts' },
    { label: 'Routines', icon: 'pi pi-list-check', route: '/routines' },
    { label: 'Exercises', icon: 'pi pi-sliders-h', route: '/exercises' },
  ];
}