using KC.Api.Models;
using KC.Api.Services;

namespace KC.Api.Endpoints
{
    /// <summary>
    /// Обрабатывает HTTP-запросы для работы с пользователями.
    /// </summary>
    public static class UserEndpoints
    {
        /// <summary>
        /// Регистрирует маршруты пользовательских запросов.
        /// </summary>
        public static void MapEndpoints(WebApplication app)
        {
            app.MapPost("/api/users", Login);
            app.MapGet("/api/users", GetUsers);
            app.MapDelete("/api/users/me", Logout);
        }

        /// <summary>
        /// Обрабатывает запрос на подключение пользователя.
        /// </summary>
        private static IResult Login(LoginRequest request, ChatService service)
        {
            string? username = request.Username?.Trim();

            if (!IsValidUsername(username))
            {
                return ApiHelpers.Error(400, "INVALID_REQUEST",
                    "Некорректное имя пользователя.");
            }

            (Guid Token, long LastMessageId)? session =
                service.Login(username!);

            if (session == null)
            {
                return ApiHelpers.Error(409, "USERNAME_TAKEN",
                    "Имя пользователя уже занято.");
            }

            return Results.Json(new
            {
                username = username,
                token = session.Value.Token,
                lastMessageId = session.Value.LastMessageId
            }, statusCode: 201);
        }

        /// <summary>
        /// Обрабатывает запрос на получение списка пользователей.
        /// </summary>
        private static IResult GetUsers(
            HttpRequest request, ChatService service)
        {
            Guid token;

            if (!ApiHelpers.TryGetToken(request, out token))
            {
                return ApiHelpers.Error(401, "INVALID_SESSION",
                    "Некорректный токен сессии.");
            }

            string[]? users = service.GetUsers(token);

            if (users == null)
            {
                return ApiHelpers.Error(401, "INVALID_SESSION",
                    "Сессия не найдена или завершена.");
            }

            return Results.Ok(users);
        }

        /// <summary>
        /// Обрабатывает запрос на отключение пользователя.
        /// </summary>
        private static IResult Logout(
            HttpRequest request, ChatService service)
        {
            Guid token;

            if (!ApiHelpers.TryGetToken(request, out token))
            {
                return ApiHelpers.Error(401, "INVALID_SESSION",
                    "Некорректный токен сессии.");
            }

            bool success = service.Logout(token);

            if (!success)
            {
                return ApiHelpers.Error(401, "INVALID_SESSION",
                    "Сессия не найдена или завершена.");
            }

            return Results.NoContent();
        }

        /// <summary>
        /// Проверяет корректность имени пользователя.
        /// </summary>
        private static bool IsValidUsername(string? username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return false;
            }

            if (username.Length > 32 || username == "*")
            {
                return false;
            }

            foreach (char symbol in username)
            {
                if (char.IsControl(symbol))
                {
                    return false;
                }
            }

            return true;
        }
    }
}