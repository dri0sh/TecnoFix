using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class RenameUserTablesToEnglish : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Tabla de usuarios: de español a inglés
            migrationBuilder.RenameTable(name: "Usuarios", newName: "Users");

            migrationBuilder.RenameColumn(name: "Nombre", table: "Users", newName: "Name");
            migrationBuilder.RenameColumn(name: "Correo", table: "Users", newName: "Email");
            migrationBuilder.RenameColumn(name: "Telefono", table: "Users", newName: "PhoneNumber");
            migrationBuilder.RenameColumn(name: "Especialidad", table: "Users", newName: "Specialty");
            migrationBuilder.RenameColumn(name: "Habilitado", table: "Users", newName: "IsEnabled");
            migrationBuilder.RenameColumn(name: "IdRol", table: "Users", newName: "RoleId");

            migrationBuilder.RenameColumn(name: "Nombre", table: "Roles", newName: "Name");

            migrationBuilder.RenameIndex(name: "IX_Usuarios_Correo", table: "Users", newName: "IX_Users_Email");
            migrationBuilder.RenameIndex(name: "IX_Usuarios_IdRol", table: "Users", newName: "IX_Users_RoleId");
            migrationBuilder.RenameIndex(name: "IX_Usuarios_Rut", table: "Users", newName: "IX_Users_Rut");

            // Llave primaria y llaves foráneas con los nombres que genera EF para la tabla Users
            migrationBuilder.Sql("ALTER TABLE \"Users\" RENAME CONSTRAINT \"PK_Usuarios\" TO \"PK_Users\";");
            migrationBuilder.Sql("ALTER TABLE \"Users\" RENAME CONSTRAINT \"FK_Usuarios_Roles_IdRol\" TO \"FK_Users_Roles_RoleId\";");
            migrationBuilder.Sql("ALTER TABLE \"RepairOrders\" RENAME CONSTRAINT \"FK_RepairOrders_Usuarios_ClientId\" TO \"FK_RepairOrders_Users_ClientId\";");
            migrationBuilder.Sql("ALTER TABLE \"RepairOrders\" RENAME CONSTRAINT \"FK_RepairOrders_Usuarios_RegisteredById\" TO \"FK_RepairOrders_Users_RegisteredById\";");
            migrationBuilder.Sql("ALTER TABLE \"RepairOrders\" RENAME CONSTRAINT \"FK_RepairOrders_Usuarios_ResponsibleTechnicianId\" TO \"FK_RepairOrders_Users_ResponsibleTechnicianId\";");
            migrationBuilder.Sql("ALTER TABLE \"OrderLogs\" RENAME CONSTRAINT \"FK_OrderLogs_Usuarios_ResponsibleId\" TO \"FK_OrderLogs_Users_ResponsibleId\";");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE \"Users\" RENAME CONSTRAINT \"PK_Users\" TO \"PK_Usuarios\";");
            migrationBuilder.Sql("ALTER TABLE \"Users\" RENAME CONSTRAINT \"FK_Users_Roles_RoleId\" TO \"FK_Usuarios_Roles_IdRol\";");
            migrationBuilder.Sql("ALTER TABLE \"RepairOrders\" RENAME CONSTRAINT \"FK_RepairOrders_Users_ClientId\" TO \"FK_RepairOrders_Usuarios_ClientId\";");
            migrationBuilder.Sql("ALTER TABLE \"RepairOrders\" RENAME CONSTRAINT \"FK_RepairOrders_Users_RegisteredById\" TO \"FK_RepairOrders_Usuarios_RegisteredById\";");
            migrationBuilder.Sql("ALTER TABLE \"RepairOrders\" RENAME CONSTRAINT \"FK_RepairOrders_Users_ResponsibleTechnicianId\" TO \"FK_RepairOrders_Usuarios_ResponsibleTechnicianId\";");
            migrationBuilder.Sql("ALTER TABLE \"OrderLogs\" RENAME CONSTRAINT \"FK_OrderLogs_Users_ResponsibleId\" TO \"FK_OrderLogs_Usuarios_ResponsibleId\";");

            migrationBuilder.RenameIndex(name: "IX_Users_Email", table: "Users", newName: "IX_Usuarios_Correo");
            migrationBuilder.RenameIndex(name: "IX_Users_RoleId", table: "Users", newName: "IX_Usuarios_IdRol");
            migrationBuilder.RenameIndex(name: "IX_Users_Rut", table: "Users", newName: "IX_Usuarios_Rut");

            migrationBuilder.RenameColumn(name: "Name", table: "Roles", newName: "Nombre");

            migrationBuilder.RenameColumn(name: "Name", table: "Users", newName: "Nombre");
            migrationBuilder.RenameColumn(name: "Email", table: "Users", newName: "Correo");
            migrationBuilder.RenameColumn(name: "PhoneNumber", table: "Users", newName: "Telefono");
            migrationBuilder.RenameColumn(name: "Specialty", table: "Users", newName: "Especialidad");
            migrationBuilder.RenameColumn(name: "IsEnabled", table: "Users", newName: "Habilitado");
            migrationBuilder.RenameColumn(name: "RoleId", table: "Users", newName: "IdRol");

            migrationBuilder.RenameTable(name: "Users", newName: "Usuarios");
        }
    }
}
