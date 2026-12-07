using System.IO;

namespace BudoShurenWebsite.Middleware
{
    public class MaintenanceMiddleware
    {
        /// <summary>Liegt neben der App (ContentRootPath); dieselbe Datei legt DeployScript.ps1 als app_offline.htm ab.</summary>
        public const string Wartungsseite = "Wartungsseite.html";

        /// <summary>Nur falls die Datei fehlt.</summary>
        private const string Ersatzseite = """
            <!DOCTYPE html>
            <html lang="de"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">
            <meta http-equiv="refresh" content="30"><title>Budo Shuren Dojo – gleich wieder da</title></head>
            <body style="font-family:sans-serif;text-align:center;padding:4rem 1rem">
            <h1>Wir sind gleich wieder da</h1>
            <p>Die Website wird gerade aktualisiert. Bitte in ein bis zwei Minuten neu laden.</p>
            </body></html>
            """;

        private readonly RequestDelegate _next;
        private readonly string _flagPath;
        private readonly string _seitePfad;

        public MaintenanceMiddleware(RequestDelegate next, IWebHostEnvironment env)
        {
            _next = next;
            // Muss mit dem Pfad im Deploy-Skript übereinstimmen: $TargetPath\maintenance.flag
            _flagPath = Path.Combine(env.ContentRootPath, "maintenance.flag");
            _seitePfad = Path.Combine(env.ContentRootPath, Wartungsseite);
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (File.Exists(_flagPath))
            {
                context.Response.StatusCode = 503;
                context.Response.Headers["Retry-After"] = "60";
                context.Response.ContentType = "text/html; charset=utf-8";

                // Bei jedem Aufruf gelesen: der Wartungsmodus ist selten, und die Datei kann während des Deploys wechseln
                var html = File.Exists(_seitePfad) ? await File.ReadAllTextAsync(_seitePfad, context.RequestAborted) : Ersatzseite;
                await context.Response.WriteAsync(html, context.RequestAborted);
                return; // WICHTIG: kein Aufruf von _next(), sonst läuft der Request trotzdem weiter
            }

            await _next(context);
        }
    }
}
