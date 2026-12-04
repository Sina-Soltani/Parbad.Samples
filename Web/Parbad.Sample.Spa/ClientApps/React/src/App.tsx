import PaymentRequest from './PaymentRequest.tsx'
import PaymentResult from './PaymentResult.tsx'

export default function App() {
  // The backend sends the customer back to /payment-result/{orderId}. Every other address shows the payment form.
  // Two pages don't need a router package.
  const orderId = window.location.pathname.match(/^\/payment-result\/(\d+)$/)?.[1]

  return (
    <main>
      <h1>
        <a href="/">Parbad React Sample</a>
      </h1>
      {orderId ? <PaymentResult orderId={orderId} /> : <PaymentRequest />}
    </main>
  )
}
