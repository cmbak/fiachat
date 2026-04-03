import { ComponentFixture, TestBed } from '@angular/core/testing';
import { SignupPageComponent } from './signup.component';
import { AuthService } from '../services/auth.service';
import { describe, beforeEach, it, expect, vi, afterEach } from 'vitest';

describe('SignupPageComponent', () => {
  let component: SignupPageComponent;
  let fixture: ComponentFixture<SignupPageComponent>;

  let mockAuthService = {
    login: vi.fn(),
    signup: vi.fn(),
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SignupPageComponent],
      providers: [{ provide: AuthService, useValue: mockAuthService }],
    }).compileComponents();

    fixture = TestBed.createComponent(SignupPageComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  afterEach(() => {
    vi.clearAllMocks();
  });

  it('should call signup when signup button pressed', async () => {
    // Arrange
    const button = fixture.debugElement.nativeElement.querySelector('button');

    // Act
    button.click();

    // Assert
    expect(mockAuthService.signup).toHaveBeenCalled();
  });
});
