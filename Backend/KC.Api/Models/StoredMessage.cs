namespace KC.Api.Models
{
    /// <summary>
    /// Хранит сообщение и токены сессий его получателей.
    /// </summary>
    internal sealed class StoredMessage
    {
        public required Message Message { get; init; }

        public required Guid[] RecipientTokens { get; init; }
    }
}