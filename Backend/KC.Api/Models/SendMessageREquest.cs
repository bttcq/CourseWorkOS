namespace KC.Api.Models
{
    /// <summary>
    /// Содержит данные запроса на отправку сообщения.
    /// </summary>
    public sealed class SendMessageRequest
    {
        public string? Recipient { get; set; }

        public string? Type { get; set; }

        public string? Content { get; set; }

        public string? FileName { get; set; }

        public string? MimeType { get; set; }
    }
}