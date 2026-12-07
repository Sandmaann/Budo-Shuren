using System.Reflection;
using System.Text.RegularExpressions;
using BudoShurenWebsite.Global;

namespace BudoShurenWebsite.Tests.Unit.Global;

/// <summary>
/// Japanische Zeichen gibt es nur in <see cref="Kanji"/>. Ob ein Eintrag dort stimmt, kann kein Test sagen; die Tests
/// fangen aber den häufigsten Fehler ab: eine kopierte Seite, die noch die Überschrift der Vorlage trägt.
/// </summary>
[Trait("Category", "Unit")]
public partial class KanjiTests
{
    // Kana, CJK-Satzzeichen, Kanji (inkl. Erweiterung A und Kompatibilitätszeichen), Vollbreiten-Formen
    [GeneratedRegex(@"[　-ヿ㐀-䶿一-鿿豈-﫿＀-￯]")]
    private static partial Regex JapanischesZeichen();

    [GeneratedRegex("""<Headline\s+Titel="@Kanji\.(\w+)"[^>]*>""")]
    private static partial Regex HeadlineMitKanji();

    private static Dictionary<string, string> Konstanten() =>
        typeof(Kanji).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.IsLiteral && f.FieldType == typeof(string))
            .ToDictionary(f => f.Name, f => (string)f.GetRawConstantValue()!);

    [Fact]
    public void Jede_Konstante_hat_einen_eigenen_Wert()
    {
        var doppelte = Konstanten()
            .GroupBy(k => k.Value)
            .Where(g => g.Count() > 1)
            .Select(g => $"{g.Key}: {string.Join(", ", g.Select(k => k.Key))}");

        doppelte.ShouldBeEmpty("zwei Einträge mit denselben Zeichen sind fast immer ein Kopierfehler");
    }

    [Fact]
    public void Jede_Konstante_besteht_nur_aus_japanischen_Zeichen()
    {
        foreach (var (name, wert) in Konstanten())
        {
            wert.ShouldNotBeNullOrWhiteSpace(name);
            wert.All(z => JapanischesZeichen().IsMatch(z.ToString())).ShouldBeTrue($"{name} = \"{wert}\"");
        }
    }

    [Fact]
    public void Japanische_Zeichen_stehen_nur_in_Kanji_cs()
    {
        var kanjiDatei = Path.Combine(Projektordner(), "Global", "Kanji.cs");
        var funde = Quelldateien()
            .Where(datei => !string.Equals(datei, kanjiDatei, StringComparison.OrdinalIgnoreCase))
            .SelectMany(datei => File.ReadLines(datei)
                .Select((zeile, i) => (zeile, nummer: i + 1))
                .Where(z => JapanischesZeichen().IsMatch(z.zeile))
                .Select(z => $"{Path.GetRelativePath(Projektordner(), datei)}:{z.nummer}: {z.zeile.Trim()}"))
            .ToList();

        funde.ShouldBeEmpty("japanische Zeichen gehören als Konstante mit Lesung nach Global/Kanji.cs");
    }

    [Theory]
    [InlineData("Components/Pages/Aikido.razor", nameof(Kanji.Aikido))]
    [InlineData("Components/Pages/Iaido.razor", nameof(Kanji.Iaido))]
    [InlineData("Components/Pages/Jodo.razor", nameof(Kanji.Jodo))]
    [InlineData("Components/Pages/Bujinkan.razor", nameof(Kanji.Bujinkan))]
    [InlineData("Components/Pages/Genbukan.razor", nameof(Kanji.Genbukan))]
    [InlineData("Components/Pages/Home/Home.razor", nameof(Kanji.Dojo))]
    [InlineData("Components/Pages/Kontakt.razor", nameof(Kanji.Kontakt))]
    [InlineData("Components/Pages/Impressum.razor", nameof(Kanji.Impressum))]
    [InlineData("Components/Pages/Verein.razor", nameof(Kanji.Verein))]
    [InlineData("Components/Pages/WieFangeIchAn.razor", nameof(Kanji.Budoka))]
    [InlineData("Components/Pages/Themen/ThemenUebersicht.razor", nameof(Kanji.Wissen))]
    public void Seite_zeigt_ihre_eigene_Ueberschrift(string seite, string erwartet)
    {
        var inhalt = File.ReadAllText(Path.Combine(Projektordner(), seite));

        HeadlineMitKanji().Matches(inhalt).Select(m => m.Groups[1].Value).ShouldBe([erwartet]);
    }

    private static IEnumerable<string> Quelldateien() =>
        Directory.EnumerateFiles(Projektordner(), "*.*", SearchOption.AllDirectories)
            .Where(d => d.EndsWith(".cs", StringComparison.OrdinalIgnoreCase) || d.EndsWith(".razor", StringComparison.OrdinalIgnoreCase))
            .Where(d => !Path.GetRelativePath(Projektordner(), d).Split(Path.DirectorySeparatorChar)
                .Any(teil => teil is "bin" or "obj"));

    /// <summary>Ordner des Website-Projekts, gefunden über die Solution oberhalb des Testausgabeordners.</summary>
    private static string Projektordner()
    {
        var ordner = new DirectoryInfo(AppContext.BaseDirectory);
        while (ordner is not null && !File.Exists(Path.Combine(ordner.FullName, "BudoShuren.sln")))
            ordner = ordner.Parent;

        ordner.ShouldNotBeNull("BudoShuren.sln nicht gefunden");
        return Path.Combine(ordner.FullName, "BudoShurenWebsite");
    }
}
