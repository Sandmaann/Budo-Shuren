<#
    Lädt die Schriften der Website einmalig von Google Fonts herunter, damit Besucher sie von unserem Server
    bekommen und der Browser keine Verbindung zu Google aufbaut (Datenschutz, keine IP-Übertragung an Google).

    Erzeugt:
      - wwwroot/fonts/*.woff2 und wwwroot/fonts/schriften.css (eingebunden in Components/App.razor)
      - in Wartungsseite.html die Schriften als data:-URIs zwischen /* schriften-anfang */ und /* schriften-ende */
        (nur die Zeichen, die auf der Seite vorkommen; während des Deploys läuft die App nicht)

    Erneut ausführen, wenn
      - ein neues Material-Symbol gebraucht wird (in $Symbole ergänzen; sonst erscheint statt des Icons sein Name),
      - sich der Text der Wartungsseite ändert,
      - eine Schrift oder ein Schnitt dazukommt.

    Aufruf aus BudoShurenWebsite/BudoShurenWebsite/:  ./SchriftenLaden.ps1
    Lizenzen: PT Sans und Yuji Syuku SIL Open Font License 1.1, Material Symbols Apache License 2.0.
#>
$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'

# Alle Icons, die die Website verwendet, auch solche, die erst ein Skript einsetzt (lock_open_right beim Anzeigen
# des Passworts). Google liefert dann eine Datei mit nur diesen Icons (ca. 3 KB statt 345 KB).
$Symbole = @(
    'arrow_back', 'close', 'delete_forever', 'done', 'expand_circle_right', 'lock', 'lock_open_right',
    'picture_as_pdf', 'save', 'search', 'upload'
)

# Ohne Browser-Kennung liefert Google TTF statt WOFF2
$Kennung = 'Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/130.0 Safari/537.36'
$Projekt = $PSScriptRoot
$Ziel = Join-Path $Projekt 'wwwroot\fonts'
$Utf8 = New-Object System.Text.UTF8Encoding($false)

function Get-GoogleCss([string]$Url) {
    (Invoke-WebRequest -UseBasicParsing -UserAgent $Kennung -Uri $Url).Content
}

# Zerlegt die CSS von Google in Kommentar (Teilmenge, z. B. "latin" oder "[12]") und @font-face-Block
function Get-Schriftbloecke([string]$Css) {
    [regex]::Matches($Css, '(?:/\*\s*(?<teil>[^*]+?)\s*\*/\s*)?@font-face\s*\{(?<block>[^}]*)\}') | ForEach-Object {
        [pscustomobject]@{
            Teil  = $_.Groups['teil'].Value
            Block = $_.Groups['block'].Value
            Url   = [regex]::Match($_.Groups['block'].Value, 'url\((?<u>[^)]+)\)').Groups['u'].Value
        }
    }
}

