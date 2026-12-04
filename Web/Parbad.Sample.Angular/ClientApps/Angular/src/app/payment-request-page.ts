import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { PaymentRequest, PaymentService } from './payment.service';
import { transportToGateway } from './transport';

@Component({
  selector: 'app-payment-request-page',
  imports: [FormsModule],
  template: `
    <form ngNativeValidate (ngSubmit)="pay()">
      <label>
        <input
          type="checkbox"
          name="generateTrackingNumberAutomatically"
          [(ngModel)]="request.generateTrackingNumberAutomatically"
        />
        Generate the tracking number automatically
      </label>
      <label>
        Tracking number
        <input
          type="number"
          name="trackingNumber"
          required
          [(ngModel)]="request.trackingNumber"
          [disabled]="request.generateTrackingNumberAutomatically"
        />
      </label>
      <label>
        Amount
        <input type="number" name="amount" min="1" required [(ngModel)]="request.amount" />
      </label>
      <label>
        Gateway
        <select name="selectedGateway" [(ngModel)]="request.selectedGateway">
          @for (gateway of gateways(); track gateway) {
            <option [value]="gateway">{{ gateway }}</option>
          }
        </select>
      </label>
      @if (error()) {
        <p class="error">{{ error() }}</p>
      }
      <button [disabled]="isPaying() || !request.selectedGateway">Pay</button>
    </form>
  `
})
export class PaymentRequestPage implements OnInit {
  private readonly paymentService = inject(PaymentService);

  protected readonly gateways = signal<string[]>([]);
  protected readonly error = signal('');
  protected readonly isPaying = signal(false);
  protected readonly request: PaymentRequest = {
    trackingNumber: 0,
    generateTrackingNumberAutomatically: true,
    amount: 1000,
    selectedGateway: ''
  };

  ngOnInit() {
    this.paymentService.getGateways().subscribe({
      next: (names) => {
        this.request.selectedGateway = names[0];
        this.gateways.set(names);
      },
      error: (reason: Error) => this.error.set(reason.message)
    });
  }

  protected pay() {
    this.error.set('');
    this.isPaying.set(true);

    this.paymentService.requestPayment(this.request).subscribe({
      next: (result) => {
        if (result.isSucceed && result.transporter) {
          transportToGateway(result.transporter);
          return;
        }

        this.error.set(result.message);
        this.isPaying.set(false);
      },
      error: (reason: Error) => {
        this.error.set(reason.message);
        this.isPaying.set(false);
      }
    });
  }
}
