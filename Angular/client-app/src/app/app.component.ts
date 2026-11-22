import { Component, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { NavigationEnd, Router, RouterOutlet } from '@angular/router';
import { filter } from 'rxjs';

import { NgxSpinnerComponent } from 'ngx-spinner';
import { NavComponent } from './core/layout/nav/nav.component';
import { AuthStoreService } from './features/auth/services/stores/auth.store.service';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, NavComponent, NgxSpinnerComponent],
  templateUrl: './app.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './app.component.css',
})
export class AppComponent implements OnInit {
  title = 'client-app';
  isPath: boolean = false;

  constructor(
    private router: Router,
    private authService: AuthStoreService,
  ) {}
  ngOnInit(): void {
    this.router.events
      .pipe(filter((event) => event instanceof NavigationEnd))
      .subscribe((event: NavigationEnd) => {
        this.isPath =
          event.url.includes('admin') ||
          event.url.includes('login') ||
          event.url.includes('register');
      });

    this.authService.check().subscribe();
  }
}
