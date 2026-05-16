import { inject, Injectable } from '@angular/core';
import { Auth } from '@angular/fire/auth';
import { GoogleAuthProvider, signInWithPopup, onAuthStateChanged, User } from 'firebase/auth';
import { BehaviorSubject } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private auth = inject(Auth);
  public user$ = new BehaviorSubject<User | null | undefined>(undefined);

  constructor() {
    onAuthStateChanged(this.auth, (user) => {
      this.user$.next(user);
    });
  }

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
    await this.auth.signOut();
  }
}
