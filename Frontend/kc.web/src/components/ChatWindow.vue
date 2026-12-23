<script setup>
import {
      getImageUrl,
      downloadFile
} from '../services/fileUtils.js';

defineProps({
      messages: Array,
      username: String
});

/**
   * Преобразует время отправки сообщения
   * в удобный для пользователя формат.
   */
function formatTime(timestamp) {
      const date = new Date(timestamp);

      return date.toLocaleTimeString('ru-RU', {
          hour: '2-digit',
          minute: '2-digit'
      });
}
</script>

<template>
  <div class="message-list">

    <p v-if="messages.length === 0" class="empty-chat">
      Сообщений пока нет
    </p>

    <div v-for="message in messages"
         :key="message.id"
         class="message"
         :class="{ 'own-message': message.sender === username }">
      <div class="message-sender">
        {{ message.sender }}
      </div>

      <div v-if="message.type === 'text'"
           class="message-content">
        {{ message.content }}
      </div>

      <div v-else-if="message.type === 'image'"
           class="image-message">
        <img :src="getImageUrl(message)"
             :alt="message.fileName"
             class="message-image" />

        <button class="download-button"
                @click="downloadFile(message)">
          Скачать изображение
        </button>
      </div>

      <div v-else-if="message.type === 'file'"
           class="file-message">
        <span>{{ message.fileName }}</span>

        <button class="download-button"
                @click="downloadFile(message)">
          Скачать файл
        </button>
      </div>

      <div class="message-time">
        {{ formatTime(message.timestamp) }}
      </div>
    </div>

  </div>
</template>
