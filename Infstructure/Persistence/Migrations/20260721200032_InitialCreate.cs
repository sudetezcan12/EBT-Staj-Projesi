using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Basvurulars",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    girilen_kapasite = table.Column<int>(type: "integer", nullable: false),
                    tarih = table.Column<int>(type: "integer", nullable: false),
                    nokta_id = table.Column<int>(type: "integer", nullable: false),
                    firma_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Basvurulars", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Noktalars",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nokta_adi = table.Column<string>(type: "text", nullable: false),
                    mak_kapasite = table.Column<int>(type: "integer", nullable: false),
                    onay_durumu = table.Column<string>(type: "text", nullable: false),
                    firma_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Noktalars", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tahsisatlars",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    HesaplananTutar = table.Column<int>(type: "integer", nullable: false),
                    NoktaId = table.Column<int>(type: "integer", nullable: false),
                    firmaId = table.Column<int>(type: "integer", nullable: false),
                    baslangıc_tarihi = table.Column<int>(type: "integer", nullable: false),
                    bitis_tarihi = table.Column<int>(type: "integer", nullable: false),
                    nokta = table.Column<string>(type: "text", nullable: false),
                    miktar = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tahsisatlars", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    firma_adi = table.Column<string>(type: "text", nullable: false),
                    rol = table.Column<string>(type: "text", nullable: false),
                    sifre = table.Column<int>(type: "integer", nullable: false),
                    kullanici_adi = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Basvurulars");

            migrationBuilder.DropTable(
                name: "Noktalars");

            migrationBuilder.DropTable(
                name: "tahsisatlars");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
