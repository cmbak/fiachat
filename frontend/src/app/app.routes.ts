import { Routes } from '@angular/router';
import { ChatComponent } from './chat/chat.component';

export const routes: Routes = [
  {
    path: 'chat',
    component: ChatComponent
    // TODO: Add authentication guard here when auth module is available
  }
];
