import { CommonModule } from '@angular/common';
import {
  Component,
  ChangeDetectionStrategy,
  inject,
  OnInit,
  signal,
} from '@angular/core';
import { RouterLink } from '@angular/router';
import { CardStoreService } from '../../../features/cart/services/storage/card.store.service';
import { AuthStoreService } from '../../../features/auth/services/stores/auth.store.service';
import { map } from 'rxjs';
import { UserAuth } from '../../../features/auth/models/userAuth';

@Component({
  selector: 'app-nav',
  imports: [CommonModule, RouterLink],
  templateUrl: './nav.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './nav.component.css',
})
export class NavComponent implements OnInit {
  accountService = inject(AuthStoreService);
  cardService = inject(CardStoreService);

  user = signal<UserAuth | null>(null);

  ngOnInit() {
    return this.accountService.getAuthState().subscribe((user) => {
      this.user.set(user);
    });
  }

  logout() {
    this.accountService.logout().subscribe({
      next: () => {
        this.user.set(null);
      },
    });
  }
}
