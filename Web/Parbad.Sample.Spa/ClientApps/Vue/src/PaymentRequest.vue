<script setup lang="ts">
import { onMounted, reactive, ref } from 'vue'
import { getGateways, requestPayment, type PaymentRequest } from './api.ts'
import { transportToGateway } from './transport.ts'

const gateways = ref<string[]>([])
const request = reactive<PaymentRequest>({
  trackingNumber: 0,
  generateTrackingNumberAutomatically: true,
  amount: 1000,
  selectedGateway: '',
})
const error = ref('')
const isPaying = ref(false)

onMounted(async () => {
  try {
    gateways.value = await getGateways()
    request.selectedGateway = gateways.value[0]
  } catch (reason) {
    error.value = (reason as Error).message
  }
})

async function pay() {
  error.value = ''
  isPaying.value = true

  try {
    const result = await requestPayment(request)

    if (result.isSucceed && result.transporter) {
      transportToGateway(result.transporter)
      return
    }

    error.value = result.message
  } catch (reason) {
    error.value = (reason as Error).message
  }

  isPaying.value = false
}
</script>

<template>
  <form @submit.prevent="pay">
    <label>
      <input v-model="request.generateTrackingNumberAutomatically" type="checkbox" />
      Generate the tracking number automatically
    </label>
    <label>
      Tracking number
      <input
        v-model="request.trackingNumber"
        type="number"
        required
        :disabled="request.generateTrackingNumberAutomatically"
      />
    </label>
    <label>
      Amount
      <input v-model="request.amount" type="number" min="1" required />
    </label>
    <label>
      Gateway
      <select v-model="request.selectedGateway">
        <option v-for="gateway in gateways" :key="gateway">{{ gateway }}</option>
      </select>
    </label>
    <p v-if="error" class="error">{{ error }}</p>
    <button :disabled="isPaying || !request.selectedGateway">Pay</button>
  </form>
</template>
