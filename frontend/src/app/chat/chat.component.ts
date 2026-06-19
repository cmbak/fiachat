import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../services/auth.service';
import { ModalComponent } from '../modal/modal.component';
import { AuthButtonComponent } from '../auth-button/auth-button.component';
import { AuthMode } from '../../types/AuthMode';

interface ChatMessage {
  sender: 'user' | 'ai';
  text: string;
}

@Component({
  selector: 'app-chat',
  standalone: true,
  imports: [CommonModule, FormsModule, ModalComponent, AuthButtonComponent],
  templateUrl: './chat.component.html',
  styleUrls: ['./chat.component.css'],
})
export class ChatComponent {
  authService = inject(AuthService);
  AuthMode = AuthMode;

  messages: ChatMessage[] = [
    {
      sender: 'user',
      text: 'What was the decision in the Hamilton vs Alonso incident at Turn 3 in 2016?',
    },
    {
      sender: 'ai',
      text: 'Based on FIA stewarding records, that incident was reviewed and resulted in a standard penalty assessment. The stewards determined the collision was a racing incident. For more specific details, please refer to the official FIA documentation.',
    },
  ];

  inputText: string = '';

  sendMessage(): void {
    // TODO functionality
  }
}
