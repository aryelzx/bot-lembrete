using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Alarme.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Lembretes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Mensagem = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Horario = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    TipoRecorrencia = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    DiasDaSemana = table.Column<int>(type: "integer", nullable: false),
                    Ativo = table.Column<bool>(type: "boolean", nullable: false),
                    CriadoEm = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UltimoDisparoEm = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lembretes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LogsDisparo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LembreteId = table.Column<Guid>(type: "uuid", nullable: false),
                    MensagemEnviada = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    DisparadoEm = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Sucesso = table.Column<bool>(type: "boolean", nullable: false),
                    ErroDetalhe = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LogsDisparo", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LogsDisparo_LembreteId",
                table: "LogsDisparo",
                column: "LembreteId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Lembretes");

            migrationBuilder.DropTable(
                name: "LogsDisparo");
        }
    }
}
