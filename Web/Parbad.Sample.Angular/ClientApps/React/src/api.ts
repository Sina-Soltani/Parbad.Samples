// The backend (Parbad.Sample.Angular) that the Angular, React and Vue apps share.
const apiUrl = 'http://localhost:5000'

export interface PaymentRequest {
  trackingNumber: number
  generateTrackingNumberAutomatically: boolean
  amount: number
  selectedGateway: string
}

export interface PaymentRequestResult {
  isSucceed: boolean
  message: string
  transporter: GatewayTransporter | null
}

// Parbad's GatewayTransporterDescriptor: how the customer must be taken to the gateway.
export interface GatewayTransporter {
  type: 'Redirect' | 'Post'
  url: string
  form: { key: string; value: string }[] | null
}

export interface Order {
  id: number
  paymentTrackingNumber: number
  amount: number
  isPaid: boolean
  transactionCode: string | null
  gatewayName: string
  gatewayAccountName: string
  message: string | null
}

export function getGateways(): Promise<string[]> {
  return send('/payment/gateways')
}

export function requestPayment(request: PaymentRequest): Promise<PaymentRequestResult> {
  return send('/payment/pay', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(request),
  })
}

export function getOrder(id: string): Promise<Order> {
  return send(`/order/${id}`)
}

async function send<T>(path: string, init?: RequestInit): Promise<T> {
  const response = await fetch(apiUrl + path, init)

  if (!response.ok) {
    throw new Error(`The backend answered with ${response.status} ${response.statusText}.`)
  }

  return response.json()
}
