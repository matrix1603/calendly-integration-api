<template>
  <WelcomeItem>
    <template #heading>Connect Calendly</template>

    Sign in with Calendly to authorise this application.
    <button @click="redirectToLink">Login</button>
  </WelcomeItem>
</template>

<script setup lang="ts">
import WelcomeItem from './WelcomeItem.vue'

const apiBaseUrl = import.meta.env.VITE_API_BASE_URL

// The API builds the authorisation URL from its own configuration, so the
// client ID and redirect URI are never hard-coded in the browser.
const redirectToLink = async () => {
  const response = await fetch(`${apiBaseUrl}/calendly/app-url`)
  window.location.href = await response.text()
}
</script>
