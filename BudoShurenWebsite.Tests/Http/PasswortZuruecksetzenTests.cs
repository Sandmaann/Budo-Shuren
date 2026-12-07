using System.Net;
using System.Text;
using BudoShurenWebsite.Data;
using BudoShurenWebsite.Tests.Infrastruktur;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.WebUtilities;

namespace BudoShurenWebsite.Tests.Http;

/// <summary>
/// "Passwort vergessen": der Link aus der Mail führt auf Account/ResetPassword?code=…, dort wird das neue Passwort
/// gesetzt. Lange war das kaputt, weil ein vergessenes <c>return;</c> den Code nie ins Formular übernommen hat.
/// </summary>
[Trait("Category", "Integration")]
public class PasswortZuruecksetzenTests(SqlServerFixture datenbank) : DatenbankTest(datenbank)
{
    private const string Seite = "/Account/ResetPassword";
    private const string Email = "mitglied@example.org";
    private const string NeuesPasswort = "Neues-Passwort-1";

    private CancellationToken Abbruch => TestContext.Current.CancellationToken;

    private static HttpClient OhneWeiterleitung(TestWebAppFactory app) =>
        app.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

    /// <summary>Legt einen Benutzer an und gibt den Link-Code zurück, so wie ForgotPassword ihn in die Mail schreibt.</summary>
    private static async Task<string> CodeFuerNeuenBenutzerAsync(TestWebAppFactory app)
    {
        using var scope = app.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = new ApplicationUser { UserName = Email, Email = Email, EmailConfirmed = true, Vorname = "Mitglied", Verified = true };
        (await userManager.CreateAsync(user, "Altes-Passwort-1")).Succeeded.ShouldBeTrue();

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        return WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
    }

    private static async Task<bool> PasswortGiltAsync(TestWebAppFactory app, string passwort)
    {
        using var scope = app.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await userManager.FindByEmailAsync(Email);
        return await userManager.CheckPasswordAsync(user!, passwort);
    }

    [DatenbankFact]
    public async Task Mit_dem_Link_aus_der_Mail_laesst_sich_ein_neues_Passwort_setzen()
    {
        await using var app = new TestWebAppFactory(Datenbank.Verbindung);
        var code = await CodeFuerNeuenBenutzerAsync(app);
        using var client = OhneWeiterleitung(app);
        var adresse = $"{Seite}?code={code}";

        var seite = await client.GetStringAsync(adresse, Abbruch);
        var felder = HtmlFormular.VersteckteFelder(seite, "reset-password");
        felder["Input.Code"].ShouldNotBeNullOrEmpty("der Code aus dem Link muss im Formular stehen");
        felder["Input.Email"] = Email;
        felder["Input.Password"] = NeuesPasswort;
        felder["Input.ConfirmPassword"] = NeuesPasswort;

        var antwort = await client.PostAsync(adresse, new FormUrlEncodedContent(felder), Abbruch);

        antwort.StatusCode.ShouldBe(HttpStatusCode.Redirect, await antwort.Content.ReadAsStringAsync(Abbruch));
        antwort.Headers.Location!.ToString().ShouldContain("Account/ResetPasswordConfirmation");
        (await PasswortGiltAsync(app, NeuesPasswort)).ShouldBeTrue();
    }

    [DatenbankFact]
    public async Task Ohne_Code_geht_es_zur_Seite_Link_ungueltig() =>
        await GehtZuLinkUngueltigAsync(Seite);

    [DatenbankFact]
    public async Task Mit_beschaedigtem_Code_geht_es_zur_Seite_Link_ungueltig() =>
        await GehtZuLinkUngueltigAsync($"{Seite}?code=%25%25kaputt%25%25");

    private async Task GehtZuLinkUngueltigAsync(string adresse)
    {
        await using var app = new TestWebAppFactory(Datenbank.Verbindung);
        using var client = OhneWeiterleitung(app);

        var antwort = await client.GetAsync(adresse, Abbruch);

        antwort.StatusCode.ShouldBe(HttpStatusCode.Redirect, await antwort.Content.ReadAsStringAsync(Abbruch));
        antwort.Headers.Location!.ToString().ShouldContain("Account/InvalidPasswordReset");
    }
}
