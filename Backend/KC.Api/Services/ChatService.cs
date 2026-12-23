using KC.Api.Models;

namespace KC.Api.Services
{
    /// <summary>
    /// Управляет пользовательскими сессиями и состоянием чата.
    /// </summary>
    public sealed class ChatService
    {
        private readonly Dictionary<Guid, User> _users =
            new Dictionary<Guid, User>();

        private readonly List<StoredMessage> _messages =
    new List<StoredMessage>();

        private readonly object _locker = new object();
        private readonly ILogger<ChatService> _logger;

        private long _lastMessageId = 0;

        /// <summary>
        /// Создаёт сервис чата.
        /// </summary>
        public ChatService(ILogger<ChatService> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Создаёт сессию пользователя, если его имя свободно.
        /// </summary>
        public (Guid Token, long LastMessageId)? Login(string username)
        {
            lock (_locker)
            {
                DateTimeOffset now = DateTimeOffset.UtcNow;

                RemoveExpiredUsers(now);

                foreach (User existingUser in _users.Values)
                {
                    if (string.Equals(existingUser.Username, username,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        return null;
                    }
                }

                User user = new User
                {
                    Token = Guid.NewGuid(),
                    Username = username,
                    LastActivity = now
                };

                _users.Add(user.Token, user);

                _logger.LogInformation(
                    "Пользователь {Username} подключился", username);

                return (user.Token, _lastMessageId);
            }
        }

        /// <summary>
        /// Возвращает список активных пользователей.
        /// </summary>
        public string[]? GetUsers(Guid token)
        {
            lock (_locker)
            {
                User? user = FindSession(token);

                if (user == null)
                {
                    return null;
                }

                List<string> usernames = new List<string>();

                foreach (User existingUser in _users.Values)
                {
                    usernames.Add(existingUser.Username);
                }

                return usernames.ToArray();
            }
        }

        /// <summary>
        /// Завершает текущую пользовательскую сессию.
        /// </summary>
        public bool Logout(Guid token)
        {
            lock (_locker)
            {
                User? user = FindSession(token);

                if (user == null)
                {
                    return false;
                }

                _users.Remove(token);

                _logger.LogInformation(
                    "Пользователь {Username} отключился",
                    user.Username);

                return true;
            }
        }

        /// <summary>
        /// Проверяет сессию и обновляет время её активности.
        /// </summary>
        private User? FindSession(Guid token)
        {
            DateTimeOffset now = DateTimeOffset.UtcNow;

            RemoveExpiredUsers(now);

            if (!_users.TryGetValue(token, out User? user))
            {
                return null;
            }

            user.LastActivity = now;

            return user;
        }

        /// <summary>
        /// Удаляет сессии, неактивные в течение 60 секунд.
        /// </summary>
        private void RemoveExpiredUsers(DateTimeOffset now)
        {
            List<Guid> expiredTokens = new List<Guid>();

            foreach (User user in _users.Values)
            {
                TimeSpan inactivity = now - user.LastActivity;

                if (inactivity.TotalSeconds >= 60)
                {
                    expiredTokens.Add(user.Token);
                }
            }

            foreach (Guid token in expiredTokens)
            {
                _logger.LogInformation(
                    "Сессия пользователя {Username} завершена",
                    _users[token].Username);

                _users.Remove(token);
            }
        }

        /// <summary>
        /// Находит активного пользователя по его имени.
        /// </summary>
        private User? FindUserByName(string username)
        {
            foreach (User user in _users.Values)
            {
                if (string.Equals(user.Username, username,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return user;
                }
            }

            return null;
        }

        /// <summary>
        /// Определяет получателей и сохраняет сообщение.
        /// </summary>
        public Message? SendMessage(Guid token,
            SendMessageRequest request, out string errorCode)
        {
            errorCode = "";

            lock (_locker)
            {
                User? sender = FindSession(token);

                if (sender == null)
                {
                    errorCode = "INVALID_SESSION";
                    return null;
                }

                string? recipient = request.Recipient?.Trim();
                string? type = request.Type;
                string? content = request.Content;

                if (string.IsNullOrWhiteSpace(recipient) ||
                    string.IsNullOrWhiteSpace(type) ||
                    string.IsNullOrWhiteSpace(content))
                {
                    errorCode = "INVALID_REQUEST";
                    return null;
                }

                List<Guid> recipientTokens = new List<Guid>();

                if (recipient == "*")
                {
                    foreach (User user in _users.Values)
                    {
                        recipientTokens.Add(user.Token);
                    }
                }
                else
                {
                    User? receiver = FindUserByName(recipient);

                    if (receiver == null)
                    {
                        errorCode = "USER_NOT_FOUND";
                        return null;
                    }

                    if (sender.Token == receiver.Token)
                    {
                        errorCode = "INVALID_REQUEST";
                        return null;
                    }

                    recipient = receiver.Username;
                    recipientTokens.Add(sender.Token);
                    recipientTokens.Add(receiver.Token);
                }

                return SaveMessage(sender, recipient, request,
                    recipientTokens.ToArray());
            }
        }

        /// <summary>
        /// Создаёт сообщение и сохраняет его в списке.
        /// </summary>
        private Message SaveMessage(User sender, string recipient,
            SendMessageRequest request, Guid[] recipientTokens)
        {
            _lastMessageId++;

            Message message = new Message
            {
                Id = _lastMessageId,
                Sender = sender.Username,
                Recipient = recipient,
                Type = request.Type!,
                Content = request.Content!,
                FileName = request.FileName,
                MimeType = request.MimeType,
                Timestamp = DateTimeOffset.UtcNow
            };

            StoredMessage storedMessage = new StoredMessage
            {
                Message = message,
                RecipientTokens = recipientTokens
            };

            _messages.Add(storedMessage);

            _logger.LogInformation(
                "Сообщение {Id}: {Sender} -> {Recipient}, тип {Type}",
                message.Id, message.Sender,
                message.Recipient, message.Type);

            return message;
        }

        /// <summary>
        /// Возвращает новые сообщения, доступные пользователю.
        /// </summary>
        public Message[]? GetMessages(Guid token, long afterId)
        {
            lock (_locker)
            {
                User? user = FindSession(token);

                if (user == null)
                {
                    return null;
                }

                List<Message> messages = new List<Message>();

                foreach (StoredMessage storedMessage in _messages)
                {
                    if (storedMessage.Message.Id <= afterId)
                    {
                        continue;
                    }

                    foreach (Guid recipientToken in storedMessage.RecipientTokens)
                    {
                        if (recipientToken == token)
                        {
                            messages.Add(storedMessage.Message);
                            break;
                        }
                    }
                }

                return messages.ToArray();
            }
        }
    }
}