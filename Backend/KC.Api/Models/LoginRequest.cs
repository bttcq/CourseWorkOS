namespace KC.Api.Models
{
    /// <summary>
    /// Содержит данные запроса на подключение пользователя.
    /// </summary>
    public sealed class LoginRequest
    {
        public string? Username { get; set; }
    }
}