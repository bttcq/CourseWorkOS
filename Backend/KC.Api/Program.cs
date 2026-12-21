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
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddOpenApi();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.MapGet("/api/health", GetHealth);

            app.Run();
        }

        /// <summary>
        /// Возвращает текущее состояние сервера.
        /// </summary>
        private static IResult GetHealth()
        {
            return Results.Ok(new { status = "online" });
        }
    }
}