using KC.Api.Models;

namespace KC.Api.Endpoints
{
    /// <summary>
    /// Проверяет корректность текста и вложений.
    /// </summary>
    internal static class MessageValidator
    {
        private const int MaxFileSize = 5 * 1024 * 1024;

        private const int MaxBase64Length =
            ((MaxFileSize + 2) / 3) * 4;

        /// <summary>
        /// Проверяет сообщение в зависимости от его типа.
        /// </summary>
        public static IResult? Validate(SendMessageRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Recipient) ||
                string.IsNullOrWhiteSpace(request.Content))
            {
                return Invalid("Отсутствуют обязательные данные.");
            }

            if (request.Type == "text")
            {
                return ValidateText(request);
            }

            if (request.Type == "file" || request.Type == "image")
            {
                return ValidateAttachment(request);
            }

            return Invalid("Неизвестный тип сообщения.");
        }

        /// <summary>
        /// Проверяет текстовое сообщение.
        /// </summary>
        private static IResult? ValidateText(SendMessageRequest request)
        {
            if (request.Content!.Length > 4000)
            {
                return Invalid("Текст сообщения слишком длинный.");
            }

            if (request.FileName != null || request.MimeType != null)
            {
                return Invalid("Текст не должен содержать вложение.");
            }

            return null;
        }

        /// <summary>
        /// Проверяет имя, размер и содержимое вложения.
        /// </summary>
        private static IResult? ValidateAttachment(
            SendMessageRequest request)
        {
            if (!IsValidFileName(request.FileName))
            {
                return Invalid("Некорректное имя файла.");
            }

            string content = request.Content!;

            if (content.Length > MaxBase64Length)
            {
                return FileTooLarge();
            }

            byte[] data;

            try
            {
                data = Convert.FromBase64String(content);
            }
            catch (FormatException)
            {
                return Invalid("Некорректный формат Base64.");
            }

            if (data.Length > MaxFileSize)
            {
                return FileTooLarge();
            }

            if (data.Length == 0)
            {
                return Invalid("Файл пуст.");
            }

            if (Convert.ToBase64String(data) != content)
            {
                return Invalid("Некорректный формат Base64.");
            }

            if (request.Type == "image")
            {
                if (!IsValidImage(data, request.MimeType))
                {
                    return Invalid("Некорректный формат изображения.");
                }
            }

            return null;
        }

        /// <summary>
        /// Проверяет корректность имени файла.
        /// </summary>
        private static bool IsValidFileName(string? fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                return false;
            }

            if (fileName.Length > 255 ||
                fileName.EndsWith(".") ||
                fileName.EndsWith(" "))
            {
                return false;
            }

            foreach (char symbol in fileName)
            {
                if (char.IsControl(symbol) ||
                    "<>:\"/\\|?*".Contains(symbol))
                {
                    return false;
                }
            }

            string baseName =
                fileName.Split('.')[0].TrimEnd().ToUpperInvariant();

            if (baseName == "CON" || baseName == "PRN" ||
                baseName == "AUX" || baseName == "NUL" ||
                baseName == "CONIN$" || baseName == "CONOUT$")
            {
                return false;
            }

            if (baseName.Length == 4 &&
                (baseName.StartsWith("COM") ||
                 baseName.StartsWith("LPT")) &&
                "123456789¹²³".Contains(baseName[3]))
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Проверяет сигнатуру изображения PNG или JPEG.
        /// </summary>
        private static bool IsValidImage(byte[] data, string? mimeType)
        {
            if (mimeType == "image/png")
            {
                byte[] signature =
                {
                    137, 80, 78, 71, 13, 10, 26, 10
                };

                return HasSignature(data, signature);
            }

            if (mimeType == "image/jpeg")
            {
                byte[] signature = { 255, 216, 255 };

                return HasSignature(data, signature);
            }

            return false;
        }

        /// <summary>
        /// Проверяет начальные байты файла.
        /// </summary>
        private static bool HasSignature(
            byte[] data, byte[] signature)
        {
            if (data.Length < signature.Length)
            {
                return false;
            }

            for (int i = 0; i < signature.Length; i++)
            {
                if (data[i] != signature[i])
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Формирует ответ о некорректных данных.
        /// </summary>
        private static IResult Invalid(string message)
        {
            return ApiHelpers.Error(400, "INVALID_REQUEST", message);
        }

        /// <summary>
        /// Формирует ответ о превышении размера файла.
        /// </summary>
        private static IResult FileTooLarge()
        {
            return ApiHelpers.Error(413, "PAYLOAD_TOO_LARGE",
                "Размер файла превышает 5 МиБ.");
        }
    }
}