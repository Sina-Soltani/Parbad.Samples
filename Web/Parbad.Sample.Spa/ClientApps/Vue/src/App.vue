<script setup lang="ts">
import PaymentRequest from './PaymentRequest.vue'
import PaymentResult from './PaymentResult.vue'

// The backend sends the customer back to /payment-result/{orderId}. Every other address shows the payment form.
// Two pages don't need a router package.
const orderId = window.location.pathname.match(/^\/payment-result\/(\d+)$/)?.[1]
</script>

<template>
  <main>
    <h1><a href="/">Parbad Vue Sample</a></h1>
    <PaymentResult v-if="orderId" :order-id="orderId" />
    <PaymentRequest v-else />
  </main>
</template>
