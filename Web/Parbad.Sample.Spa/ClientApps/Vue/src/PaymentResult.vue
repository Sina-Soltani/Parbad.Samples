<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { getOrder, type Order } from './api.ts'

const props = defineProps<{ orderId: string }>()

const order = ref<Order>()
const error = ref('')

onMounted(async () => {
  try {
    order.value = await getOrder(props.orderId)
  } catch (reason) {
    error.value = (reason as Error).message
  }
})
</script>

<template>
  <p v-if="error" class="error">{{ error }}</p>
  <p v-else-if="!order">Loading...</p>
  <template v-else>
    <h2 :class="order.isPaid ? 'paid' : 'not-paid'">{{ order.isPaid ? 'Paid' : 'Not paid' }}</h2>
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
    <a href="/">Make another payment</a>
  </template>
</template>
