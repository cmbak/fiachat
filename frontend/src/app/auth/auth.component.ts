import { Component, inject, Input, signal } from '@angular/core';
import { AuthService } from '../services/auth.service';
import { AuthMode } from '../../types/AuthMode';

@Component({
  selector: 'app-auth',
  imports: [],
  templateUrl: './auth.component.html',
  styleUrl: './auth.component.css',
})
export class AuthComponent {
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
