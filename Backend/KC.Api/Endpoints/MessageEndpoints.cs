using KC.Api.Models;
using KC.Api.Services;

namespace KC.Api.Endpoints
{
    /// <summary>
    /// Обрабатывает HTTP-запросы для работы с сообщениями.
    /// </summary>
    public static class MessageEndpoints
    {
        /// <summary>
        /// Регистрирует маршруты отправки и получения сообщений.
        /// </summary>
        public static void MapEndpoints(WebApplication app)
        {
            app.MapPost("/api/messages", SendMessage);
            app.MapGet("/api/messages", GetMessages);
        }

        /// <summary>
        /// Обрабатывает запрос на отправку сообщения.
        /// </summary>
        private static IResult SendMessage(
            HttpRequest request,
            SendMessageRequest messageRequest,
            ChatService service)
        {
            Guid token;

            if (!ApiHelpers.TryGetToken(request, out token))
            {
                return ApiHelpers.Error(401, "INVALID_SESSION",
                    "Некорректный токен сессии.");
            }

            IResult? validationError =
                MessageValidator.Validate(messageRequest);

            if (validationError != null)
            {
                return validationError;
            }

            string errorCode;

            Message? message = service.SendMessage(
                token, messageRequest, out errorCode);

            if (message == null)
            {
                if (errorCode == "INVALID_SESSION")
                {
                    return ApiHelpers.Error(401, errorCode,
                        "Сессия не найдена или завершена.");
                }

                if (errorCode == "USER_NOT_FOUND")
                {
                    return ApiHelpers.Error(404, errorCode,
                        "Получатель не найден.");
                }

                return ApiHelpers.Error(400, errorCode,
                    "Не удалось отправить сообщение.");
            }

            return Results.Json(message, statusCode: 201);
        }

        /// <summary>
        /// Возвращает новые сообщения пользователя.
        /// </summary>
        private static IResult GetMessages(
            HttpRequest request,
            ChatService service,
            long? afterId)
        {
            Guid token;

            if (!ApiHelpers.TryGetToken(request, out token))
            {
                return ApiHelpers.Error(401, "INVALID_SESSION",
                    "Некорректный токен сессии.");
            }

            long cursor = afterId ?? 0;

            if (cursor < 0)
            {
                return ApiHelpers.Error(400, "INVALID_REQUEST",
                    "Некорректный идентификатор сообщения.");
            }

            Message[]? messages = service.GetMessages(token, cursor);

            if (messages == null)
            {
                return ApiHelpers.Error(401, "INVALID_SESSION",
                    "Сессия не найдена или завершена.");
            }

            return Results.Ok(messages);
        }
    }
}