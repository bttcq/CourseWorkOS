<script setup>import { ref } from 'vue';

const props = defineProps({
    error: String,
    busy: Boolean
});

const emit = defineEmits(['login']);

const username = ref('');

/**
 * Передает введенное имя родительскому компоненту.
 */
function submitForm() {
    const name = username.value.trim();

    if (name.length === 0 || props.busy) {
        return;
    }

    emit('login', name);
}</script>

<template>
  <div class="login-card">
    <h1>KoolChat</h1>
    <p>Вход в мессенджер</p>

    <form @submit.prevent="submitForm">
      <label for="username">Имя пользователя</label>

      <input id="username"
             v-model="username"
             type="text"
             maxlength="32"
             placeholder="Введите имя"
             required />

      <p v-if="error" class="error-message">
        {{ error }}
      </p>

      <button type="submit"
              :disabled="busy || !username.trim()">
        {{ busy ? 'Подключение...' : 'Войти' }}
      </button>
    </form>
  </div>
</template>
