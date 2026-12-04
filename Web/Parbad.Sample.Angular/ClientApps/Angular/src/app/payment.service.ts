import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';

// The backend (Parbad.Sample.Angular) that the Angular, React and Vue apps share.
const apiUrl = 'http://localhost:5000';

export interface PaymentRequest {
  trackingNumber: number;
  generateTrackingNumberAutomatically: boolean;
  amount: number;
  selectedGateway: string;
}

export interface PaymentRequestResult {
  isSucceed: boolean;
  message: string;
  transporter: GatewayTransporter | null;
}

// Parbad's GatewayTransporterDescriptor: how the customer must be taken to the gateway.
export interface GatewayTransporter {
  type: 'Redirect' | 'Post';
  url: string;
  form: { key: string; value: string }[] | null;
}

export interface Order {
  id: number;
  paymentTrackingNumber: number;
  amount: number;
  isPaid: boolean;
  transactionCode: string | null;
  gatewayName: string;
  gatewayAccountName: string;
  message: string | null;
}

@Injectable({ providedIn: 'root' })
export class PaymentService {
  private readonly http = inject(HttpClient);

  getGateways() {
    return this.http.get<string[]>(`${apiUrl}/payment/gateways`);
  }

  requestPayment(request: PaymentRequest) {
    return this.http.post<PaymentRequestResult>(`${apiUrl}/payment/pay`, request);
  }

  getOrder(id: string) {
    return this.http.get<Order>(`${apiUrl}/order/${id}`);
  }
}
