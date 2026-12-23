namespace KC.Api.Models
{
    /// <summary>
    /// Представляет сообщение мессенджера.
    /// </summary>
    public sealed class Message
    {
        public long Id { get; init; }

        public string Sender { get; init; } = "";

        public string Recipient { get; init; } = "";

        public string Type { get; init; } = "";

        public string Content { get; init; } = "";

        public string? FileName { get; init; }

        public string? MimeType { get; init; }

        public DateTimeOffset Timestamp { get; init; }
    }
}