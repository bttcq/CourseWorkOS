using KC.Api.Services;
using KC.Api.Endpoints;
using Microsoft.AspNetCore.Server.Kestrel.Core;

namespace KC.Api
{
    /// <summary>
    /// Точка входа серверной части KoolChat.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Настраивает и запускает веб-сервер.
        /// </summary>
        public static void Main(string[] args)
        {
            WebApplicationBuilder builder =
                WebApplication.CreateBuilder(args);

            builder.WebHost.ConfigureKestrel(ConfigureServer);

            builder.Services.AddOpenApi();
            builder.Services.AddSingleton<ChatService>();

            WebApplication app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.MapGet("/api/health", GetHealth);

            UserEndpoints.MapEndpoints(app);
            MessageEndpoints.MapEndpoints(app);

            app.Run();
        }

        /// <summary>
        /// Возвращает текущее состояние сервера.
        /// </summary>
        private static IResult GetHealth()
        {
            return Results.Ok(new { status = "online" });
        }

        /// <summary>
        /// Ограничивает максимальный размер HTTP-запроса.
        /// </summary>
        private static void ConfigureServer(KestrelServerOptions options)
        {
            options.Limits.MaxRequestBodySize = 8 * 1024 * 1024;
        }
    }
}