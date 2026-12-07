using Bunit;
using BudoShurenWebsite.Components.Shared.Texte;
using BudoShurenWebsite.Global;

namespace BudoShurenWebsite.Tests.Komponenten;

[Trait("Category", "Komponente")]
public class KanjiSenkrechtTests : BunitContext
{
    [Fact]
    public void Schreibt_jedes_Zeichen_in_eine_eigene_Zeile()
    {
        var komponente = Render<KanjiSenkrecht>(p => p.Add(x => x.Text, Kanji.Iaido));

        komponente.MarkupMatches("居<br />合<br />道");
    }
}
