<template>
  <div class="about">
    <h1>Calendly connection</h1>
    <p>Value of "code" query parameter: {{ codeValue }}</p>
    <p>{{ status }}</p>
  </div>
</template>

<script setup lang="ts">
import { onMounted, ref } from 'vue'

const apiBaseUrl = import.meta.env.VITE_API_BASE_URL
const codeValue = ref('')
const status = ref('')

// The code is exchanged for tokens by the API, which holds the client
// secret. The secret must never be shipped to the browser.
const exchangeCode = async () => {
  try {
    const response = await fetch(`${apiBaseUrl}/calendly/token`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(codeValue.value)
    })

    if (response.ok) {
      const responseData = await response.json()

      localStorage.setItem('access_token', responseData.access_token)
      localStorage.setItem('refresh_token', responseData.refresh_token)
      status.value = 'Connected.'
    } else {
      status.value = 'Token exchange failed.'
      console.error('API call failed')
    }
  } catch (error) {
    status.value = 'Token exchange failed.'
    console.error('API call failed', error)
  }
}

onMounted(() => {
  codeValue.value = new URLSearchParams(window.location.search).get('code') ?? ''
  if (codeValue.value) {
    exchangeCode()
  }
})
</script>

<style>
@media (min-width: 1024px) {
  .about {
    min-height: 100vh;
    display: flex;
    align-items: center;
  }
}
</style>
