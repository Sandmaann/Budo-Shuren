namespace BudoShurenWebsite.Global
{
    /// <summary>
    /// Alle japanischen Schriftzeichen der Website an einer Stelle. Seiten, Komponenten und Mails verwenden nur diese
    /// Konstanten; <c>KanjiTests</c> schlägt fehl, sobald irgendwo sonst im Code japanische Zeichen stehen oder zwei
    /// Konstanten denselben Wert haben (so fällt eine kopierte Seite mit der Überschrift der Vorlage auf).
    ///
    /// Zu jedem Eintrag gehören Lesung und Bedeutung: Wer kein Japanisch kann, sieht so wenigstens, ob Zeichen und
    /// Lesung zueinander passen (Silben zählen, bei https://jisho.org nachschlagen). Neue oder geänderte Einträge
    /// bitte von jemandem prüfen lassen, der Japanisch kann.
    ///
    /// Nicht erfasst: Texte aus der Datenbank (Kopfzeile der Themen-Beiträge) und die Syncfusion-Übersetzungen in
    /// Resources/*.resx.
    /// </summary>
    public static class Kanji
    {
        // --- Dojo und Kampfkünste ---

        /// <summary>bu-dō shū-ren dō-jō – „Budo Shuren Dojo“, Name des Dojos</summary>
        public const string Dojo = "武道修練道場";

        /// <summary>bu-dō – „Weg des Kriegers“, Kampfkunst allgemein</summary>
        public const string Budo = "武道";

        /// <summary>bu-dō-ka – „Budō-Übender“</summary>
        public const string Budoka = "武道家";

        /// <summary>ai-ki-dō – „Weg der Harmonie der Kraft“. Bewusst die alte Schreibweise mit 氣 (nicht 気).</summary>
        public const string Aikido = "合氣道";

        /// <summary>i-ai-dō – „Weg des Schwertziehens“</summary>
        public const string Iaido = "居合道";

        /// <summary>jō-dō – „Weg des Stocks“</summary>
        public const string Jodo = "杖道";

        /// <summary>bu-jin-kan – „Halle des göttlichen Kriegers“</summary>
        public const string Bujinkan = "武神館";

        /// <summary>gen-bu-kan – „Halle des schwarzen Kriegers“ (Genbu: Schildkröte, Wächter des Nordens)</summary>
        public const string Genbukan = "玄武館";

        // --- Die neun Schulen des Bujinkan ---

        /// <summary>gyok-ko ryū kos-shi-jutsu</summary>
        public const string GyokkoRyu = "玉虎流骨指術";

        /// <summary>ku-ki-shin-den ryū hap-pō bi-ken-jutsu</summary>
        public const string KukishindenRyu = "九鬼神伝流八法秘剣術";

        /// <summary>ta-ka-gi yō-shin ryū jū-tai-jutsu</summary>
        public const string TakagiyoshinRyu = "高木揚心流柔体術";

        /// <summary>ko-tō ryū kop-pō-jutsu</summary>
        public const string KotoRyu = "虎倒流骨法術";

        /// <summary>shin-den fu-dō ryū da-ken-tai-jutsu</summary>
        public const string ShindenfudoRyu = "神伝不動流打拳体術";

        /// <summary>gi-kan ryū kop-pō-jutsu</summary>
        public const string GikanRyu = "義鑑流骨法術";

        /// <summary>ku-mo-ga-ku-re ryū nin-pō</summary>
        public const string KumogakureRyu = "雲隠流忍法";

        /// <summary>gyo-ku-shin ryū nin-pō</summary>
        public const string GyokushinRyu = "玉心流忍法";

        /// <summary>to-ga-ku-re ryū nin-pō</summary>
        public const string TogakureRyu = "戸隠流忍法";

        // --- Seitenüberschriften ---

        /// <summary>chi-shiki – „Wissen“ (Themen; auch Vorgabe für neue Themen-Beiträge)</summary>
        public const string Wissen = "知識";

        /// <summary>ren-raku – „Kontakt, Verbindung aufnehmen“</summary>
        public const string Kontakt = "連絡";

        /// <summary>oku-zuke – „Kolophon“, Impressum</summary>
        public const string Impressum = "運営者情報";

        /// <summary>tomo no kai – „Freundeskreis“, Verein</summary>
        public const string Verein = "友の会";

        /// <summary>kai-in – „Mitglied“</summary>
        public const string Mitglieder = "会員";

        /// <summary>men-bā e-ri-a – „Mitgliederbereich“ (Katakana)</summary>
        public const string Mitgliederbereich = "会員専用ページ";

        /// <summary>tō-roku – „Registrierung“</summary>
        public const string Registrierung = "登録";

        /// <summary>pa-su-wā-do – „Passwort“ (Katakana)</summary>
        public const string Passwort = "パスワード";

        /// <summary>mē-ru kaku-nin – „E-Mail-Bestätigung“</summary>
        public const string MailBestaetigung = "メールアドレスの確認";

        /// <summary>a-ku-se-su kyo-hi – „Zugriff verweigert“</summary>
        public const string ZugriffVerweigert = "アクセス拒否";

        /// <summary>su-mi-ma-sen – „Entschuldigung“</summary>
        public const string Entschuldigung = "すみません";

        /// <summary>a-ri-ga-tō go-za-i-ma-su – „Vielen Dank“</summary>
        public const string Danke = "有難うございます";

        /// <summary>e-rā – „Fehler“ (Katakana)</summary>
        public const string Fehler = "エラー";

        // --- Sonstiges ---

        /// <summary>yo-ro-shi-ku o-ne-gai-shi-ma-su – Grußformel am Ende einer Bitte (Mail an Abteilungsleiter)</summary>
        public const string Grussformel = "よろしくお願いします";

        /// <summary>otoko – „Mann“ (Umkleide)</summary>
        public const string Mann = "男";

        /// <summary>onna – „Frau“ (Umkleide)</summary>
        public const string Frau = "女";

        /// <summary>kan-ji – „Kanji“, das Wort selbst (Hinweis im Themen-Editor)</summary>
        public const string Schriftzeichen = "漢字";

        /// <summary>ei-koku natsu kō-shū-kai bun-ka kō-ryū en-bu-sai – Titel der YouTube-Videos vom BKA-Sommerseminar
        /// (von YouTube übernommen)</summary>
        public const string BkaSommerseminar = "英国夏講習会文化交流演武祭";
    }
}
