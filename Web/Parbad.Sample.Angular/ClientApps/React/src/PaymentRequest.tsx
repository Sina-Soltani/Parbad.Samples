import { useEffect, useState, type FormEvent } from 'react'
import { getGateways, requestPayment } from './api.ts'
import { transportToGateway } from './transport.ts'

export default function PaymentRequest() {
  const [gateways, setGateways] = useState<string[]>([])
  const [trackingNumber, setTrackingNumber] = useState(0)
  const [generateTrackingNumberAutomatically, setGenerateTrackingNumberAutomatically] = useState(true)
  const [amount, setAmount] = useState(1000)
  const [selectedGateway, setSelectedGateway] = useState('')
  const [error, setError] = useState('')
  const [isPaying, setIsPaying] = useState(false)

  useEffect(() => {
    getGateways()
      .then((names) => {
        setGateways(names)
        setSelectedGateway(names[0])
      })
      .catch((reason: Error) => setError(reason.message))
  }, [])

  async function pay(event: FormEvent) {
    event.preventDefault()
    setError('')
    setIsPaying(true)

    try {
      const result = await requestPayment({
        trackingNumber,
        generateTrackingNumberAutomatically,
        amount,
        selectedGateway,
      })

      if (result.isSucceed && result.transporter) {
        transportToGateway(result.transporter)
        return
      }

      setError(result.message)
    } catch (reason) {
      setError((reason as Error).message)
    }

    setIsPaying(false)
  }

  return (
    <form onSubmit={pay}>
      <label>
        <input
          type="checkbox"
          checked={generateTrackingNumberAutomatically}
          onChange={(event) => setGenerateTrackingNumberAutomatically(event.target.checked)}
        />{' '}
        Generate the tracking number automatically
      </label>
      <label>
        Tracking number
        <input
          type="number"
          required
          value={trackingNumber}
          disabled={generateTrackingNumberAutomatically}
          onChange={(event) => setTrackingNumber(event.target.valueAsNumber)}
        />
      </label>
      <label>
        Amount
        <input type="number" min="1" required value={amount} onChange={(event) => setAmount(event.target.valueAsNumber)} />
      </label>
      <label>
        Gateway
        <select value={selectedGateway} onChange={(event) => setSelectedGateway(event.target.value)}>
          {gateways.map((gateway) => (
            <option key={gateway}>{gateway}</option>
          ))}
        </select>
      </label>
      {error && <p className="error">{error}</p>}
      <button disabled={isPaying || !selectedGateway}>Pay</button>
    </form>
  )
}
