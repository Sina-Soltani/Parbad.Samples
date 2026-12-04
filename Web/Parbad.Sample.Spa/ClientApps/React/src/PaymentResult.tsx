import { useEffect, useState } from 'react'
import { getOrder, type Order } from './api.ts'

export default function PaymentResult({ orderId }: { orderId: string }) {
  const [order, setOrder] = useState<Order>()
  const [error, setError] = useState('')

  useEffect(() => {
    getOrder(orderId)
      .then(setOrder)
      .catch((reason: Error) => setError(reason.message))
  }, [orderId])

  if (error) {
    return <p className="error">{error}</p>
  }

  if (!order) {
    return <p>Loading...</p>
  }

  return (
    <>
      <h2 className={order.isPaid ? 'paid' : 'not-paid'}>{order.isPaid ? 'Paid' : 'Not paid'}</h2>
      <table>
        <tbody>
          <tr>
            <th>Tracking number</th>
            <td>{order.paymentTrackingNumber}</td>
          </tr>
          <tr>
            <th>Amount</th>
            <td>{order.amount}</td>
          </tr>
          <tr>
            <th>Gateway</th>
            <td>{order.gatewayName}</td>
          </tr>
          <tr>
            <th>Gateway account</th>
            <td>{order.gatewayAccountName}</td>
          </tr>
          <tr>
            <th>Transaction code</th>
            <td>{order.transactionCode}</td>
          </tr>
          <tr>
            <th>Message</th>
            <td>{order.message}</td>
          </tr>
        </tbody>
      </table>
      <a href="/">Make another payment</a>
    </>
  )
}
