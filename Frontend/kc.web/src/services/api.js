/**
 * Представляет ошибку HTTP-запроса.
 */
class ApiError extends Error {
  /**
   * Создает объект ошибки с HTTP-кодом.
   */
  constructor(message, status) {
    super(message);
    this.status = status;
  }
}

/**
 * Отправляет HTTP-запрос и возвращает ответ сервера.
 */
async function request(path, method, token = null, body = null) {
  const headers = new Headers();

  if (token !== null) {
    headers.set('Authorization', 'Bearer ' + token);
  }

  const options = {
    method: method,
    headers: headers,
    cache: 'no-store'
  };

  if (body !== null) {
    headers.set('Content-Type', 'application/json');
    options.body = JSON.stringify(body);
  }

  const response = await fetch('/api' + path, options);

  if (!response.ok) {
    let message = 'Ошибка HTTP: ' + response.status;

    try {
      const error = await response.json();

      if (error.message) {
        message = error.message;
      }
    } catch {
      // Используем стандартное сообщение об ошибке.
    }

    throw new ApiError(message, response.status);
  }

  if (response.status === 204) {
    return null;
  }

  return await response.json();
}

/**
 * Подключает пользователя к серверу.
 */
export function login(username) {
  return request('/users', 'POST', null, {
    username: username
  });
}

/**
 * Получает список активных пользователей.
 */
export function getUsers(token) {
  return request('/users', 'GET', token);
}

/**
 * Завершает текущую пользовательскую сессию.
 */
export function logout(token) {
  return request('/users/me', 'DELETE', token);
}

/**
 * Отправляет сообщение на сервер.
 */
export function sendMessage(token, message) {
  return request('/messages', 'POST', token, message);
}

/**
 * Получает новые сообщения пользователя.
 */
export function getMessages(token, afterId) {
  return request('/messages?afterId=' + afterId,
    'GET', token);
}
