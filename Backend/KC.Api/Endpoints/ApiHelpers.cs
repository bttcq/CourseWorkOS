namespace KC.Api.Endpoints
{
    /// <summary>
    /// Содержит вспомогательные методы обработки HTTP-запросов.
    /// </summary>
    internal static class ApiHelpers
    {
        /// <summary>
        /// Извлекает токен пользователя из заголовка Authorization.
        /// </summary>
        public static bool TryGetToken(HttpRequest request, out Guid token)
        {
            token = Guid.Empty;

            string authorization = request.Headers.Authorization.ToString();
            string prefix = "Bearer ";

            if (!authorization.StartsWith(prefix,
                StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            string tokenString = authorization.Substring(prefix.Length).Trim();

            return Guid.TryParseExact(tokenString, "D", out token);
        }

        /// <summary>
        /// Формирует JSON-ответ с информацией об ошибке.
        /// </summary>
        public static IResult Error(int statusCode, string code, string message)
        {
            return Results.Json(new
            {
                code,
                message
            }, statusCode: statusCode);
        }
    }
}