function Get-Eigenschaft([string]$Block, [string]$Name) {
    [regex]::Match($Block, "$Name\s*:\s*(?<w>[^;]+);").Groups['w'].Value.Trim(" '`"")
}

# ---------------------------------------------------------------------------------------------- Website

if (Test-Path $Ziel) { Get-ChildItem $Ziel -Filter *.woff2 | Remove-Item }
else { New-Item -ItemType Directory $Ziel | Out-Null }

$ausgabe = New-Object System.Text.StringBuilder
[void]$ausgabe.AppendLine('/* Erzeugt von SchriftenLaden.ps1 - nicht von Hand ändern. */')

$quellen = @(
    # Nur lateinische Teilmengen: Kyrillisch, Griechisch usw. kommen auf der Website nicht vor
    @{ Url = 'https://fonts.googleapis.com/css2?family=PT+Sans:ital,wght@0,400;0,700;1,400;1,700&display=swap'; Teile = @('latin', 'latin-ext') },
    # Japanisch ist in ~120 Teilmengen aufgeteilt; der Browser lädt über unicode-range nur die benötigten
    @{ Url = 'https://fonts.googleapis.com/css2?family=Yuji+Syuku&display=swap'; Teile = $null },
    @{ Url = 'https://fonts.googleapis.com/css2?family=Material+Symbols+Outlined:opsz,wght,FILL,GRAD@48,400,0,0&icon_names=' + (($Symbole | Sort-Object -Unique) -join ',') + '&display=block'; Teile = $null }
)

foreach ($quelle in $quellen) {
    $css = Get-GoogleCss $quelle.Url
    foreach ($s in Get-Schriftbloecke $css) {
        if ($quelle.Teile -and $quelle.Teile -notcontains $s.Teil) { continue }
        $familie = (Get-Eigenschaft $s.Block 'font-family').ToLower() -replace '[^a-z0-9]+', '-'
        # Japanisch hat keine Kommentare, die Nummer der Teilmenge steht in der Adresse (….12.woff2)
        $teil = if ($s.Teil) { $s.Teil -replace '[^A-Za-z0-9-]', '' } else { [regex]::Match($s.Url, '\.(\d+)\.woff2$').Groups[1].Value }
        $name = ($familie, (Get-Eigenschaft $s.Block 'font-style'), (Get-Eigenschaft $s.Block 'font-weight'), $teil |
            Where-Object { $_ }) -join '-'
        $datei = "$name.woff2"
        Invoke-WebRequest -UseBasicParsing -UserAgent $Kennung -Uri $s.Url -OutFile (Join-Path $Ziel $datei)
        [void]$ausgabe.AppendLine("@font-face {$($s.Block.Replace($s.Url, $datei))}")
    }
    # Übrige Regeln (bei Material Symbols die Klasse .material-symbols-outlined) unverändert übernehmen
    $rest = [regex]::Replace($css, '(?:/\*[^*]*\*/\s*)?@font-face\s*\{[^}]*\}', '').Trim()
    if ($rest) { [void]$ausgabe.AppendLine($rest) }
}

[IO.File]::WriteAllText((Join-Path $Ziel 'schriften.css'), $ausgabe.ToString(), $Utf8)

# ---------------------------------------------------------------------------------------------- Wartungsseite

$seitePfad = Join-Path $Projekt 'Wartungsseite.html'
$seite = [IO.File]::ReadAllText($seitePfad, $Utf8)
$koerper = [regex]::Match($seite, '(?s)<body[^>]*>(.*)</body>').Groups[1].Value
$text = [Net.WebUtility]::HtmlDecode(($koerper -replace '<[^>]+>', ' ')) -replace '\s+', ' '
$zeichen = -join (($text.ToCharArray() | Sort-Object -Unique -CaseSensitive) + [char[]]' ')
$zeichenUrl = [uri]::EscapeDataString($zeichen)

$eingebettet = New-Object System.Text.StringBuilder
foreach ($familie in 'PT+Sans:wght@400;700', 'Yuji+Syuku') {
    $css = Get-GoogleCss "https://fonts.googleapis.com/css2?family=$familie&text=$zeichenUrl&display=swap"
    foreach ($s in Get-Schriftbloecke $css) {
        $daten = (Invoke-WebRequest -UseBasicParsing -UserAgent $Kennung -Uri $s.Url).Content
        $uri = 'data:font/woff2;base64,' + [Convert]::ToBase64String($daten)
        $block = ($s.Block.Replace($s.Url, $uri) -replace '\s+', ' ').Trim()
        [void]$eingebettet.AppendLine("        @font-face { $block }")
    }
}

$muster = '(?s)(/\* schriften-anfang[^*]*\*/\r?\n).*?(\s*/\* schriften-ende \*/)'
if (-not [regex]::IsMatch($seite, $muster)) { throw 'Wartungsseite.html: Markierungen schriften-anfang/-ende fehlen' }
$seite = [regex]::Replace($seite, $muster, { param($m) $m.Groups[1].Value + $eingebettet.ToString().TrimEnd() + $m.Groups[2].Value })
[IO.File]::WriteAllText($seitePfad, $seite, $Utf8)

$groesse = (Get-ChildItem $Ziel -Filter *.woff2 | Measure-Object Length -Sum)
Write-Host ("{0} Schriftdateien ({1:N0} KB) in wwwroot/fonts, Wartungsseite mit {2} Zeichen" -f $groesse.Count, ($groesse.Sum / 1KB), $zeichen.Length)
