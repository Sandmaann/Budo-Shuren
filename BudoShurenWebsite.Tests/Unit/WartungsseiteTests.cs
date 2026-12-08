using System.Text.RegularExpressions;
using BudoShurenWebsite.Global;
using BudoShurenWebsite.Middleware;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using NSubstitute;

namespace BudoShurenWebsite.Tests.Unit;

[Trait("Category", "Unit")]
public class WartungsseiteTests : IDisposable
{
    // Die Datei kommt über den Projektverweis in die Testausgabe, genauso wie beim Publish ins Paket
    private static readonly string Quelle = Path.Combine(AppContext.BaseDirectory, MaintenanceMiddleware.Wartungsseite);

    private readonly string _ordner = Directory.CreateTempSubdirectory("wartung").FullName;

    public void Dispose() => Directory.Delete(_ordner, recursive: true);

    [Fact]
    public void Seite_laedt_nichts_von_der_eigenen_Website_nach()
    {
        // Während des Deploys läuft die App nicht: nur data:-URIs. Auch nichts von fremden Servern (Google Fonts),
        // die Schriften sind eingebettet (SchriftenLaden.ps1)
        var html = File.ReadAllText(Quelle);
        var verweise = Regex.Matches(html, """(?:src|href)="([^"]*)"\s*""").Select(m => m.Groups[1].Value);

        verweise.Where(v => v.Length > 0 && !v.StartsWith("data:")).ShouldBeEmpty();
        html.ShouldNotContain("url(http");
        html.ShouldContain("font-family: 'Yuji Syuku'");
        html.ShouldContain("""<meta charset="utf-8">""");
    }

    [Fact]
    public void Seite_zeigt_den_Dojo_Namen_wie_im_Footer()
    {
        File.ReadAllText(Quelle).ShouldContain(Kanji.Dojo);
    }

    [Fact]
    public async Task Im_Wartungsmodus_kommt_die_Seite_mit_503()
    {
        File.Copy(Quelle, Path.Combine(_ordner, MaintenanceMiddleware.Wartungsseite));
        File.WriteAllText(Path.Combine(_ordner, "maintenance.flag"), "");

        var (status, inhalt, weiter) = await AufrufenAsync();

        status.ShouldBe(503);
        inhalt.ShouldContain(Kanji.Dojo);
        weiter.ShouldBeFalse();
    }

    [Fact]
    public async Task Ohne_Datei_kommt_die_Ersatzseite()
    {
        File.WriteAllText(Path.Combine(_ordner, "maintenance.flag"), "");

        var (status, inhalt, _) = await AufrufenAsync();

        status.ShouldBe(503);
        inhalt.ShouldContain("Wir sind gleich wieder da");
    }

    [Fact]
    public async Task Ohne_Flag_laeuft_die_Anfrage_weiter()
    {
        var (_, _, weiter) = await AufrufenAsync();

        weiter.ShouldBeTrue();
    }

    private async Task<(int Status, string Inhalt, bool Weiter)> AufrufenAsync()
    {
        var umgebung = Substitute.For<IWebHostEnvironment>();
        umgebung.ContentRootPath.Returns(_ordner);
        var weiter = false;
        var middleware = new MaintenanceMiddleware(_ => { weiter = true; return Task.CompletedTask; }, umgebung);
        var kontext = new DefaultHttpContext();
        kontext.Response.Body = new MemoryStream();

        await middleware.InvokeAsync(kontext);

        kontext.Response.Body.Position = 0;
        return (kontext.Response.StatusCode, await new StreamReader(kontext.Response.Body).ReadToEndAsync(TestContext.Current.CancellationToken), weiter);
    }
}
