import { Component, inject, Input, output, signal } from '@angular/core';
import { AuthService } from '../services/auth.service';
import { AuthMode } from '../../types/AuthMode';

@Component({
  selector: 'app-auth-btn',
  imports: [],
  templateUrl: './auth-button.component.html',
  styleUrl: './auth-button.component.css',
})
export class AuthButtonComponent {
  @Input({ required: true }) mode!: AuthMode;

  auth = inject(AuthService);
  onAuthentication = output();

  get buttonText() {
    return this.mode === AuthMode.Login ? 'Log in with Google' : 'Signup with Google';
  }

  async handleClick() {
    try {
      if (this.mode === AuthMode.Login) {
        await this.auth.login();
      } else {
        await this.auth.signup();
      }
      this.onAuthentication.emit();
    } catch (error: any) {
      console.log(error);
    }
  }
}
