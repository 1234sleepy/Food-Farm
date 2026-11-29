import { Component, ChangeDetectionStrategy } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NgbNavModule } from '@ng-bootstrap/ng-bootstrap';
import { UserModel } from '../../models/UserModel';
import { ToastrService } from 'ngx-toastr';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthStoreService } from '../../services/stores/auth.store.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-login',
  imports: [NgbNavModule, FormsModule, RouterLink, CommonModule],
  templateUrl: './login.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './login.component.css',
})
export class LoginComponent {
  constructor(
    private readonly store: AuthStoreService,
    private toastr: ToastrService,
    private router: Router,
  ) {}

  user = {} as UserModel;

  onSubmit() {
    this.store.login(this.user).subscribe({
      next: (user) => {
        this.toastr.success('Login successful');
        this.router.navigateByUrl('/profile');
      },
      error: (error) => {
        this.toastr.error('Login failed');
      },
    });
    this.user = {} as UserModel;
  }
}
