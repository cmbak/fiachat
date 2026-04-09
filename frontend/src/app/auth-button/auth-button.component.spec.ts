import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AuthButtonComponent } from './auth-button.component';
import { describe, beforeEach, it, expect, vi } from 'vitest';
import { AuthService } from '../services/auth.service';
import { AuthMode } from '../../types/AuthMode';

describe('AuthButtonComponent', () => {
  let component: AuthButtonComponent;
  let fixture: ComponentFixture<AuthButtonComponent>;

  let mockAuthService = {
    signup: vi.fn(),
    login: vi.fn(),
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AuthButtonComponent],
      providers: [{ provide: AuthService, useValue: mockAuthService }],
    }).compileComponents();

    fixture = TestBed.createComponent(AuthButtonComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  describe('signup mode', () =>
    it('should call signup when button pressed', () => {
      // Arrange
      component.mode = AuthMode.Signup;
      const button = fixture.debugElement.nativeElement.querySelector('button');

      // Act
      button.click();

      // Assert
      expect(mockAuthService.signup).toHaveBeenCalled();
    }));

  describe('login mode', () => {
    it('should call login when button pressed', () => {
      // Arrange
      component.mode = AuthMode.Login;
      const button = fixture.debugElement.nativeElement.querySelector('button');

      // Act
      button.click();

      // Assert
      expect(mockAuthService.login).toHaveBeenCalled();
    });
  });
});
