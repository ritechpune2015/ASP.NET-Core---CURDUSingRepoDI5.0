using Microsoft.EntityFrameworkCore.Migrations;

namespace CURDUSingRepoDI5._0.Migrations
{
    public partial class Seed : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Depts",
                columns: new[] { "DeptID", "DeptName" },
                values: new object[] { 1L, "Computer" });

            migrationBuilder.InsertData(
                table: "Depts",
                columns: new[] { "DeptID", "DeptName" },
                values: new object[] { 2L, "Sales" });

            migrationBuilder.InsertData(
                table: "Depts",
                columns: new[] { "DeptID", "DeptName" },
                values: new object[] { 3L, "Purchase" });

            migrationBuilder.InsertData(
                table: "Emps",
                columns: new[] { "EmpID", "Address", "DeptID", "EmailID", "EmpName", "MobileNo", "Salary" },
                values: new object[] { 1L, "Akurdi Pune", 1L, "Amol@hotmail.com", "Amol", "98987878", 45000m });

            migrationBuilder.InsertData(
                table: "Emps",
                columns: new[] { "EmpID", "Address", "DeptID", "EmailID", "EmpName", "MobileNo", "Salary" },
                values: new object[] { 2L, "Nigdi Pune", 1L, "amit@hotmail.com", "Amit", "78987878", 85000m });

            migrationBuilder.InsertData(
                table: "Emps",
                columns: new[] { "EmpID", "Address", "DeptID", "EmailID", "EmpName", "MobileNo", "Salary" },
                values: new object[] { 3L, "Akurdi Pune", 3L, "akash@hotmail.com", "Akash", "98987878", 95000m });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Depts",
                keyColumn: "DeptID",
                keyValue: 2L);

            migrationBuilder.DeleteData(
                table: "Emps",
                keyColumn: "EmpID",
                keyValue: 1L);

            migrationBuilder.DeleteData(
                table: "Emps",
                keyColumn: "EmpID",
                keyValue: 2L);

            migrationBuilder.DeleteData(
                table: "Emps",
                keyColumn: "EmpID",
                keyValue: 3L);

            migrationBuilder.DeleteData(
                table: "Depts",
                keyColumn: "DeptID",
                keyValue: 1L);

            migrationBuilder.DeleteData(
                table: "Depts",
                keyColumn: "DeptID",
                keyValue: 3L);
        }
    }
}
