using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EcoleAPI.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Etudiants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Prenom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DateNaissance = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateInscription = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Etudiants", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Professeurs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Prenom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Specialite = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DateEmbauche = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Professeurs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Cours",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titre = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Credits = table.Column<int>(type: "int", nullable: false),
                    MaxEtudiants = table.Column<int>(type: "int", nullable: false, defaultValue: 30),
                    ProfesseurId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cours", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cours_Professeurs_ProfesseurId",
                        column: x => x.ProfesseurId,
                        principalTable: "Professeurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Inscriptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EtudiantId = table.Column<int>(type: "int", nullable: false),
                    CoursId = table.Column<int>(type: "int", nullable: false),
                    DateInscription = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inscriptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Inscriptions_Cours_CoursId",
                        column: x => x.CoursId,
                        principalTable: "Cours",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Inscriptions_Etudiants_EtudiantId",
                        column: x => x.EtudiantId,
                        principalTable: "Etudiants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Notes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EtudiantId = table.Column<int>(type: "int", nullable: false),
                    CoursId = table.Column<int>(type: "int", nullable: false),
                    Valeur = table.Column<decimal>(type: "decimal(4,2)", precision: 4, scale: 2, nullable: false),
                    DateAttribution = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notes_Cours_CoursId",
                        column: x => x.CoursId,
                        principalTable: "Cours",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Notes_Etudiants_EtudiantId",
                        column: x => x.EtudiantId,
                        principalTable: "Etudiants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Cours",
                columns: new[] { "Id", "Credits", "Description", "MaxEtudiants", "ProfesseurId", "Titre" },
                values: new object[,]
                {
                    { 3, 5, "Principes de la mecanique quantique", 20, null, "Mecanique Quantique" },
                    { 4, 4, "Conception et requetage de bases de donnees relationnelles", 30, null, "Bases de Donnees" }
                });

            migrationBuilder.InsertData(
                table: "Etudiants",
                columns: new[] { "Id", "DateInscription", "DateNaissance", "Email", "IsActive", "Nom", "Prenom" },
                values: new object[,]
                {
                    { 1, new DateTime(2022, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2000, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "alice.lefebvre@student.fr", true, "Lefebvre", "Alice" },
                    { 2, new DateTime(2022, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2001, 7, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "thomas.moreau@student.fr", true, "Moreau", "Thomas" },
                    { 3, new DateTime(2022, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2000, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "emma.simon@student.fr", true, "Simon", "Emma" },
                    { 4, new DateTime(2023, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2001, 4, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "hugo.laurent@student.fr", true, "Laurent", "Hugo" },
                    { 5, new DateTime(2023, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2002, 8, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "lea.michel@student.fr", true, "Michel", "Lea" }
                });

            migrationBuilder.InsertData(
                table: "Professeurs",
                columns: new[] { "Id", "DateEmbauche", "Email", "IsActive", "Nom", "Prenom", "Specialite" },
                values: new object[,]
                {
                    { 1, new DateTime(2018, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "jean.martin@ecole.fr", true, "Martin", "Jean", "Mathematiques" },
                    { 2, new DateTime(2019, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "marie.dupont@ecole.fr", true, "Dupont", "Marie", "Informatique" },
                    { 3, new DateTime(2020, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "luc.bernard@ecole.fr", true, "Bernard", "Luc", "Physique" }
                });

            migrationBuilder.InsertData(
                table: "Cours",
                columns: new[] { "Id", "Credits", "Description", "MaxEtudiants", "ProfesseurId", "Titre" },
                values: new object[,]
                {
                    { 1, 6, "Cours d'algebre lineaire avance", 30, 1, "Algebre Lineaire" },
                    { 2, 4, "Introduction a la programmation orientee objet en C#", 25, 2, "Programmation C#" }
                });

            migrationBuilder.InsertData(
                table: "Inscriptions",
                columns: new[] { "Id", "CoursId", "DateInscription", "EtudiantId" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2022, 9, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 2, 2, new DateTime(2022, 9, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 3, 2, new DateTime(2022, 9, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 2 }
                });

            migrationBuilder.InsertData(
                table: "Notes",
                columns: new[] { "Id", "CoursId", "DateAttribution", "EtudiantId", "Valeur" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2022, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 15.5m },
                    { 2, 2, new DateTime(2022, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 17.0m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cours_ProfesseurId",
                table: "Cours",
                column: "ProfesseurId");

            migrationBuilder.CreateIndex(
                name: "IX_Etudiants_Email",
                table: "Etudiants",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Inscriptions_CoursId",
                table: "Inscriptions",
                column: "CoursId");

            migrationBuilder.CreateIndex(
                name: "IX_Inscriptions_EtudiantId_CoursId",
                table: "Inscriptions",
                columns: new[] { "EtudiantId", "CoursId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Notes_CoursId",
                table: "Notes",
                column: "CoursId");

            migrationBuilder.CreateIndex(
                name: "IX_Notes_EtudiantId",
                table: "Notes",
                column: "EtudiantId");

            migrationBuilder.CreateIndex(
                name: "IX_Professeurs_Email",
                table: "Professeurs",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Inscriptions");

            migrationBuilder.DropTable(
                name: "Notes");

            migrationBuilder.DropTable(
                name: "Cours");

            migrationBuilder.DropTable(
                name: "Etudiants");

            migrationBuilder.DropTable(
                name: "Professeurs");
        }
    }
}
