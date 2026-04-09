import { Component, inject, Input, signal } from '@angular/core';
import { AuthService } from '../services/auth.service';
import { AuthMode } from '../../types/AuthMode';

@Component({
  selector: 'app-auth-btn',
  imports: [],
  templateUrl: './auth-button.component.html',
  styleUrl: './auth-button.component.css',
})
export class AuthButtonComponent {
  auth = inject(AuthService);

  @Input({ required: true }) mode!: AuthMode;

  buttonText =
    this.mode === AuthMode.Login ? 'Log in with Google' : 'Signup with Google';

  async handleClick() {
    try {
      if (this.mode === AuthMode.Login) {
        await this.auth.login();
      } else {
        await this.auth.signup();
      }
    } catch (error: any) {
      console.log(error);
    }
  }
}
