using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjetoHotelAviao.Migrations
{
    /// <inheritdoc />
    public partial class Sprint1_SecureUserCard : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Usando procedure condicional — DROP COLUMN IF EXISTS só existe no MySQL 8.0.29+
            // Esta abordagem funciona em todas as versões do MySQL 8.
            migrationBuilder.Sql(@"
                DROP PROCEDURE IF EXISTS DropColumnIfExists_CVC;
                CREATE PROCEDURE DropColumnIfExists_CVC()
                BEGIN
                    IF EXISTS (
                        SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
                        WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'UserCards' AND COLUMN_NAME = 'CVC'
                    ) THEN
                        ALTER TABLE `UserCards` DROP COLUMN `CVC`;
                    END IF;
                END;
                CALL DropColumnIfExists_CVC();
                DROP PROCEDURE IF EXISTS DropColumnIfExists_CVC;");

            migrationBuilder.Sql(@"
                DROP PROCEDURE IF EXISTS DropColumnIfExists_CardNumber;
                CREATE PROCEDURE DropColumnIfExists_CardNumber()
                BEGIN
                    IF EXISTS (
                        SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
                        WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'UserCards' AND COLUMN_NAME = 'CardNumber'
                    ) THEN
                        ALTER TABLE `UserCards` DROP COLUMN `CardNumber`;
                    END IF;
                END;
                CALL DropColumnIfExists_CardNumber();
                DROP PROCEDURE IF EXISTS DropColumnIfExists_CardNumber;");

            migrationBuilder.Sql("ALTER TABLE `UserCards` ADD COLUMN IF NOT EXISTS `LastFourDigits` varchar(4) CHARACTER SET utf8mb4 NOT NULL DEFAULT '';");

            migrationBuilder.AlterColumn<int>(
                name: "Stars",
                table: "Hotels",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            // As colunas abaixo já existem no banco (foram adicionadas pelo FixDb() via SQL raw).
            // Usamos IF NOT EXISTS para tornar a migration idempotente e evitar "Duplicate column name".
            migrationBuilder.Sql("ALTER TABLE `Hotels` ADD COLUMN IF NOT EXISTS `BookingMode` longtext CHARACTER SET utf8mb4 NULL;");
            migrationBuilder.Sql("ALTER TABLE `Hotels` ADD COLUMN IF NOT EXISTS `CheckIn` longtext CHARACTER SET utf8mb4 NULL;");
            migrationBuilder.Sql("ALTER TABLE `Hotels` ADD COLUMN IF NOT EXISTS `CheckOut` longtext CHARACTER SET utf8mb4 NULL;");
            migrationBuilder.Sql("ALTER TABLE `Hotels` ADD COLUMN IF NOT EXISTS `Country` longtext CHARACTER SET utf8mb4 NULL;");
            migrationBuilder.Sql("ALTER TABLE `Hotels` ADD COLUMN IF NOT EXISTS `IsAccessible` tinyint(1) NOT NULL DEFAULT 0;");
            migrationBuilder.Sql("ALTER TABLE `Hotels` ADD COLUMN IF NOT EXISTS `ReceptionMode` longtext CHARACTER SET utf8mb4 NULL;");
            migrationBuilder.Sql("ALTER TABLE `Hotels` ADD COLUMN IF NOT EXISTS `Region` longtext CHARACTER SET utf8mb4 NULL;");
            migrationBuilder.Sql("ALTER TABLE `Hotels` ADD COLUMN IF NOT EXISTS `Status` longtext CHARACTER SET utf8mb4 NOT NULL DEFAULT 'publicada';");
            migrationBuilder.Sql("ALTER TABLE `Hotels` ADD COLUMN IF NOT EXISTS `ZipCode` longtext CHARACTER SET utf8mb4 NULL;");

            migrationBuilder.Sql("ALTER TABLE `Flights` ADD COLUMN IF NOT EXISTS `BusinessPrice` decimal(18,2) NULL;");
            migrationBuilder.Sql("ALTER TABLE `Flights` ADD COLUMN IF NOT EXISTS `EconomyPrice` decimal(18,2) NULL;");
            migrationBuilder.Sql("ALTER TABLE `Flights` ADD COLUMN IF NOT EXISTS `FirstClassPrice` decimal(18,2) NULL;");
            migrationBuilder.Sql("ALTER TABLE `Flights` ADD COLUMN IF NOT EXISTS `FlightClasses` longtext CHARACTER SET utf8mb4 NULL;");
            migrationBuilder.Sql("ALTER TABLE `Flights` ADD COLUMN IF NOT EXISTS `Frequency` longtext CHARACTER SET utf8mb4 NULL;");
            migrationBuilder.Sql("ALTER TABLE `Flights` ADD COLUMN IF NOT EXISTS `IsAccessible` tinyint(1) NOT NULL DEFAULT 0;");
            migrationBuilder.Sql("ALTER TABLE `Flights` ADD COLUMN IF NOT EXISTS `Status` longtext CHARACTER SET utf8mb4 NOT NULL DEFAULT 'publicada';");
            migrationBuilder.Sql("ALTER TABLE `Flights` ADD COLUMN IF NOT EXISTS `Terminal` longtext CHARACTER SET utf8mb4 NULL;");

            migrationBuilder.Sql("ALTER TABLE `Bookings` ADD COLUMN IF NOT EXISTS `FlightClass` longtext CHARACTER SET utf8mb4 NULL;");
            migrationBuilder.Sql("ALTER TABLE `Bookings` ADD COLUMN IF NOT EXISTS `IsRoundTrip` tinyint(1) NOT NULL DEFAULT 0;");

            migrationBuilder.Sql("ALTER TABLE `AspNetUsers` ADD COLUMN IF NOT EXISTS `Address` longtext CHARACTER SET utf8mb4 NULL;");
            migrationBuilder.Sql("ALTER TABLE `AspNetUsers` ADD COLUMN IF NOT EXISTS `DateOfBirth` datetime(6) NULL;");
            migrationBuilder.Sql("ALTER TABLE `AspNetUsers` ADD COLUMN IF NOT EXISTS `ProfilePicture` longtext CHARACTER SET utf8mb4 NULL;");
            migrationBuilder.Sql("ALTER TABLE `AspNetUsers` ADD COLUMN IF NOT EXISTS `Role` int NOT NULL DEFAULT 0;");

            migrationBuilder.Sql(@"
                CREATE TABLE IF NOT EXISTS `Administrators` (
                    `Id` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
                    CONSTRAINT `PK_Administrators` PRIMARY KEY (`Id`),
                    CONSTRAINT `FK_Administrators_AspNetUsers_Id` FOREIGN KEY (`Id`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
                ) CHARACTER SET=utf8mb4;");

            migrationBuilder.Sql(@"
                CREATE TABLE IF NOT EXISTS `AdminTasks` (
                    `Id` int NOT NULL AUTO_INCREMENT,
                    `Title` longtext CHARACTER SET utf8mb4 NOT NULL,
                    `Description` longtext CHARACTER SET utf8mb4 NULL,
                    `Status` longtext CHARACTER SET utf8mb4 NOT NULL,
                    `Priority` longtext CHARACTER SET utf8mb4 NOT NULL,
                    `AssignedTo` longtext CHARACTER SET utf8mb4 NULL,
                    `CreatedAt` datetime(6) NOT NULL,
                    `CompletedAt` datetime(6) NULL,
                    CONSTRAINT `PK_AdminTasks` PRIMARY KEY (`Id`)
                ) CHARACTER SET=utf8mb4;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Administrators");

            migrationBuilder.DropTable(
                name: "AdminTasks");

            migrationBuilder.DropColumn(
                name: "LastFourDigits",
                table: "UserCards");

            migrationBuilder.DropColumn(
                name: "BookingMode",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "CheckIn",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "CheckOut",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "Country",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "IsAccessible",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "ReceptionMode",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "Region",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "ZipCode",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "BusinessPrice",
                table: "Flights");

            migrationBuilder.DropColumn(
                name: "EconomyPrice",
                table: "Flights");

            migrationBuilder.DropColumn(
                name: "FirstClassPrice",
                table: "Flights");

            migrationBuilder.DropColumn(
                name: "FlightClasses",
                table: "Flights");

            migrationBuilder.DropColumn(
                name: "Frequency",
                table: "Flights");

            migrationBuilder.DropColumn(
                name: "IsAccessible",
                table: "Flights");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Flights");

            migrationBuilder.DropColumn(
                name: "Terminal",
                table: "Flights");

            migrationBuilder.DropColumn(
                name: "FlightClass",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "IsRoundTrip",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "DateOfBirth",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "ProfilePicture",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "Role",
                table: "AspNetUsers");

            migrationBuilder.AddColumn<string>(
                name: "CVC",
                table: "UserCards",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "CardNumber",
                table: "UserCards",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "Stars",
                table: "Hotels",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
