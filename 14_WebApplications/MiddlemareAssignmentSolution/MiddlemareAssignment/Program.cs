namespace MiddlemareAssignment
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var app = builder.Build();

            app.UseHttpsRedirection();

            // ✅ Middleware 1: terminate when URL = /end
            app.Use(async (context, next) =>
            {
                if (context.Request.Path == "/end")
                {
                    await context.Response.WriteAsync("Request terminated at /end");
                    return; // stop pipeline
                }

                await next();
            });

            // ✅ Middleware 2: Hello1
            app.Use(async (context, next) =>
            {
                await context.Response.WriteAsync("Hello1 -> ");
                await next();
            });

            // ✅ Middleware 3: when URL contains "hello"
            app.Use(async (context, next) =>
            {
                if (context.Request.Path.ToString().Contains("hello"))
                {
                    await context.Response.WriteAsync("Hello Middleware Hit -> ");
                }

                await next();
            });

            // ✅ Final middleware (ends pipeline)
            app.Run(async context =>
            {
                await context.Response.WriteAsync("Final Response");
            });

            app.Run();
        }
    }
}