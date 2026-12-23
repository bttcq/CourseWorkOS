namespace KC.Api.Models
{
    /// <summary>
    /// Представляет активную сессию пользователя.
    /// </summary>
    public sealed class User
    {
        public Guid Token { get; init; }

        public string Username { get; init; } = "";

        public DateTimeOffset LastActivity { get; set; }
    }
}