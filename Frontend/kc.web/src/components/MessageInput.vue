<script setup>
import { ref } from 'vue';

const props = defineProps({
      modelValue: String,
      busy: Boolean
});

const emit = defineEmits([
      'update:modelValue',
      'send',
      'send-file'
]);

const fileInput = ref(null);

/**
   * Передаёт введённый текст родительскому компоненту.
   */
function updateText(event) {
      const text = event.target.value;

      emit('update:modelValue', text);
}

/**
   * Проверяет сообщение и передаёт команду на отправку.
   */
function submitMessage() {
      if (props.busy) {
          return;
      }

      if (props.modelValue.trim() === '') {
          return;
      }

      emit('send');
}

/**
   * Открывает окно выбора файла.
   */
function selectFile() {
      if (fileInput.value !== null) {
          fileInput.value.click();
      }
}

/**
   * Передаёт выбранный файл родительскому компоненту.
   */
function handleFileChange(event) {
      const file = event.target.files[0];

      if (file) {
          emit('send-file', file);
      }

      event.target.value = '';
}
</script>

<template>
  <form class="message-input" @submit.prevent="submitMessage">

    <input ref="fileInput"
           type="file"
           hidden
           @change="handleFileChange" />

    <button type="button"
            class="attach-button"
            :disabled="busy"
            @click="selectFile">
      Отправить файл
    </button>

    <input type="text"
           placeholder="Введите сообщение..."
           maxlength="4000"
           :value="modelValue"
           :disabled="busy"
           @input="updateText" />

    <button type="submit"
            :disabled="busy || modelValue.trim() === ''">
      Отправить
    </button>

  </form>
</template>
