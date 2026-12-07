using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BudoShurenWebsite.Migrations
{
    /// <inheritdoc />
    public partial class VeranstaltungImKalender : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "AbgesagtUtc",
                table: "Veranstaltungen",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ImKalender",
                table: "Veranstaltungen",
                type: "bit",
                nullable: false,
                defaultValue: true);

            // Abgesagte Veranstaltungen kamen beim Archivieren zurück in den Kalender (Issue #10). Erkennbar sind sie am
            // Status oder, schon archiviert, an der protokollierten Absage-Nachricht (Status 2 = Abgesagt, Art 2 = VeranstaltungAbgesagt).
            // EXEC: die neuen Spalten sind erst nach dem ALTER TABLE bekannt
            migrationBuilder.Sql(@"EXEC(N'
UPDATE v SET
    AbgesagtUtc = COALESCE(
        (SELECT MAX(n.GesendetUtc) FROM VeranstaltungNachrichten n WHERE n.VeranstaltungId = v.Id AND n.Art = 2),
        v.GeaendertUtc, v.ErstelltUtc),
    ImKalender = 0
FROM Veranstaltungen v
WHERE v.Status = 2
   OR EXISTS (SELECT 1 FROM VeranstaltungNachrichten n WHERE n.VeranstaltungId = v.Id AND n.Art = 2)')");

            migrationBuilder.Sql(@"EXEC(N'
DELETE a
FROM Appointments a
INNER JOIN VeranstaltungsTage t ON t.Id = a.VeranstaltungsTagId
INNER JOIN Veranstaltungen v ON v.Id = t.VeranstaltungId
WHERE v.ImKalender = 0')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AbgesagtUtc",
                table: "Veranstaltungen");

            migrationBuilder.DropColumn(
                name: "ImKalender",
                table: "Veranstaltungen");
        }
    }
}
