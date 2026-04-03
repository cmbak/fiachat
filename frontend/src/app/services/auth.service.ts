import { inject, Injectable } from '@angular/core';
import { Auth, GoogleAuthProvider, signInWithPopup } from '@angular/fire/auth';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private auth = inject(Auth);

  async login() {
    this.auth.useDeviceLanguage();

    const provider = new GoogleAuthProvider();
    // redirect method preferred on mobile
    return await signInWithPopup(this.auth, provider);
  }

  async signup() {
    this.auth.useDeviceLanguage();

    const provider = new GoogleAuthProvider();
    // redirect method preferred on mobile
    return await signInWithPopup(this.auth, provider);
  }

  async logout() {
    return await this.auth.signOut();
  }
}
