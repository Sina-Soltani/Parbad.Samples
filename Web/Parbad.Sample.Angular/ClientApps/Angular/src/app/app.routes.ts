import { Routes } from '@angular/router';
import { PaymentRequestPage } from './payment-request-page';
import { PaymentResultPage } from './payment-result-page';

export const routes: Routes = [
  { path: '', component: PaymentRequestPage },
  // The backend sends the customer back to this page after the payment.
  { path: 'payment-result/:id', component: PaymentResultPage },
  { path: '**', redirectTo: '' }
];
