import { inject, Injectable } from '@angular/core';
import { Auth, GoogleAuthProvider, signInWithPopup } from '@angular/fire/auth';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private auth = inject(Auth);
  public isAuthenticated: boolean = false;

  async login() {
    this.auth.useDeviceLanguage();

    const provider = new GoogleAuthProvider();
    // redirect method preferred on mobile
    await signInWithPopup(this.auth, provider);
    this.isAuthenticated = true;
    return;
  }

  async signup() {
    this.auth.useDeviceLanguage();

    const provider = new GoogleAuthProvider();
    // redirect method preferred on mobile
    await signInWithPopup(this.auth, provider);
    this.isAuthenticated = true;
    return;
  }

  async logout() {
    await this.auth.signOut();
    this.isAuthenticated = false;
  }
}
