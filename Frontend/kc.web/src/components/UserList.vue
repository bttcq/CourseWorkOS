<script setup>defineProps({
    users: Array,
    username: String,
    selectedRecipient: String
});

const emit = defineEmits(['select']);

/**
 * Передает выбранного получателя родительскому компоненту.
 */
function selectRecipient(recipient) {
    emit('select', recipient);
}</script>

<template>
  <aside class="user-list">
    <h3>Чаты</h3>

    <button class="user-item"
            :class="{ 'is-selected': selectedRecipient === '*' }"
            @click="selectRecipient('*')">
      Общий чат
    </button>

    <h3>Пользователи</h3>

    <button v-for="user in users"
            v-show="user !== username"
            :key="user"
            class="user-item"
            :class="{ 'is-selected': selectedRecipient === user }"
            @click="selectRecipient(user)">
      <span class="online-dot"></span>
      {{ user }}
    </button>
  </aside>
</template>
