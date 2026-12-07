# Änderungen

## 2.2.1.1 – Dezember 2026: Wartungsseite

- Während eines Updates erscheint eine Wartungsseite im Stil der Website; sie lädt sich alle 30 Sekunden selbst neu

## 2.2.1.0 – Dezember 2026: Veranstaltungen im Kalender

- Abgesagte Veranstaltungen tauchten nach dem Archivieren wieder im Kalender auf; das Update räumt solche Einträge auch auf
- Beim Absagen einstellbar: Einträge entfernen (wie bisher) oder mit „Abgesagt:“ vor dem Titel im Kalender stehen lassen
- In der Übersicht einer Veranstaltung lässt sie sich jederzeit aus dem Kalender nehmen und wieder aufnehmen

## 2.2.0.2 – Dezember 2026: Sicherheitsupdate

- „Passwort vergessen“ funktioniert wieder: Der Code aus dem Link in der Mail kam nicht im Formular an
- Ein beschädigter Link zum Zurücksetzen führt auf die Seite „Link ungültig“ statt auf eine Fehlerseite
- Sicherheitsupdate für die Bildverarbeitung (ImageSharp 3.2) und ein Kryptografie-Paket (System.Security.Cryptography.Pkcs)

## 2.2.0.1 – Oktober 2026: Nachtrag zum Kontaktformular

- Datenschutzerklärung um den Abschnitt „Kontaktformular“ ergänzt
- Absender und Text im Protokoll werden nach 90 Tagen von einem Hintergrundlauf gelöscht; Prüfung dazu im Systemzustand
- Der Besucherzähler speichert die E-Mail-Adresse des Absenders nicht mehr

## 2.2.0.0 – Oktober 2026: Kontaktformular

- Protokoll aller Nachrichten aus dem Kontaktformular; Auswertung auf der Admin-Seite (Zahlen je Abteilung und Zeitraum, Verlauf)
- Besserer Spam-Schutz ohne Captcha: Zeit bis zum Absenden, Inhalt (Links), Anzahl der Nachrichten
- Die Bestätigung an den Absender enthält den Text der Nachricht nicht mehr

## 2.1.0.0 – Oktober 2026: Modul „Veranstaltungen“

- Veranstaltungen (ein- und mehrtägig) anlegen, veröffentlichen, absagen; Eintrag im Kalender
- Anmeldung ohne Benutzerkonto nur per E-Mail (mit Bestätigungslink), Begleitpersonen, Info-Adressen, Anmeldung für einzelne Tage einstellbar
- Selbstverwaltung über einen persönlichen Link: Daten ändern, umbuchen, abmelden
- Übersicht für Organisatoren: Teilnehmerliste mit Änderungen, ablehnen, manuell anmelden, CSV, Rundmails, Tag absagen
- Benachrichtigungen an Organisatoren und weitere Adressen (sofort oder als Tageszusammenfassung)
- Admins verwalten alle Veranstaltungen, Abteilungsleiter die ihrer Abteilung und die des Gesamtvereins
- Eingeschaltet wird das Modul auf dem Server mit `Veranstaltungen:Aktiviert = true` in der `appsettings.json` (Standard: aus)

## 20.08.2026

- Statische Bilder aktualisiert (neues Dojo, Eingang, Trainingsfläche)
- Logging erweitert
- „Aktuelles“ eingebaut: Blog-System, u. a. für SEO-Content
- „Wissen“ (Themen)
