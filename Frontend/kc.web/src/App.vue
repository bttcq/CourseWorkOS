<script setup>
import { ref, computed, onBeforeUnmount } from 'vue';

import LoginForm from './components/LoginForm.vue';
import UserList from './components/UserList.vue';
import ChatWindow from './components/ChatWindow.vue';
import MessageInput from './components/MessageInput.vue';
import { createFileMessage } from './services/fileUtils.js';

import {
      login,
      logout,
      getUsers,
      sendMessage,
      getMessages
} from './services/api.js';

const session = ref(null);
const error = ref('');
const busy = ref(false);

const users = ref([]);
const selectedRecipient = ref('*');

const messages = ref([]);
const messageText = ref('');
const sending = ref(false);
const sendError = ref('');
const usersError = ref('');
const messagesError = ref('');

let lastMessageId = 0;
let usersTimer = null;
let messagesTimer = null;

const visibleMessages = computed(getVisibleMessages);

/**
   * Подключает пользователя к серверу.
   */
async function handleLogin(username) {
      error.value = '';
      busy.value = true;

      try {
          session.value = await login(username);

          lastMessageId = session.value.lastMessageId;

          pollUsers(session.value.token);
          pollMessages(session.value.token);
      } catch (exception) {
          error.value = exception.message;
      } finally {
          busy.value = false;
      }
}

/**
   * Проверяет, является ли сессия текущей.
   */
function isCurrentSession(token) {
      if (session.value === null) {
          return false;
      }

      return session.value.token === token;
}

/**
   * Периодически получает список пользователей.
   */
async function pollUsers(token) {
      try {
          const result = await getUsers(token);

          if (!isCurrentSession(token)) {
              return;
          }

          users.value = result;
          usersError.value = '';

          if (selectedRecipient.value !== '*') {
              if (!users.value.includes(selectedRecipient.value)) {
                  selectRecipient('*');
              }
          }
      } catch (exception) {
          if (!isCurrentSession(token)) {
              return;
          }

          if (exception.status === 401) {
              clearSession();
              error.value = exception.message;
          } else {
              usersError.value = exception.message;
          }
      } finally {
          if (isCurrentSession(token)) {
              usersTimer = setTimeout(pollUsers, 5000, token);
          }
      }
}

/**
   * Периодически получает новые сообщения с сервера.
   */
async function pollMessages(token) {
      try {
          const result = await getMessages(token, lastMessageId);

          if (!isCurrentSession(token)) {
              return;
          }

          for (const message of result) {
              if (message.id > lastMessageId) {
                  messages.value.push(message);
                  lastMessageId = message.id;
              }
          }

          messagesError.value = '';
      } catch (exception) {
          if (!isCurrentSession(token)) {
              return;
          }

          if (exception.status === 401) {
              clearSession();
              error.value = exception.message;
          } else {
              messagesError.value = exception.message;
          }
      } finally {
          if (isCurrentSession(token)) {
              messagesTimer = setTimeout(
                  pollMessages, 1000, token
              );
          }
      }
}

/**
   * Возвращает сообщения выбранного чата.
   */
function getVisibleMessages() {
      const result = [];

      if (session.value === null) {
          return result;
      }

      const username = session.value.username;
      const recipient = selectedRecipient.value;

      for (const message of messages.value) {
          if (recipient === '*') {
              if (message.recipient === '*') {
                  result.push(message);
              }
          } else {
              const outgoing =
                  message.sender === username &&
                  message.recipient === recipient;

              const incoming =
                  message.sender === recipient &&
                  message.recipient === username;

              if (outgoing || incoming) {
                  result.push(message);
              }
          }
      }

      return result;
}

/**
   * Выбирает получателя сообщений.
   */
function selectRecipient(recipient) {
      selectedRecipient.value = recipient;
      sendError.value = '';
}

/**
   * Отправляет текстовое сообщение на сервер.
   */
async function handleSendMessage() {
      if (session.value === null || sending.value) {
          return;
      }

      const text = messageText.value.trim();

      if (text === '') {
          return;
      }

      const token = session.value.token;
      const recipient = selectedRecipient.value;

      const message = {
          recipient: recipient,
          type: 'text',
          content: text
      };

      sending.value = true;
      sendError.value = '';

      try {
          await sendMessage(token, message);

          if (isCurrentSession(token)) {
              messageText.value = '';
          }
      } catch (exception) {
          if (!isCurrentSession(token)) {
              return;
          }

          if (exception.status === 401) {
              clearSession();
              error.value = exception.message;
          } else {
              sendError.value = exception.message;
          }
      } finally {
          if (isCurrentSession(token)) {
              sending.value = false;
          }
      }
}

/**
 * Подготавливает и отправляет файл на сервер.
 */
async function handleSendFile(file) {
  if (session.value === null || sending.value) {
    return;
  }

  const token = session.value.token;
  const recipient = selectedRecipient.value;

  sending.value = true;
  sendError.value = '';

  try {
    const message = await createFileMessage(
      file, recipient
    );

    if (!isCurrentSession(token)) {
      return;
    }

    await sendMessage(token, message);

  } catch (exception) {
    if (!isCurrentSession(token)) {
      return;
    }

    if (exception.status === 401) {
      clearSession();
      error.value = exception.message;
    } else {
      sendError.value = exception.message;
    }
  } finally {
    if (isCurrentSession(token)) {
      sending.value = false;
    }
  }
}

/**
   * Очищает данные текущей сессии.
   */
function clearSession() {
      clearTimeout(usersTimer);
      clearTimeout(messagesTimer);

      usersTimer = null;
      messagesTimer = null;

      session.value = null;
      users.value = [];
      messages.value = [];

      selectedRecipient.value = '*';
      messageText.value = '';

      sendError.value = '';
      usersError.value = '';
      messagesError.value = '';

      lastMessageId = 0;
      sending.value = false;
}

/**
   * Отключает пользователя от сервера.
   */
async function handleLogout() {
      if (session.value === null) {
          return;
      }

      const token = session.value.token;

      busy.value = true;
      error.value = '';

      clearSession();

      try {
          await logout(token);
      } catch (exception) {
          error.value = exception.message;
      } finally {
          busy.value = false;
      }
}

onBeforeUnmount(clearSession);
</script>

<template>
  <main class="app-shell">

    <LoginForm v-if="session === null"
               :error="error"
               :busy="busy"
               @login="handleLogin" />

    <div v-else class="chat-layout">

      <header class="chat-header">
        <h2>KoolChat</h2>

        <div class="session-info">
          <span>{{ session.username }}</span>

          <button class="logout-button"
                  @click="handleLogout">
            Выйти
          </button>
        </div>
      </header>

      <div class="chat-body">

        <UserList :users="users"
                  :username="session.username"
                  :selectedRecipient="selectedRecipient"
                  @select="selectRecipient" />

        <section class="chat-area">

          <h2 v-if="selectedRecipient === '*'">
            Общий чат
          </h2>

          <h2 v-else>
            {{ selectedRecipient }}
          </h2>

          <ChatWindow :messages="visibleMessages"
                      :username="session.username" />

          <p v-if="usersError" class="error-message">
            {{ usersError }}
          </p>

          <p v-if="messagesError" class="error-message">
            {{ messagesError }}
          </p>

          <p v-if="sendError" class="error-message">
            {{ sendError }}
          </p>

          <MessageInput v-model="messageText"
                        :busy="sending"
                        @send="handleSendMessage"
                        @send-file="handleSendFile" />
        </section>

      </div>

    </div>

  </main>
</template>
