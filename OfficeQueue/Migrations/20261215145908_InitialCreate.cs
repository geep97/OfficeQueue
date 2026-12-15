using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OfficeQueue.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Admins_Colleges_CollegeId",
                table: "Admins");

            migrationBuilder.DropForeignKey(
                name: "FK_Admins_Faculties_FacultyId",
                table: "Admins");

            migrationBuilder.DropForeignKey(
                name: "FK_Admins_User_UserId",
                table: "Admins");

            migrationBuilder.DropForeignKey(
                name: "FK_Departments_Faculties_FacultyId",
                table: "Departments");

            migrationBuilder.DropForeignKey(
                name: "FK_Faculties_Colleges_CollegeId",
                table: "Faculties");

            migrationBuilder.DropForeignKey(
                name: "FK_Lecturers_Departments_DepartmentId",
                table: "Lecturers");

            migrationBuilder.DropForeignKey(
                name: "FK_Lecturers_User_UserId",
                table: "Lecturers");

            migrationBuilder.DropForeignKey(
                name: "FK_OfficeHours_Lecturers_LecturerId",
                table: "OfficeHours");

            migrationBuilder.DropForeignKey(
                name: "FK_ProgrammeStreams_Departments_DepartmentId",
                table: "ProgrammeStreams");

            migrationBuilder.DropForeignKey(
                name: "FK_ProgrammeStreams_Programmes_ProgrammeId",
                table: "ProgrammeStreams");

            migrationBuilder.DropForeignKey(
                name: "FK_Session_Lecturers_LecturerId",
                table: "Session");

            migrationBuilder.DropForeignKey(
                name: "FK_Student_ProgrammeStreams_ProgrammeStreamId",
                table: "Student");

            migrationBuilder.DropIndex(
                name: "IX_Visit_OnePerSlot",
                table: "Visit");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProgrammeStreams",
                table: "ProgrammeStreams");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Programmes",
                table: "Programmes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Lecturers",
                table: "Lecturers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Faculties",
                table: "Faculties");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Departments",
                table: "Departments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Colleges",
                table: "Colleges");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Admins",
                table: "Admins");

            migrationBuilder.RenameTable(
                name: "ProgrammeStreams",
                newName: "ProgrammeStream");

            migrationBuilder.RenameTable(
                name: "Programmes",
                newName: "Programme");

            migrationBuilder.RenameTable(
                name: "Lecturers",
                newName: "Lecturer");

            migrationBuilder.RenameTable(
                name: "Faculties",
                newName: "Faculty");

            migrationBuilder.RenameTable(
                name: "Departments",
                newName: "Department");

            migrationBuilder.RenameTable(
                name: "Colleges",
                newName: "College");

            migrationBuilder.RenameTable(
                name: "Admins",
                newName: "Admin");

            migrationBuilder.RenameIndex(
                name: "IX_ProgrammeStreams_ProgrammeId_DepartmentId_Name",
                table: "ProgrammeStream",
                newName: "IX_ProgrammeStream_ProgrammeId_DepartmentId_Name");

            migrationBuilder.RenameIndex(
                name: "IX_ProgrammeStreams_DepartmentId",
                table: "ProgrammeStream",
                newName: "IX_ProgrammeStream_DepartmentId");

            migrationBuilder.RenameIndex(
                name: "IX_Lecturers_UserId",
                table: "Lecturer",
                newName: "IX_Lecturer_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Lecturers_StaffNumber",
                table: "Lecturer",
                newName: "IX_Lecturer_StaffNumber");

            migrationBuilder.RenameIndex(
                name: "IX_Lecturers_DepartmentId",
                table: "Lecturer",
                newName: "IX_Lecturer_DepartmentId");

            migrationBuilder.RenameIndex(
                name: "IX_Faculties_CollegeId_Name",
                table: "Faculty",
                newName: "IX_Faculty_CollegeId_Name");

            migrationBuilder.RenameIndex(
                name: "IX_Departments_FacultyId_Name",
                table: "Department",
                newName: "IX_Department_FacultyId_Name");

            migrationBuilder.RenameIndex(
                name: "IX_Colleges_Name",
                table: "College",
                newName: "IX_College_Name");

            migrationBuilder.RenameIndex(
                name: "IX_Admins_UserId",
                table: "Admin",
                newName: "IX_Admin_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Admins_FacultyId",
                table: "Admin",
                newName: "IX_Admin_FacultyId");

            migrationBuilder.RenameIndex(
                name: "IX_Admins_CollegeId",
                table: "Admin",
                newName: "IX_Admin_CollegeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProgrammeStream",
                table: "ProgrammeStream",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Programme",
                table: "Programme",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Lecturer",
                table: "Lecturer",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Faculty",
                table: "Faculty",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Department",
                table: "Department",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_College",
                table: "College",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Admin",
                table: "Admin",
                column: "Id");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Visit_SlotMatchesKind",
                table: "Visit",
                sql: "([Kind] = N'Booked' AND [SlotStart] IS NOT NULL) OR ([Kind] = N'WalkIn' AND [SlotStart] IS NULL)");

            migrationBuilder.AddForeignKey(
                name: "FK_Admin_College_CollegeId",
                table: "Admin",
                column: "CollegeId",
                principalTable: "College",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Admin_Faculty_FacultyId",
                table: "Admin",
                column: "FacultyId",
                principalTable: "Faculty",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Admin_User_UserId",
                table: "Admin",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Department_Faculty_FacultyId",
                table: "Department",
                column: "FacultyId",
                principalTable: "Faculty",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Faculty_College_CollegeId",
                table: "Faculty",
                column: "CollegeId",
                principalTable: "College",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Lecturer_Department_DepartmentId",
                table: "Lecturer",
                column: "DepartmentId",
                principalTable: "Department",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Lecturer_User_UserId",
                table: "Lecturer",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OfficeHours_Lecturer_LecturerId",
                table: "OfficeHours",
                column: "LecturerId",
                principalTable: "Lecturer",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProgrammeStream_Department_DepartmentId",
                table: "ProgrammeStream",
                column: "DepartmentId",
                principalTable: "Department",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProgrammeStream_Programme_ProgrammeId",
                table: "ProgrammeStream",
                column: "ProgrammeId",
                principalTable: "Programme",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Session_Lecturer_LecturerId",
                table: "Session",
                column: "LecturerId",
                principalTable: "Lecturer",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Student_ProgrammeStream_ProgrammeStreamId",
                table: "Student",
                column: "ProgrammeStreamId",
                principalTable: "ProgrammeStream",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Admin_College_CollegeId",
                table: "Admin");

            migrationBuilder.DropForeignKey(
                name: "FK_Admin_Faculty_FacultyId",
                table: "Admin");

            migrationBuilder.DropForeignKey(
                name: "FK_Admin_User_UserId",
                table: "Admin");

            migrationBuilder.DropForeignKey(
                name: "FK_Department_Faculty_FacultyId",
                table: "Department");

            migrationBuilder.DropForeignKey(
                name: "FK_Faculty_College_CollegeId",
                table: "Faculty");

            migrationBuilder.DropForeignKey(
                name: "FK_Lecturer_Department_DepartmentId",
                table: "Lecturer");

            migrationBuilder.DropForeignKey(
                name: "FK_Lecturer_User_UserId",
                table: "Lecturer");

            migrationBuilder.DropForeignKey(
                name: "FK_OfficeHours_Lecturer_LecturerId",
                table: "OfficeHours");

            migrationBuilder.DropForeignKey(
                name: "FK_ProgrammeStream_Department_DepartmentId",
                table: "ProgrammeStream");

            migrationBuilder.DropForeignKey(
                name: "FK_ProgrammeStream_Programme_ProgrammeId",
                table: "ProgrammeStream");

            migrationBuilder.DropForeignKey(
                name: "FK_Session_Lecturer_LecturerId",
                table: "Session");

            migrationBuilder.DropForeignKey(
                name: "FK_Student_ProgrammeStream_ProgrammeStreamId",
                table: "Student");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Visit_SlotMatchesKind",
                table: "Visit");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProgrammeStream",
                table: "ProgrammeStream");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Programme",
                table: "Programme");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Lecturer",
                table: "Lecturer");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Faculty",
                table: "Faculty");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Department",
                table: "Department");

            migrationBuilder.DropPrimaryKey(
                name: "PK_College",
                table: "College");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Admin",
                table: "Admin");

            migrationBuilder.RenameTable(
                name: "ProgrammeStream",
                newName: "ProgrammeStreams");

            migrationBuilder.RenameTable(
                name: "Programme",
                newName: "Programmes");

            migrationBuilder.RenameTable(
                name: "Lecturer",
                newName: "Lecturers");

            migrationBuilder.RenameTable(
                name: "Faculty",
                newName: "Faculties");

            migrationBuilder.RenameTable(
                name: "Department",
                newName: "Departments");

            migrationBuilder.RenameTable(
                name: "College",
                newName: "Colleges");

            migrationBuilder.RenameTable(
                name: "Admin",
                newName: "Admins");

            migrationBuilder.RenameIndex(
                name: "IX_ProgrammeStream_ProgrammeId_DepartmentId_Name",
                table: "ProgrammeStreams",
                newName: "IX_ProgrammeStreams_ProgrammeId_DepartmentId_Name");

            migrationBuilder.RenameIndex(
                name: "IX_ProgrammeStream_DepartmentId",
                table: "ProgrammeStreams",
                newName: "IX_ProgrammeStreams_DepartmentId");

            migrationBuilder.RenameIndex(
                name: "IX_Lecturer_UserId",
                table: "Lecturers",
                newName: "IX_Lecturers_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Lecturer_StaffNumber",
                table: "Lecturers",
                newName: "IX_Lecturers_StaffNumber");

            migrationBuilder.RenameIndex(
                name: "IX_Lecturer_DepartmentId",
                table: "Lecturers",
                newName: "IX_Lecturers_DepartmentId");

            migrationBuilder.RenameIndex(
                name: "IX_Faculty_CollegeId_Name",
                table: "Faculties",
                newName: "IX_Faculties_CollegeId_Name");

            migrationBuilder.RenameIndex(
                name: "IX_Department_FacultyId_Name",
                table: "Departments",
                newName: "IX_Departments_FacultyId_Name");

            migrationBuilder.RenameIndex(
                name: "IX_College_Name",
                table: "Colleges",
                newName: "IX_Colleges_Name");

            migrationBuilder.RenameIndex(
                name: "IX_Admin_UserId",
                table: "Admins",
                newName: "IX_Admins_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Admin_FacultyId",
                table: "Admins",
                newName: "IX_Admins_FacultyId");

            migrationBuilder.RenameIndex(
                name: "IX_Admin_CollegeId",
                table: "Admins",
                newName: "IX_Admins_CollegeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProgrammeStreams",
                table: "ProgrammeStreams",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Programmes",
                table: "Programmes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Lecturers",
                table: "Lecturers",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Faculties",
                table: "Faculties",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Departments",
                table: "Departments",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Colleges",
                table: "Colleges",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Admins",
                table: "Admins",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Visit_OnePerSlot",
                table: "Visit",
                columns: new[] { "SessionId", "SlotStart" },
                unique: true,
                filter: "[SlotStart] IS NOT NULL AND [Status] <> N'Cancelled'");

            migrationBuilder.AddForeignKey(
                name: "FK_Admins_Colleges_CollegeId",
                table: "Admins",
                column: "CollegeId",
                principalTable: "Colleges",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Admins_Faculties_FacultyId",
                table: "Admins",
                column: "FacultyId",
                principalTable: "Faculties",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Admins_User_UserId",
                table: "Admins",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Departments_Faculties_FacultyId",
                table: "Departments",
                column: "FacultyId",
                principalTable: "Faculties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Faculties_Colleges_CollegeId",
                table: "Faculties",
                column: "CollegeId",
                principalTable: "Colleges",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Lecturers_Departments_DepartmentId",
                table: "Lecturers",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Lecturers_User_UserId",
                table: "Lecturers",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OfficeHours_Lecturers_LecturerId",
                table: "OfficeHours",
                column: "LecturerId",
                principalTable: "Lecturers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProgrammeStreams_Departments_DepartmentId",
                table: "ProgrammeStreams",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProgrammeStreams_Programmes_ProgrammeId",
                table: "ProgrammeStreams",
                column: "ProgrammeId",
                principalTable: "Programmes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Session_Lecturers_LecturerId",
                table: "Session",
                column: "LecturerId",
                principalTable: "Lecturers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Student_ProgrammeStreams_ProgrammeStreamId",
                table: "Student",
                column: "ProgrammeStreamId",
                principalTable: "ProgrammeStreams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
