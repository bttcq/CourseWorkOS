const MAX_FILE_SIZE = 5 * 1024 * 1024;

/**
 * Преобразует содержимое файла в строку Base64.
 */
export function fileToBase64(file) {
  return new Promise(function (resolve, reject) {
    const reader = new FileReader();

    reader.onload = function () {
      const result = reader.result;
      const base64 = result.split(',')[1];

      resolve(base64);
    };

    reader.onerror = function () {
      reject(new Error('Не удалось прочитать файл.'));
    };

    reader.readAsDataURL(file);
  });
}

/**
 * Подготавливает сообщение с прикреплённым файлом.
 */
export async function createFileMessage(file, recipient) {
  if (file.size > MAX_FILE_SIZE) {
    throw new Error('Размер файла превышает 5 МиБ.');
  }

  let mimeType = file.type;

  if (mimeType === '') {
    mimeType = 'application/octet-stream';
  }

  let type = 'file';

  if (mimeType === 'image/png' || mimeType === 'image/jpeg') {
    type = 'image';
  }

  const content = await fileToBase64(file);

  return {
    recipient: recipient,
    type: type,
    content: content,
    fileName: file.name,
    mimeType: mimeType
  };
}

/**
 * Преобразует строку Base64 в массив байтов.
 */
export function base64ToBytes(content) {
  const binary = atob(content);
  const bytes = new Uint8Array(binary.length);

  for (let i = 0; i < binary.length; i++) {
    bytes[i] = binary.charCodeAt(i);
  }

  return bytes;
}

/**
 * Формирует адрес для отображения изображения.
 */
export function getImageUrl(message) {
  if (message.mimeType !== 'image/png' &&
    message.mimeType !== 'image/jpeg') {
    return '';
  }

  return 'data:' + message.mimeType +
    ';base64,' + message.content;
}

/**
 * Восстанавливает и скачивает полученный файл.
 */
export function downloadFile(message) {
  const bytes = base64ToBytes(message.content);

  const blob = new Blob([bytes], {
    type: 'application/octet-stream'
  });

  const url = URL.createObjectURL(blob);

  const link = document.createElement('a');

  link.href = url;
  link.download = message.fileName;

  document.body.appendChild(link);
  link.click();
  link.remove();

  setTimeout(function () {
    URL.revokeObjectURL(url);
  }, 1000);
}
