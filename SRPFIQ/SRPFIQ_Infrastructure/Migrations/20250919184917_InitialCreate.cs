using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SRPFIQ_Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BirthPlaces",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BirthPlaces", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "MaternalExperiencesThemes",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsPrenatal = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaternalExperiencesThemes", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "MedicalTransferReasons",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicalTransferReasons", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "QuestionnaireDataSources",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionnaireDataSources", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Questionnaires",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questionnaires", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "ResourceCategories",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResourceCategories", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "ResourceCities",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResourceCities", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "UserRoles",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false, collation: "Latin1_General_100_CI_AI"),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastLoginDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MustChangePassword = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "QuestionnaireDataSourceOptions",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdQuestionnaireDataSource = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    DisplayText = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionnaireDataSourceOptions", x => x.ID);
                    table.ForeignKey(
                        name: "FK_QuestionnaireDataSourceOptions_QuestionnaireDataSources_IdQuestionnaireDataSource",
                        column: x => x.IdQuestionnaireDataSource,
                        principalTable: "QuestionnaireDataSources",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "QuestionnaireQuestions",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdQuestionnaire = table.Column<int>(type: "int", nullable: false),
                    Order = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ShortTitle = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Instructions = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IdMainDataType = table.Column<int>(type: "int", nullable: false),
                    IdMainDataSource = table.Column<int>(type: "int", nullable: true),
                    IdSubDataType = table.Column<int>(type: "int", nullable: true),
                    IdSubDataSource = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionnaireQuestions", x => x.ID);
                    table.ForeignKey(
                        name: "FK_QuestionnaireQuestions_QuestionnaireDataSources_IdMainDataSource",
                        column: x => x.IdMainDataSource,
                        principalTable: "QuestionnaireDataSources",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_QuestionnaireQuestions_Questionnaires_IdQuestionnaire",
                        column: x => x.IdQuestionnaire,
                        principalTable: "Questionnaires",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Resources",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IdResourceCity = table.Column<int>(type: "int", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BusNearby = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Resources", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Resources_ResourceCities_IdResourceCity",
                        column: x => x.IdResourceCity,
                        principalTable: "ResourceCities",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Request",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FolioNumber = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MedicalCoverage = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ReceivedRequestAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ZipCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    EstimatedDeliveryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NbPregnancy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsMonoparental = table.Column<bool>(type: "bit", nullable: false),
                    SpokenLanguage = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ImmigrationStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NbChilds = table.Column<int>(type: "int", nullable: true),
                    ChildsAge = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IdUserClosedBy = table.Column<int>(type: "int", nullable: true),
                    ClosedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Request", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Request_Users_IdUserClosedBy",
                        column: x => x.IdUserClosedBy,
                        principalTable: "Users",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "UserPermissions",
                columns: table => new
                {
                    IdUser = table.Column<int>(type: "int", nullable: false),
                    IdRole = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserPermissions", x => new { x.IdUser, x.IdRole });
                    table.ForeignKey(
                        name: "FK_UserPermissions_UserRoles_IdRole",
                        column: x => x.IdRole,
                        principalTable: "UserRoles",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_UserPermissions_Users_IdUser",
                        column: x => x.IdUser,
                        principalTable: "Users",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ResourceBuinessHours",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdResource = table.Column<int>(type: "int", nullable: false),
                    DayOfWeek = table.Column<int>(type: "int", nullable: false),
                    OpeningTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    ClosingTime = table.Column<TimeOnly>(type: "time", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResourceBuinessHours", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ResourceBuinessHours_Resources_IdResource",
                        column: x => x.IdResource,
                        principalTable: "Resources",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Resources_ResourceCategories",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdResourceCategory = table.Column<int>(type: "int", nullable: false),
                    IdResource = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Resources_ResourceCategories", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Resources_ResourceCategories_ResourceCategories_IdResourceCategory",
                        column: x => x.IdResourceCategory,
                        principalTable: "ResourceCategories",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Resources_ResourceCategories_Resources_IdResource",
                        column: x => x.IdResource,
                        principalTable: "Resources",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "MaternalExperiences",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdRequest = table.Column<int>(type: "int", nullable: false),
                    BirthDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SizeAtBirthDays = table.Column<int>(type: "int", nullable: true),
                    SizeAtBirthWeeks = table.Column<int>(type: "int", nullable: true),
                    BabyName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    BabyGender = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: true),
                    IdBirthPlace = table.Column<int>(type: "int", nullable: true),
                    BirthPlaceOther = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsNaturalDelivery = table.Column<bool>(type: "bit", nullable: false),
                    HadInductionLabor = table.Column<bool>(type: "bit", nullable: false),
                    HadNaturalReliefs = table.Column<bool>(type: "bit", nullable: false),
                    HadPsychologicalSupport = table.Column<bool>(type: "bit", nullable: false),
                    HadMembranesRupture = table.Column<bool>(type: "bit", nullable: false),
                    HadEpidural = table.Column<bool>(type: "bit", nullable: false),
                    HadOtherAnesthetic = table.Column<bool>(type: "bit", nullable: false),
                    HadEpisiotomy = table.Column<bool>(type: "bit", nullable: false),
                    HadSuctionCupsForceps = table.Column<bool>(type: "bit", nullable: false),
                    HadPlannedCesarean = table.Column<bool>(type: "bit", nullable: false),
                    HadUnplannedCesarean = table.Column<bool>(type: "bit", nullable: false),
                    HadDeceased = table.Column<bool>(type: "bit", nullable: false),
                    HasBeenTransfered = table.Column<bool>(type: "bit", nullable: false),
                    IdMedicalTransferReason = table.Column<int>(type: "int", nullable: true),
                    IsBreastFeedingAtBirth = table.Column<bool>(type: "bit", nullable: false),
                    IsBreastFeedingSixWeeks = table.Column<bool>(type: "bit", nullable: false),
                    BreastFeedingNotes = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaternalExperiences", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MaternalExperiences_BirthPlaces_IdBirthPlace",
                        column: x => x.IdBirthPlace,
                        principalTable: "BirthPlaces",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_MaternalExperiences_MedicalTransferReasons_IdMedicalTransferReason",
                        column: x => x.IdMedicalTransferReason,
                        principalTable: "MedicalTransferReasons",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_MaternalExperiences_Request_IdRequest",
                        column: x => x.IdRequest,
                        principalTable: "Request",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "MedicalNotes",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdRequest = table.Column<int>(type: "int", nullable: false),
                    IdUser = table.Column<int>(type: "int", nullable: false),
                    EventDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicalNotes", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MedicalNotes_Request_IdRequest",
                        column: x => x.IdRequest,
                        principalTable: "Request",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_MedicalNotes_Users_IdUser",
                        column: x => x.IdUser,
                        principalTable: "Users",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Meetings",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdRequest = table.Column<int>(type: "int", nullable: false),
                    IdUser = table.Column<int>(type: "int", nullable: false),
                    MeetingNumber = table.Column<int>(type: "int", nullable: false),
                    EventDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IdMeetingType = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<int>(type: "int", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Action = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Delay = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Meetings", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Meetings_Request_IdRequest",
                        column: x => x.IdRequest,
                        principalTable: "Request",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Meetings_Users_IdUser",
                        column: x => x.IdUser,
                        principalTable: "Users",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "QuestionnaireAnswers",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdQuestionnaire = table.Column<int>(type: "int", nullable: false),
                    IdRequest = table.Column<int>(type: "int", nullable: false),
                    IdUser = table.Column<int>(type: "int", nullable: false),
                    IdStatus = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionnaireAnswers", x => x.ID);
                    table.ForeignKey(
                        name: "FK_QuestionnaireAnswers_Questionnaires_IdQuestionnaire",
                        column: x => x.IdQuestionnaire,
                        principalTable: "Questionnaires",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_QuestionnaireAnswers_Request_IdRequest",
                        column: x => x.IdRequest,
                        principalTable: "Request",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_QuestionnaireAnswers_Users_IdUser",
                        column: x => x.IdUser,
                        principalTable: "Users",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "QuestionnaireAnswersDTO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdQuestionnaire = table.Column<int>(type: "int", nullable: false),
                    IdRequest = table.Column<int>(type: "int", nullable: false),
                    IdUser = table.Column<int>(type: "int", nullable: false),
                    IdStatus = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    QuestionnairesID = table.Column<int>(type: "int", nullable: false),
                    RequestsID = table.Column<int>(type: "int", nullable: false),
                    UsersID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionnaireAnswersDTO", x => x.ID);
                    table.ForeignKey(
                        name: "FK_QuestionnaireAnswersDTO_Questionnaires_QuestionnairesID",
                        column: x => x.QuestionnairesID,
                        principalTable: "Questionnaires",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_QuestionnaireAnswersDTO_Request_RequestsID",
                        column: x => x.RequestsID,
                        principalTable: "Request",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_QuestionnaireAnswersDTO_Users_UsersID",
                        column: x => x.UsersID,
                        principalTable: "Users",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "RequestNote",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdRequest = table.Column<int>(type: "int", nullable: false),
                    IdUser = table.Column<int>(type: "int", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestNote", x => x.ID);
                    table.ForeignKey(
                        name: "FK_RequestNote_Request_IdRequest",
                        column: x => x.IdRequest,
                        principalTable: "Request",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_RequestNote_Users_IdUser",
                        column: x => x.IdUser,
                        principalTable: "Users",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "UserAssignedRequests",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdRequest = table.Column<int>(type: "int", nullable: false),
                    IdUser = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserAssignedRequests", x => x.ID);
                    table.ForeignKey(
                        name: "FK_UserAssignedRequests_Request_IdRequest",
                        column: x => x.IdRequest,
                        principalTable: "Request",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_UserAssignedRequests_Users_IdUser",
                        column: x => x.IdUser,
                        principalTable: "Users",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "MaternalExperiences_MaternalExperiencesThemes",
                columns: table => new
                {
                    IdMaternalExperiences = table.Column<int>(type: "int", nullable: false),
                    IdMaternalExperiencesThemes = table.Column<int>(type: "int", nullable: false),
                    ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaternalExperiences_MaternalExperiencesThemes", x => new { x.IdMaternalExperiences, x.IdMaternalExperiencesThemes });
                    table.ForeignKey(
                        name: "FK_MaternalExperiences_MaternalExperiencesThemes_MaternalExperiencesThemes_IdMaternalExperiencesThemes",
                        column: x => x.IdMaternalExperiencesThemes,
                        principalTable: "MaternalExperiencesThemes",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_MaternalExperiences_MaternalExperiencesThemes_MaternalExperiences_IdMaternalExperiences",
                        column: x => x.IdMaternalExperiences,
                        principalTable: "MaternalExperiences",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "QuestionnaireAnswerResults",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdQuestionnaireAnswer = table.Column<int>(type: "int", nullable: false),
                    IdQuestion = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionnaireAnswerResults", x => x.ID);
                    table.ForeignKey(
                        name: "FK_QuestionnaireAnswerResults_QuestionnaireAnswersDTO_IdQuestionnaireAnswer",
                        column: x => x.IdQuestionnaireAnswer,
                        principalTable: "QuestionnaireAnswersDTO",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_QuestionnaireAnswerResults_QuestionnaireQuestions_IdQuestion",
                        column: x => x.IdQuestion,
                        principalTable: "QuestionnaireQuestions",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.InsertData(
                table: "BirthPlaces",
                columns: new[] { "ID", "Active", "Name" },
                values: new object[,]
                {
                    { 1, true, "CHUL" },
                    { 2, true, "Hôpital St-François " },
                    { 3, true, "CHAU de Lévis " },
                    { 4, true, "M.d.N de la Capitale" },
                    { 5, true, "M.d.N MIMOSA " },
                    { 6, true, "Domicile " },
                    { 7, true, "Autre (Précision dans Notes)" }
                });

            migrationBuilder.InsertData(
                table: "MaternalExperiencesThemes",
                columns: new[] { "ID", "Code", "IsPrenatal", "Name" },
                values: new object[,]
                {
                    { 1, "A1", true, "Grossesse(s) antérieure(s)" },
                    { 2, "B2", true, "Rôle de l'accompagnante" },
                    { 3, "C3", true, "Plan de naissance" },
                    { 4, "D4", true, "Droits des parents" },
                    { 5, "E5", true, "Santé physique et mentale" },
                    { 6, "F6", true, "Situation familiale" },
                    { 7, "G7", true, "Sexualité" },
                    { 8, "H8", true, "Ressources pré et postnatales" },
                    { 9, "I9", true, "Interventions médicales" },
                    { 10, "A1", false, "Bilan" },
                    { 11, "B2", false, "Santé physique et mentale" },
                    { 12, "C3", false, "Situation familiale" },
                    { 13, "D4", false, "Sexualité" },
                    { 14, "E5", false, "Ressources postnatales et références" },
                    { 15, "F6", false, "Interventions médicales" },
                    { 16, "G7", false, "Soins du bébé" },
                    { 17, "H8", false, "Fratrie" },
                    { 18, "I9", false, "Adaptation à la venue de bébé" },
                    { 19, "J10", false, "Allaitement" },
                    { 20, "K11", false, "Lien avec autres intervenants" },
                    { 21, "L12", false, "Deuil" },
                    { 22, "J10", true, "Déclenchement naturel" },
                    { 23, "K11", true, "Gestion de la douleur" },
                    { 24, "L12", true, "AVAC" },
                    { 25, "M13", true, "Césarienne" },
                    { 26, "N14", true, "Soins du bébé" },
                    { 27, "O15", true, "Adaptation à la venue de bébé" },
                    { 28, "P16", true, "Allaitement" },
                    { 29, "Q17", true, "Lien avec autres intervenants" }
                });

            migrationBuilder.InsertData(
                table: "MedicalTransferReasons",
                columns: new[] { "ID", "Code", "Name" },
                values: new object[,]
                {
                    { 1, "A1", "Santé de la mère" },
                    { 2, "B2", "Santé du bébé" },
                    { 3, "C3", "Péridurale" },
                    { 4, "D4", "Césarienne" },
                    { 5, "E5", "Placenta" },
                    { 6, "F6", "Hémorragie" }
                });

            migrationBuilder.InsertData(
                table: "QuestionnaireDataSources",
                columns: new[] { "ID", "Active", "CreatedDate", "Name" },
                values: new object[,]
                {
                    { 1, true, new DateTime(2025, 9, 19, 0, 0, 0, 0, DateTimeKind.Local), "Acquis Dimension" },
                    { 2, true, new DateTime(2025, 9, 19, 0, 0, 0, 0, DateTimeKind.Local), "Besoins Maman Choix" },
                    { 3, true, new DateTime(2025, 9, 19, 0, 0, 0, 0, DateTimeKind.Local), "Besoins Maman Liste" },
                    { 4, true, new DateTime(2025, 9, 19, 0, 0, 0, 0, DateTimeKind.Local), "Thèmes liste" }
                });

            migrationBuilder.InsertData(
                table: "Questionnaires",
                columns: new[] { "ID", "Active", "CreatedDate", "Description", "Name" },
                values: new object[] { 1, true, new DateTime(2025, 9, 19, 0, 0, 0, 0, DateTimeKind.Local), "Reproduction du sondage en ligne", "Évaluation" });

            migrationBuilder.InsertData(
                table: "Request",
                columns: new[] { "ID", "Address", "ChildsAge", "ClosedDate", "CreatedDate", "Email", "EstimatedDeliveryDate", "FolioNumber", "FullName", "IdUserClosedBy", "ImmigrationStatus", "IsMonoparental", "LastModifiedDate", "MedicalCoverage", "NbChilds", "NbPregnancy", "PhoneNumber", "ReceivedRequestAt", "SpokenLanguage", "ZipCode" },
                values: new object[,]
                {
                    { 1, "123 Rue Fictive, Montréal, QC", "4", null, new DateTime(2025, 8, 1, 14, 31, 0, 0, DateTimeKind.Utc), "alice.tremblay@example.com", new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc), "FOL-0001", "Alice Tremblay", null, "Résident permanent", false, new DateTime(2025, 8, 1, 14, 31, 0, 0, DateTimeKind.Utc), "RAMQ", 1, "2", "514-555-0101", new DateTime(2025, 8, 1, 14, 30, 0, 0, DateTimeKind.Utc), "français", "H2X 1A4" },
                    { 2, "456 Avenue Bidon, Laval, QC", "2, 6", null, new DateTime(2025, 8, 12, 13, 6, 0, 0, DateTimeKind.Utc), "bob.lavoie@example.com", new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Utc), "FOL-0002", "Magalie Lavoie", null, "Citoyen canadien", true, new DateTime(2025, 8, 12, 13, 6, 0, 0, DateTimeKind.Utc), "Privée", 2, "1", "418-555-0199", new DateTime(2025, 8, 12, 13, 5, 0, 0, DateTimeKind.Utc), "français, anglais", "H7N 2B1" },
                    { 3, "789 Boulevard Test, Québec, QC", null, null, new DateTime(2025, 8, 20, 9, 46, 0, 0, DateTimeKind.Utc), "chantal.nguyen@example.com", null, "FOL-0003", "Chantal Nguyen", null, "Travailleur temporaire", false, new DateTime(2025, 8, 20, 9, 46, 0, 0, DateTimeKind.Utc), null, null, "1", null, new DateTime(2025, 8, 20, 9, 45, 0, 0, DateTimeKind.Utc), "français", "G1K 3A4" }
                });

            migrationBuilder.InsertData(
                table: "ResourceCategories",
                columns: new[] { "ID", "Active", "CreatedDate", "Name" },
                values: new object[,]
                {
                    { 1, true, new DateTime(2025, 9, 19, 0, 0, 0, 0, DateTimeKind.Local), "Friperie" },
                    { 2, true, new DateTime(2025, 9, 19, 0, 0, 0, 0, DateTimeKind.Local), "Banque alimentaire" },
                    { 3, true, new DateTime(2025, 9, 19, 0, 0, 0, 0, DateTimeKind.Local), "Épicerie communautaire" },
                    { 4, true, new DateTime(2025, 9, 19, 0, 0, 0, 0, DateTimeKind.Local), "Ressourcerie" },
                    { 5, true, new DateTime(2025, 9, 19, 0, 0, 0, 0, DateTimeKind.Local), "Services sociaux" },
                    { 6, true, new DateTime(2025, 9, 19, 0, 0, 0, 0, DateTimeKind.Local), "Magasins d'articles d'occasion" },
                    { 7, true, new DateTime(2025, 9, 19, 0, 0, 0, 0, DateTimeKind.Local), "Magasin de vêtements pour enfants" }
                });

            migrationBuilder.InsertData(
                table: "ResourceCities",
                columns: new[] { "ID", "Active", "CreatedDate", "Name" },
                values: new object[,]
                {
                    { 1, true, new DateTime(2025, 9, 19, 0, 0, 0, 0, DateTimeKind.Local), "Sainte-Foy" },
                    { 2, true, new DateTime(2025, 9, 19, 0, 0, 0, 0, DateTimeKind.Local), "D’Youville" },
                    { 3, true, new DateTime(2025, 9, 19, 0, 0, 0, 0, DateTimeKind.Local), "Limoilou" },
                    { 4, true, new DateTime(2025, 9, 19, 0, 0, 0, 0, DateTimeKind.Local), "Beauport" },
                    { 5, true, new DateTime(2025, 9, 19, 0, 0, 0, 0, DateTimeKind.Local), "Charlesbourg" },
                    { 6, true, new DateTime(2025, 9, 19, 0, 0, 0, 0, DateTimeKind.Local), "St-Roch" },
                    { 7, true, new DateTime(2025, 9, 19, 0, 0, 0, 0, DateTimeKind.Local), "St-Sauveur" },
                    { 8, true, new DateTime(2025, 9, 19, 0, 0, 0, 0, DateTimeKind.Local), "Les Rivières" },
                    { 9, true, new DateTime(2025, 9, 19, 0, 0, 0, 0, DateTimeKind.Local), "Lebourgneuf" },
                    { 10, true, new DateTime(2025, 9, 19, 0, 0, 0, 0, DateTimeKind.Local), "Saint-Sacrement" },
                    { 11, true, new DateTime(2025, 9, 19, 0, 0, 0, 0, DateTimeKind.Local), "Les Saules" },
                    { 12, true, new DateTime(2025, 9, 19, 0, 0, 0, 0, DateTimeKind.Local), "Loretteville" },
                    { 13, true, new DateTime(2025, 9, 19, 0, 0, 0, 0, DateTimeKind.Local), "Val-Bélair" }
                });

            migrationBuilder.InsertData(
                table: "UserRoles",
                columns: new[] { "ID", "Active", "Name" },
                values: new object[,]
                {
                    { 1, true, "Maman-Relais" },
                    { 2, true, "Doulas" },
                    { 3, true, "Gardienne" },
                    { 4, true, "Navigatrice numérique" },
                    { 5, true, "Super Maman-Relais" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "ID", "Active", "FirstName", "LastLoginDate", "LastName", "MustChangePassword", "PasswordHash", "UserName" },
                values: new object[,]
                {
                    { 1, true, "Marie", null, "MacMamaRelais", true, "AQAAAAIAAYagAAAAEPGvFARqxgrA4iVcPgGq5V7matiP9oqG6zE2bWJkHjT14NbdkRXFAlj42RgthLKpiw==", "Maman-Relais@srpfiq.ca" },
                    { 2, true, "Magdalena", null, "Doulasovitch", true, "AQAAAAIAAYagAAAAEPGvFARqxgrA4iVcPgGq5V7matiP9oqG6zE2bWJkHjT14NbdkRXFAlj42RgthLKpiw==", "Doulas@srpfiq.ca" },
                    { 3, true, "Émilie", null, "Gardienolly", true, "AQAAAAIAAYagAAAAEPGvFARqxgrA4iVcPgGq5V7matiP9oqG6zE2bWJkHjT14NbdkRXFAlj42RgthLKpiw==", "Gardienne@srpfiq.ca" },
                    { 4, true, "Amber", null, "Sup Mama", true, "AQAAAAIAAYagAAAAEPGvFARqxgrA4iVcPgGq5V7matiP9oqG6zE2bWJkHjT14NbdkRXFAlj42RgthLKpiw==", "Super-Maman-Relais@srpfiq.ca" }
                });

            migrationBuilder.InsertData(
                table: "QuestionnaireDataSourceOptions",
                columns: new[] { "ID", "Active", "DisplayText", "IdQuestionnaireDataSource" },
                values: new object[,]
                {
                    { 1, true, "Acquis", 1 },
                    { 2, true, "En cours", 1 },
                    { 3, true, "Fragile", 1 },
                    { 4, true, "Poursuivre le support par SRPFIQ", 1 },
                    { 5, true, "Nommé", 2 },
                    { 6, true, "Comblé", 2 },
                    { 7, true, "Isolement", 3 },
                    { 8, true, "Droits", 3 },
                    { 9, true, "Première grossesse", 3 },
                    { 10, true, "Adaptation", 3 },
                    { 11, true, "Ressources « Accompagnement à la naissance »", 4 },
                    { 12, true, "Droits à l’accouchement", 4 },
                    { 13, true, "Droits de la famille", 4 },
                    { 14, true, "Ressources matérielles", 4 },
                    { 15, true, "Accueil au Québec", 4 },
                    { 16, true, "Organisme « Les relevailles »", 4 },
                    { 17, true, "Clinique spot", 4 },
                    { 18, true, "Soutien administratif", 4 },
                    { 19, true, "Ressources en post-natal", 4 },
                    { 20, true, "Emploi", 4 },
                    { 21, true, "Retour aux études", 4 },
                    { 22, true, "Soutien au papa", 4 },
                    { 23, true, "Sortir de l’isolement", 4 }
                });

            migrationBuilder.InsertData(
                table: "QuestionnaireQuestions",
                columns: new[] { "ID", "Active", "IdMainDataSource", "IdMainDataType", "IdQuestionnaire", "IdSubDataSource", "IdSubDataType", "Instructions", "Name", "Order", "ShortTitle", "Title" },
                values: new object[,]
                {
                    { 1, true, 3, 6, 1, 2, 3, "Sélectionnez les besoins nommés et/ou comblés ", "Besoins Mamans ", 1, "Besoins ", "Besoins de la maman " },
                    { 2, true, null, 7, 1, null, null, "Je connais les limites de mon rôle ", "Besoins Hors Mandat ", 2, "Besoins Hors mandat ", "Besoins de la maman – Hors mandat " },
                    { 3, true, 4, 5, 1, null, null, "Sélectionnez les thèmes ", "Thèmes ", 3, "Thèmes ", "Thèmes abordés " },
                    { 4, true, 1, 2, 1, null, null, "Dimension AVOIR (Ressources, accès aux services et situation personnelle) ", "Immigration ", 4, "Immigration ", "Immigration " },
                    { 5, true, 1, 2, 1, null, null, "Dimension AVOIR (Ressources, accès aux services et situation personnelle) ", "Gestion finance ", 5, "Finance ", "Gestion Finance " },
                    { 6, true, 1, 2, 1, null, null, "Dimension AVOIR (Ressources, accès aux services et situation personnelle) ", "Accès services ", 6, "Accès services ", "Compréhension – Accès aux services " },
                    { 7, true, 1, 2, 1, null, null, "Dimension SAVOIR (Bagages, Connaissances, compétences, conscience critique) ", "Décisions ", 7, "Décisions éclairées ", "Désir de prendre des décisions éclairées " },
                    { 8, true, 1, 2, 1, null, null, "Dimension SAVOIR (Bagages, Connaissances, compétences, conscience critique) ", "Communication ", 8, "Communication ", "Communique des besoins et attentes, donne les limites aux intervenants " },
                    { 9, true, 1, 2, 1, null, null, "Dimension SAVOIR (Bagages, Connaissances, compétences, conscience critique) ", "Savoir ", 9, "Savoir ", "Active son savoir, son bagage à son bénéfice " },
                    { 10, true, 1, 2, 1, null, null, "Dimension POUVOIR (Conscience critique et capacité d’influence collective) ", "Conscience ", 10, "Conscience critique ", "Conscience critique collective " },
                    { 11, true, 1, 2, 1, null, null, "Dimension POUVOIR (Conscience critique et capacité d’influence collective) ", "Influence ", 11, "Influence ", "Prête à avoir une influence – future maman-relais ? " }
                });

            migrationBuilder.InsertData(
                table: "Resources",
                columns: new[] { "ID", "Address", "BusNearby", "IdResourceCity", "Name", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "2120 rue Boivin, Québec, G1V 1N7", "807", 1, "La fripe.com", "(418) 688-5162" },
                    { 2, "745 Av. Honoré-Mercier, Québec, G1R 1H8", "801", 2, "Friperie la commode", "(418) 692-1762" },
                    { 3, "145 Bd Wilfrid-Hamel, Québec, G1L 4H8 ", "802", 3, "Bouchée généreuse", "(418) 648-8588" },
                    { 4, "799 4e avenue, Québec, G1J 5L3 ", "800", 3, "Friperie du pavois", "(418) 522-4341 poste 799" },
                    { 5, "2901 Ch Ste-Foy, Québec, G1V 1W4 ", "800;807", 1, "Comptoir Louise et Frédéric", "(418) 651-3393" },
                    { 6, "3275 Chem. Royal, Québec, G1E 1V8 ", "800", 4, "Ressourcerie Entraide Agapé", "(418) 661-7485" },
                    { 7, "35 rue Vachon, Québec, G1C 2V3 ", "800", 4, "Friperie ressourcerie du Quartier; Le Pivot", "(418) 666-2328" },
                    { 8, "4205 A Rue des Roses, Québec, G1G 1N9 ", "801", 5, "Le comptoir St-Pierre", "(581) 300-4550" },
                    { 9, "2301 1ere avenue, Québec, G1L 3M9 ", "801", 3, "Patro de Roc Amadour Friperie Le Sous-Solde", "(418) 529-4996" },
                    { 10, "155 av. du Sacré-Cœur, Québec, G1N 2W3 ", "802;19", 3, "La boite à fripe", "(418) 529-6889" },
                    { 11, "200 rue Seigneuriale, Québec, G1E 4V6 ", "55", 4, "Comptoir de la Société St-Vincent-de-Paul", "(418) 667-4565" },
                    { 12, "860 rue du Roi, Québec, G1K 2Y2 ", "800", 6, "Ozanam", "(418) 522-0880" },
                    { 13, "915 rue Saint-Vallier E, Québec, G1K 3P9 ", "800", 7, "Comptoir Emmaüs", "(418) 692-0385" },
                    { 14, "815 Bd Wilfrid-Hamel, Québec, G1M 2R6 ", "802", 8, "Armé du salut", "(418) 641-0050 poste 227 pour possibilité vêtement gratuit" },
                    { 15, "5600 boul. des Gradins, Québec, G2J 1R7 ", "802", 9, "Village des valeurs", "(418) 266-0356" },
                    { 16, "810 Rue Saint-Joseph E, Québec, G1K 3C3 ", "800;801", 6, "La friperie du Café-Rencontre", "(418) 266-0261" },
                    { 17, "217 Rue Saint-Joseph E, Québec, G1K 3A8 ", "800;801", 6, "Friperie Babelou", "(418) 523-2145" },
                    { 18, "2364 boulevard Père-Lelièvre, Québec, G1P 2X4 ", "800", 11, "Friperie du père-Lelièvre", "(581) 741-1919" },
                    { 19, "6100 Boul de l’Ormière, Québec, G1P 1K7 ", "804", 11, "Bébé d’famille", "(418) 872-2552" },
                    { 20, "3750 Boulevard Masson, Québec, G1P 1K1 ", "800", 11, "Partage communautaire : Friperie le chiffonnier", "(418) 997-0558" },
                    { 21, "277 rue Racine (Sous-sol), Québec, G2B 1E7 ", "804;70;75;72;84", 12, "Vestiaire Saint-Vincent de Paul de Saint-Ambroise", "(418) 842-1176" },
                    { 22, "3320 route de l’Aéroport, Québec, G3K 1B7 ", "77;84", 13, "Vestiaire Saint-Vincent de Paul de Val-Bélair", "(418) 843-8172" }
                });

            migrationBuilder.InsertData(
                table: "UserAssignedRequests",
                columns: new[] { "ID", "IdRequest", "IdUser" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 1, 2 },
                    { 3, 1, 3 },
                    { 4, 1, 4 }
                });

            migrationBuilder.InsertData(
                table: "UserPermissions",
                columns: new[] { "IdRole", "IdUser" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 2 },
                    { 3, 3 },
                    { 4, 4 }
                });

            migrationBuilder.InsertData(
                table: "ResourceBuinessHours",
                columns: new[] { "ID", "ClosingTime", "DayOfWeek", "IdResource", "OpeningTime" },
                values: new object[,]
                {
                    { 1, new TimeOnly(16, 30, 0), 2, 1, new TimeOnly(11, 0, 0) },
                    { 2, new TimeOnly(16, 30, 0), 3, 1, new TimeOnly(11, 0, 0) },
                    { 3, new TimeOnly(16, 30, 0), 4, 1, new TimeOnly(11, 0, 0) },
                    { 4, new TimeOnly(16, 30, 0), 5, 1, new TimeOnly(11, 0, 0) },
                    { 5, new TimeOnly(16, 30, 0), 6, 1, new TimeOnly(11, 0, 0) },
                    { 6, new TimeOnly(18, 0, 0), 2, 2, new TimeOnly(12, 0, 0) },
                    { 7, new TimeOnly(18, 0, 0), 3, 2, new TimeOnly(12, 0, 0) },
                    { 8, new TimeOnly(18, 0, 0), 4, 2, new TimeOnly(12, 0, 0) },
                    { 9, new TimeOnly(18, 0, 0), 5, 2, new TimeOnly(12, 0, 0) },
                    { 10, new TimeOnly(17, 0, 0), 6, 2, new TimeOnly(11, 0, 0) },
                    { 11, new TimeOnly(16, 0, 0), 1, 3, new TimeOnly(9, 0, 0) },
                    { 12, new TimeOnly(16, 0, 0), 2, 3, new TimeOnly(9, 0, 0) },
                    { 13, new TimeOnly(16, 0, 0), 3, 3, new TimeOnly(9, 0, 0) },
                    { 14, new TimeOnly(15, 0, 0), 4, 3, new TimeOnly(8, 30, 0) },
                    { 15, new TimeOnly(15, 0, 0), 5, 3, new TimeOnly(9, 0, 0) },
                    { 16, new TimeOnly(17, 0, 0), 2, 4, new TimeOnly(10, 0, 0) },
                    { 17, new TimeOnly(17, 0, 0), 3, 4, new TimeOnly(10, 0, 0) },
                    { 18, new TimeOnly(17, 0, 0), 4, 4, new TimeOnly(10, 0, 0) },
                    { 19, new TimeOnly(17, 0, 0), 5, 4, new TimeOnly(10, 0, 0) },
                    { 20, new TimeOnly(17, 0, 0), 6, 4, new TimeOnly(11, 0, 0) },
                    { 21, new TimeOnly(17, 0, 0), 1, 5, new TimeOnly(12, 0, 0) },
                    { 22, new TimeOnly(17, 0, 0), 2, 5, new TimeOnly(12, 0, 0) },
                    { 23, new TimeOnly(17, 0, 0), 3, 5, new TimeOnly(12, 0, 0) },
                    { 24, new TimeOnly(17, 0, 0), 4, 5, new TimeOnly(12, 0, 0) },
                    { 25, new TimeOnly(17, 0, 0), 5, 5, new TimeOnly(12, 0, 0) },
                    { 26, new TimeOnly(17, 0, 0), 1, 6, new TimeOnly(9, 30, 0) },
                    { 27, new TimeOnly(17, 0, 0), 2, 6, new TimeOnly(9, 30, 0) },
                    { 28, new TimeOnly(17, 0, 0), 3, 6, new TimeOnly(9, 30, 0) },
                    { 29, new TimeOnly(17, 0, 0), 4, 6, new TimeOnly(9, 30, 0) },
                    { 30, new TimeOnly(17, 0, 0), 5, 6, new TimeOnly(9, 30, 0) },
                    { 31, new TimeOnly(17, 0, 0), 6, 6, new TimeOnly(9, 30, 0) },
                    { 32, new TimeOnly(17, 0, 0), 2, 7, new TimeOnly(9, 0, 0) },
                    { 33, new TimeOnly(17, 0, 0), 3, 7, new TimeOnly(9, 0, 0) },
                    { 34, new TimeOnly(17, 0, 0), 4, 7, new TimeOnly(9, 0, 0) },
                    { 35, new TimeOnly(17, 0, 0), 5, 7, new TimeOnly(9, 0, 0) },
                    { 36, new TimeOnly(17, 0, 0), 6, 7, new TimeOnly(10, 0, 0) },
                    { 37, new TimeOnly(15, 30, 0), 3, 8, new TimeOnly(13, 0, 0) },
                    { 38, new TimeOnly(20, 0, 0), 3, 8, new TimeOnly(19, 0, 0) },
                    { 39, new TimeOnly(12, 0, 0), 6, 8, new TimeOnly(10, 0, 0) },
                    { 40, new TimeOnly(15, 0, 0), 1, 9, new TimeOnly(9, 0, 0) },
                    { 41, new TimeOnly(15, 0, 0), 3, 9, new TimeOnly(9, 0, 0) },
                    { 42, new TimeOnly(15, 0, 0), 5, 9, new TimeOnly(9, 0, 0) },
                    { 43, new TimeOnly(16, 0, 0), 2, 10, new TimeOnly(10, 0, 0) },
                    { 44, new TimeOnly(16, 0, 0), 3, 10, new TimeOnly(10, 0, 0) },
                    { 45, new TimeOnly(20, 0, 0), 4, 10, new TimeOnly(10, 0, 0) },
                    { 46, new TimeOnly(20, 0, 0), 5, 10, new TimeOnly(13, 0, 0) },
                    { 47, new TimeOnly(16, 0, 0), 6, 10, new TimeOnly(10, 0, 0) },
                    { 48, new TimeOnly(16, 0, 0), 1, 11, new TimeOnly(9, 30, 0) },
                    { 49, new TimeOnly(16, 0, 0), 2, 11, new TimeOnly(9, 30, 0) },
                    { 50, new TimeOnly(16, 0, 0), 3, 11, new TimeOnly(9, 30, 0) },
                    { 51, new TimeOnly(16, 0, 0), 4, 11, new TimeOnly(9, 30, 0) },
                    { 52, new TimeOnly(16, 0, 0), 5, 11, new TimeOnly(9, 30, 0) },
                    { 53, new TimeOnly(16, 0, 0), 6, 11, new TimeOnly(9, 30, 0) },
                    { 54, new TimeOnly(17, 0, 0), 1, 12, new TimeOnly(10, 0, 0) },
                    { 55, new TimeOnly(17, 0, 0), 2, 12, new TimeOnly(10, 0, 0) },
                    { 56, new TimeOnly(17, 0, 0), 3, 12, new TimeOnly(10, 0, 0) },
                    { 57, new TimeOnly(17, 0, 0), 4, 12, new TimeOnly(10, 0, 0) },
                    { 58, new TimeOnly(17, 0, 0), 5, 12, new TimeOnly(10, 0, 0) },
                    { 59, new TimeOnly(17, 0, 0), 1, 13, new TimeOnly(9, 0, 0) },
                    { 60, new TimeOnly(17, 0, 0), 2, 13, new TimeOnly(9, 0, 0) },
                    { 61, new TimeOnly(17, 0, 0), 3, 13, new TimeOnly(9, 0, 0) },
                    { 62, new TimeOnly(19, 0, 0), 4, 13, new TimeOnly(10, 0, 0) },
                    { 63, new TimeOnly(19, 0, 0), 5, 13, new TimeOnly(10, 0, 0) },
                    { 64, new TimeOnly(16, 30, 0), 1, 14, new TimeOnly(9, 0, 0) },
                    { 65, new TimeOnly(16, 30, 0), 2, 14, new TimeOnly(9, 0, 0) },
                    { 66, new TimeOnly(16, 30, 0), 3, 14, new TimeOnly(9, 0, 0) },
                    { 67, new TimeOnly(16, 30, 0), 4, 14, new TimeOnly(9, 0, 0) },
                    { 68, new TimeOnly(16, 30, 0), 5, 14, new TimeOnly(9, 0, 0) },
                    { 69, new TimeOnly(18, 0, 0), 1, 15, new TimeOnly(10, 0, 0) },
                    { 70, new TimeOnly(18, 0, 0), 2, 15, new TimeOnly(10, 0, 0) },
                    { 71, new TimeOnly(18, 0, 0), 3, 15, new TimeOnly(10, 0, 0) },
                    { 72, new TimeOnly(20, 0, 0), 4, 15, new TimeOnly(10, 0, 0) },
                    { 73, new TimeOnly(20, 0, 0), 5, 15, new TimeOnly(10, 0, 0) },
                    { 74, new TimeOnly(17, 0, 0), 6, 15, new TimeOnly(9, 0, 0) },
                    { 75, new TimeOnly(17, 0, 0), 0, 15, new TimeOnly(10, 0, 0) },
                    { 76, new TimeOnly(17, 0, 0), 1, 16, new TimeOnly(10, 0, 0) },
                    { 77, new TimeOnly(17, 0, 0), 2, 16, new TimeOnly(10, 0, 0) },
                    { 78, new TimeOnly(17, 0, 0), 3, 16, new TimeOnly(10, 0, 0) },
                    { 79, new TimeOnly(17, 0, 0), 4, 16, new TimeOnly(10, 0, 0) },
                    { 80, new TimeOnly(17, 0, 0), 5, 16, new TimeOnly(10, 0, 0) },
                    { 81, new TimeOnly(18, 0, 0), 1, 17, new TimeOnly(11, 0, 0) },
                    { 82, new TimeOnly(18, 0, 0), 2, 17, new TimeOnly(11, 0, 0) },
                    { 83, new TimeOnly(18, 0, 0), 3, 17, new TimeOnly(11, 0, 0) },
                    { 84, new TimeOnly(19, 0, 0), 4, 17, new TimeOnly(11, 0, 0) },
                    { 85, new TimeOnly(19, 0, 0), 5, 17, new TimeOnly(11, 0, 0) },
                    { 86, new TimeOnly(18, 0, 0), 6, 17, new TimeOnly(11, 0, 0) },
                    { 87, new TimeOnly(18, 0, 0), 0, 17, new TimeOnly(11, 0, 0) },
                    { 88, new TimeOnly(17, 0, 0), 2, 18, new TimeOnly(10, 0, 0) },
                    { 89, new TimeOnly(17, 0, 0), 3, 18, new TimeOnly(10, 0, 0) },
                    { 90, new TimeOnly(17, 0, 0), 4, 18, new TimeOnly(10, 0, 0) },
                    { 91, new TimeOnly(17, 0, 0), 5, 18, new TimeOnly(10, 0, 0) },
                    { 92, new TimeOnly(15, 0, 0), 6, 18, new TimeOnly(10, 0, 0) },
                    { 93, new TimeOnly(16, 30, 0), 3, 19, new TimeOnly(9, 30, 0) },
                    { 94, new TimeOnly(16, 30, 0), 4, 19, new TimeOnly(9, 30, 0) },
                    { 95, new TimeOnly(16, 30, 0), 5, 19, new TimeOnly(9, 30, 0) },
                    { 96, new TimeOnly(16, 30, 0), 6, 19, new TimeOnly(9, 30, 0) },
                    { 97, new TimeOnly(16, 0, 0), 0, 19, new TimeOnly(12, 0, 0) },
                    { 98, new TimeOnly(16, 0, 0), 4, 20, new TimeOnly(13, 0, 0) },
                    { 99, new TimeOnly(16, 0, 0), 5, 20, new TimeOnly(13, 0, 0) },
                    { 100, new TimeOnly(16, 0, 0), 6, 20, new TimeOnly(13, 0, 0) },
                    { 101, new TimeOnly(15, 0, 0), 4, 21, new TimeOnly(11, 0, 0) },
                    { 102, new TimeOnly(15, 0, 0), 3, 22, new TimeOnly(13, 0, 0) },
                    { 103, new TimeOnly(20, 0, 0), 3, 22, new TimeOnly(18, 0, 0) }
                });

            migrationBuilder.InsertData(
                table: "Resources_ResourceCategories",
                columns: new[] { "ID", "IdResourceCategory", "IdResource" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 1, 2 },
                    { 3, 1, 3 },
                    { 4, 2, 3 },
                    { 5, 3, 3 },
                    { 6, 1, 4 },
                    { 7, 4, 5 },
                    { 8, 1, 6 },
                    { 9, 2, 6 },
                    { 10, 4, 6 },
                    { 11, 1, 7 },
                    { 12, 4, 7 },
                    { 13, 1, 8 },
                    { 14, 4, 8 },
                    { 15, 1, 9 },
                    { 16, 1, 10 },
                    { 17, 4, 11 },
                    { 18, 4, 12 },
                    { 19, 4, 13 },
                    { 20, 5, 14 },
                    { 21, 6, 15 },
                    { 22, 1, 16 },
                    { 23, 1, 17 },
                    { 24, 1, 18 },
                    { 25, 7, 19 },
                    { 26, 1, 20 },
                    { 27, 1, 21 },
                    { 28, 1, 22 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_MaternalExperiences_IdBirthPlace",
                table: "MaternalExperiences",
                column: "IdBirthPlace");

            migrationBuilder.CreateIndex(
                name: "IX_MaternalExperiences_IdMedicalTransferReason",
                table: "MaternalExperiences",
                column: "IdMedicalTransferReason");

            migrationBuilder.CreateIndex(
                name: "IX_MaternalExperiences_IdRequest",
                table: "MaternalExperiences",
                column: "IdRequest");

            migrationBuilder.CreateIndex(
                name: "IX_MaternalExperiences_MaternalExperiencesThemes_IdMaternalExperiencesThemes",
                table: "MaternalExperiences_MaternalExperiencesThemes",
                column: "IdMaternalExperiencesThemes");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalNotes_IdRequest",
                table: "MedicalNotes",
                column: "IdRequest");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalNotes_IdUser",
                table: "MedicalNotes",
                column: "IdUser");

            migrationBuilder.CreateIndex(
                name: "IX_Meetings_IdRequest",
                table: "Meetings",
                column: "IdRequest");

            migrationBuilder.CreateIndex(
                name: "IX_Meetings_IdUser",
                table: "Meetings",
                column: "IdUser");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionnaireAnswerResults_IdQuestion",
                table: "QuestionnaireAnswerResults",
                column: "IdQuestion");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionnaireAnswerResults_IdQuestionnaireAnswer",
                table: "QuestionnaireAnswerResults",
                column: "IdQuestionnaireAnswer");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionnaireAnswers_IdQuestionnaire",
                table: "QuestionnaireAnswers",
                column: "IdQuestionnaire");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionnaireAnswers_IdRequest",
                table: "QuestionnaireAnswers",
                column: "IdRequest");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionnaireAnswers_IdUser",
                table: "QuestionnaireAnswers",
                column: "IdUser");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionnaireAnswersDTO_QuestionnairesID",
                table: "QuestionnaireAnswersDTO",
                column: "QuestionnairesID");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionnaireAnswersDTO_RequestsID",
                table: "QuestionnaireAnswersDTO",
                column: "RequestsID");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionnaireAnswersDTO_UsersID",
                table: "QuestionnaireAnswersDTO",
                column: "UsersID");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionnaireDataSourceOptions_IdQuestionnaireDataSource",
                table: "QuestionnaireDataSourceOptions",
                column: "IdQuestionnaireDataSource");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionnaireQuestions_IdMainDataSource",
                table: "QuestionnaireQuestions",
                column: "IdMainDataSource");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionnaireQuestions_IdQuestionnaire",
                table: "QuestionnaireQuestions",
                column: "IdQuestionnaire");

            migrationBuilder.CreateIndex(
                name: "IX_Request_IdUserClosedBy",
                table: "Request",
                column: "IdUserClosedBy");

            migrationBuilder.CreateIndex(
                name: "IX_RequestNote_IdRequest",
                table: "RequestNote",
                column: "IdRequest");

            migrationBuilder.CreateIndex(
                name: "IX_RequestNote_IdUser",
                table: "RequestNote",
                column: "IdUser");

            migrationBuilder.CreateIndex(
                name: "IX_ResourceBuinessHours_IdResource",
                table: "ResourceBuinessHours",
                column: "IdResource");

            migrationBuilder.CreateIndex(
                name: "IX_ResourceCategories_Name",
                table: "ResourceCategories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ResourceCities_Name",
                table: "ResourceCities",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Resources_BusNearby",
                table: "Resources",
                column: "BusNearby");

            migrationBuilder.CreateIndex(
                name: "IX_Resources_IdResourceCity",
                table: "Resources",
                column: "IdResourceCity");

            migrationBuilder.CreateIndex(
                name: "IX_Resources_ResourceCategories_IdResource",
                table: "Resources_ResourceCategories",
                column: "IdResource");

            migrationBuilder.CreateIndex(
                name: "IX_Resources_ResourceCategories_IdResourceCategory",
                table: "Resources_ResourceCategories",
                column: "IdResourceCategory");

            migrationBuilder.CreateIndex(
                name: "IX_UserAssignedRequests_IdRequest",
                table: "UserAssignedRequests",
                column: "IdRequest");

            migrationBuilder.CreateIndex(
                name: "IX_UserAssignedRequests_IdUser",
                table: "UserAssignedRequests",
                column: "IdUser");

            migrationBuilder.CreateIndex(
                name: "IX_UserPermissions_IdRole",
                table: "UserPermissions",
                column: "IdRole");

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserName",
                table: "Users",
                column: "UserName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MaternalExperiences_MaternalExperiencesThemes");

            migrationBuilder.DropTable(
                name: "MedicalNotes");

            migrationBuilder.DropTable(
                name: "Meetings");

            migrationBuilder.DropTable(
                name: "QuestionnaireAnswerResults");

            migrationBuilder.DropTable(
                name: "QuestionnaireAnswers");

            migrationBuilder.DropTable(
                name: "QuestionnaireDataSourceOptions");

            migrationBuilder.DropTable(
                name: "RequestNote");

            migrationBuilder.DropTable(
                name: "ResourceBuinessHours");

            migrationBuilder.DropTable(
                name: "Resources_ResourceCategories");

            migrationBuilder.DropTable(
                name: "UserAssignedRequests");

            migrationBuilder.DropTable(
                name: "UserPermissions");

            migrationBuilder.DropTable(
                name: "MaternalExperiencesThemes");

            migrationBuilder.DropTable(
                name: "MaternalExperiences");

            migrationBuilder.DropTable(
                name: "QuestionnaireAnswersDTO");

            migrationBuilder.DropTable(
                name: "QuestionnaireQuestions");

            migrationBuilder.DropTable(
                name: "ResourceCategories");

            migrationBuilder.DropTable(
                name: "Resources");

            migrationBuilder.DropTable(
                name: "UserRoles");

            migrationBuilder.DropTable(
                name: "BirthPlaces");

            migrationBuilder.DropTable(
                name: "MedicalTransferReasons");

            migrationBuilder.DropTable(
                name: "Request");

            migrationBuilder.DropTable(
                name: "QuestionnaireDataSources");

            migrationBuilder.DropTable(
                name: "Questionnaires");

            migrationBuilder.DropTable(
                name: "ResourceCities");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
