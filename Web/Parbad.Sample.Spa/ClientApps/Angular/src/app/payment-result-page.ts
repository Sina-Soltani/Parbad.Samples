import { Component, OnInit, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Order, PaymentService } from './payment.service';

@Component({
  selector: 'app-payment-result-page',
  imports: [RouterLink],
  template: `
    @if (error()) {
      <p class="error">{{ error() }}</p>
    } @else if (order(); as order) {
      <h2 [class]="order.isPaid ? 'paid' : 'not-paid'">{{ order.isPaid ? 'Paid' : 'Not paid' }}</h2>
      <table>
        <tbody>
          <tr>
            <th>Tracking number</th>
            <td>{{ order.paymentTrackingNumber }}</td>
          </tr>
          <tr>
            <th>Amount</th>
            <td>{{ order.amount }}</td>
          </tr>
          <tr>
            <th>Gateway</th>
            <td>{{ order.gatewayName }}</td>
          </tr>
          <tr>
            <th>Gateway account</th>
            <td>{{ order.gatewayAccountName }}</td>
          </tr>
          <tr>
            <th>Transaction code</th>
            <td>{{ order.transactionCode }}</td>
          </tr>
          <tr>
            <th>Message</th>
            <td>{{ order.message }}</td>
          </tr>
        </tbody>
      </table>
      <a routerLink="/">Make another payment</a>
    } @else {
      <p>Loading...</p>
    }
  `
})
export class PaymentResultPage implements OnInit {
  private readonly paymentService = inject(PaymentService);

  // The :id of the route.
  readonly id = input.required<string>();

  protected readonly order = signal<Order | undefined>(undefined);
  protected readonly error = signal('');

  ngOnInit() {
    this.paymentService.getOrder(this.id()).subscribe({
      next: (order) => this.order.set(order),
      error: (reason: Error) => this.error.set(reason.message)
    });
  }
}
