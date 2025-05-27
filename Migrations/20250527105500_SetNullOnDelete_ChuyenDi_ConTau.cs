using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyTauThuyen.Migrations
{
    /// <inheritdoc />
    public partial class SetNullOnDelete_ChuyenDi_ConTau : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChuyenDis_ConTaus_IdTau",
                table: "ChuyenDis");

            // Bỏ các lệnh DropIndex và DropColumn không còn tồn tại
            //migrationBuilder.DropForeignKey(
            //    name: "FK_ConTaus_NguoiDungs_NguoiDungIdNguoiDung",
            //    table: "ConTaus");

            //migrationBuilder.DropIndex(
            //    name: "IX_ConTaus_NguoiDungIdNguoiDung",
            //    table: "ConTaus");

            //migrationBuilder.DropColumn(
            //    name: "NguoiDungIdNguoiDung",
            //    table: "ConTaus");

            migrationBuilder.AlterColumn<int>(
                name: "IdTau",
                table: "ChuyenDis",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_ConTaus_IdNguoiDung",
                table: "ConTaus",
                column: "IdNguoiDung");

            migrationBuilder.AddForeignKey(
                name: "FK_ChuyenDis_ConTaus_IdTau",
                table: "ChuyenDis",
                column: "IdTau",
                principalTable: "ConTaus",
                principalColumn: "IdTau",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_ConTaus_NguoiDungs_IdNguoiDung",
                table: "ConTaus",
                column: "IdNguoiDung",
                principalTable: "NguoiDungs",
                principalColumn: "IdNguoiDung",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChuyenDis_ConTaus_IdTau",
                table: "ChuyenDis");

            migrationBuilder.DropForeignKey(
                name: "FK_ConTaus_NguoiDungs_IdNguoiDung",
                table: "ConTaus");

            migrationBuilder.DropIndex(
                name: "IX_ConTaus_IdNguoiDung",
                table: "ConTaus");

            //migrationBuilder.AddColumn<int>(
            //    name: "NguoiDungIdNguoiDung",
            //    table: "ConTaus",
            //    type: "int",
            //    nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "IdTau",
                table: "ChuyenDis",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            //migrationBuilder.CreateIndex(
            //    name: "IX_ConTaus_NguoiDungIdNguoiDung",
            //    table: "ConTaus",
            //    column: "NguoiDungIdNguoiDung");

            migrationBuilder.AddForeignKey(
                name: "FK_ChuyenDis_ConTaus_IdTau",
                table: "ChuyenDis",
                column: "IdTau",
                principalTable: "ConTaus",
                principalColumn: "IdTau",
                onDelete: ReferentialAction.Restrict);

            //migrationBuilder.AddForeignKey(
            //    name: "FK_ConTaus_NguoiDungs_NguoiDungIdNguoiDung",
            //    table: "ConTaus",
            //    column: "NguoiDungIdNguoiDung",
            //    principalTable: "NguoiDungs",
            //    principalColumn: "IdNguoiDung");
        }
    }
}
