using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Repository.Migrations
{
    public partial class HubStoreDb : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ActiveIngredientFlagDefs",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    ActiveIngredientFlagDefName = table.Column<string>(maxLength: 50, nullable: false),
                    IsComplex = table.Column<bool>(nullable: true),
                    ValueNum = table.Column<int>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActiveIngredientFlagDefs", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "ActiveIngredients",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    ActiveIngredientName = table.Column<string>(maxLength: 50, nullable: false),
                    ManufactureCompanyName = table.Column<string>(maxLength: 50, nullable: true),
                    ManufactureCompanyAddress = table.Column<string>(maxLength: 150, nullable: true),
                    ManufactureCompanyWebsite = table.Column<string>(maxLength: 50, nullable: true),
                    ManufactureCompanyEmail = table.Column<string>(maxLength: 50, nullable: true),
                    SubstituteActiveIngredient = table.Column<string>(maxLength: 250, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActiveIngredients", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "ApplicationSettingMasters",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    FlagMasterName = table.Column<string>(maxLength: 250, nullable: false),
                    FlagCount = table.Column<int>(nullable: true),
                    OneSelection = table.Column<bool>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationSettingMasters", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "BranchClassifications",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: false),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BranchClassifications", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "BranchTypes",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    Name_Arab = table.Column<string>(nullable: false),
                    Name_Eng = table.Column<string>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BranchTypes", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "CarCostDefs",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(nullable: true),
                    NameEng = table.Column<string>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarCostDefs", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "ClientCategories",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: false),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientCategories", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "ClientClaimContents",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: true),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    DefaultValue = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Order = table.Column<int>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientClaimContents", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "ClientSuspendedDefs",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: false),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientSuspendedDefs", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "ContactPersonTypes",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: true),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactPersonTypes", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "ContractDiscountTypes",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: false),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContractDiscountTypes", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "ContractTypes",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: false),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContractTypes", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "Countries",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    Name_Arab = table.Column<string>(nullable: false),
                    Name_Eng = table.Column<string>(nullable: true),
                    ZipCode = table.Column<string>(nullable: true),
                    ShortEngName = table.Column<string>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Countries", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "CreditPaymentDefs",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    Name_Arab = table.Column<string>(nullable: false),
                    Name_Eng = table.Column<string>(nullable: true),
                    DayMonthStart = table.Column<byte>(nullable: false),
                    DaysCount = table.Column<int>(nullable: false),
                    CreditDowenPayment = table.Column<decimal>(nullable: true),
                    CreditPeriodDays = table.Column<int>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CreditPaymentDefs", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "CriticalLogs",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    LogType = table.Column<string>(maxLength: 50, nullable: true),
                    OperationName = table.Column<string>(maxLength: 100, nullable: true),
                    TableName = table.Column<string>(maxLength: 100, nullable: true),
                    ExceptionMessage = table.Column<string>(nullable: true),
                    InnerExceptionMessage = table.Column<string>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CriticalLogs", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "CRMCallers",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    CallerId = table.Column<string>(nullable: true),
                    TimeStamp = table.Column<DateTime>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CRMCallers", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: false),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "Days",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: false),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Days", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "Dealers",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: false),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dealers", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "DoctorGrades",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: false),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoctorGrades", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "FlagNatures",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    FlagNatureName = table.Column<string>(maxLength: 50, nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FlagNatures", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "FlagTypes",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    FlagTypeName = table.Column<string>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FlagTypes", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "HowToUses",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: false),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HowToUses", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "ImportTypes",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: true),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImportTypes", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "ItemFlagDef",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: false),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemFlagDef", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "ItemTypes",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: true),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemTypes", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "Logs",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    TableName = table.Column<string>(maxLength: 50, nullable: true),
                    OldValue = table.Column<string>(nullable: true),
                    NewValue = table.Column<string>(nullable: true),
                    UserName = table.Column<string>(maxLength: 50, nullable: true),
                    MachineName = table.Column<string>(maxLength: 50, nullable: true),
                    IpAddress = table.Column<string>(maxLength: 50, nullable: true),
                    ReferenceId = table.Column<int>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Logs", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "MainItems",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    MainItemName = table.Column<string>(maxLength: 50, nullable: false),
                    MainItemDescription = table.Column<string>(maxLength: 250, nullable: true),
                    IsParent = table.Column<bool>(nullable: true),
                    ChildMainItemName = table.Column<string>(maxLength: 50, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MainItems", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "MedicineForms",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: false),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicineForms", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "Menus",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    MenuUrl = table.Column<string>(maxLength: 150, nullable: true),
                    MenuName = table.Column<string>(maxLength: 150, nullable: true),
                    MainMenu = table.Column<int>(nullable: true),
                    Section = table.Column<int>(nullable: true),
                    Show = table.Column<bool>(nullable: true),
                    ApplicationId = table.Column<int>(nullable: true),
                    MenuOrder = table.Column<int>(nullable: true),
                    IsFavorite = table.Column<bool>(nullable: false),
                    Icon = table.Column<string>(maxLength: 150, nullable: true),
                    HeaderName = table.Column<string>(maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Menus", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "MessagePortalTypes",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: false),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MessagePortalTypes", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "OrdersStatusDefs",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    StateName = table.Column<string>(maxLength: 150, nullable: true),
                    StateType = table.Column<string>(maxLength: 150, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdersStatusDefs", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "Packages",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: false),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Packages", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "PharmaReplenishmentHeader",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    AvgFromDate = table.Column<DateTime>(type: "Date", nullable: false),
                    AvgToDate = table.Column<DateTime>(type: "Date", nullable: false),
                    RepPeriod = table.Column<int>(nullable: false),
                    IsDeficient = table.Column<bool>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PharmaReplenishmentHeader", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "PosFinTransTypes",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    TransTypeName = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PosFinTransTypes", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "ReceiptTypes",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: false),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReceiptTypes", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "RequestDefs",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    RequestName_Arab = table.Column<string>(nullable: false),
                    RequestName_Eng = table.Column<string>(nullable: true),
                    IsHeader = table.Column<bool>(nullable: false),
                    TableName = table.Column<string>(nullable: true),
                    TypeName = table.Column<string>(nullable: true),
                    DetailIds = table.Column<string>(nullable: true),
                    ApproveDefinitionId = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestDefs", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "ReturnReasons",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 50, nullable: true),
                    NameEng = table.Column<string>(maxLength: 50, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReturnReasons", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "ScientificGroups",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: false),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScientificGroups", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "SectionTypes",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: true),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SectionTypes", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "ShipmentTypes",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: false),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShipmentTypes", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "SocialInsurances",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: false),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SocialInsurances", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "Statuses",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: false),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Statuses", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "SubItems",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    SubItemName = table.Column<string>(maxLength: 100, nullable: false),
                    SubItemDescription = table.Column<string>(maxLength: 100, nullable: true),
                    IsParent = table.Column<bool>(nullable: true),
                    ChildSubItemName = table.Column<string>(maxLength: 50, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubItems", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "SupplierCategories",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    Name_Arab = table.Column<string>(nullable: false),
                    Name_Eng = table.Column<string>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplierCategories", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "SupplierClaimContents",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: true),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    DefaultValue = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Order = table.Column<int>(nullable: false),
                    Account = table.Column<long>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplierClaimContents", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "SupplierClaimDocTypes",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 50, nullable: true),
                    NameEng = table.Column<string>(maxLength: 50, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplierClaimDocTypes", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "SupplyPeriodTypes",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: false),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    Day = table.Column<string>(maxLength: 50, nullable: true),
                    Week = table.Column<string>(maxLength: 50, nullable: true),
                    Month = table.Column<string>(maxLength: 50, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplyPeriodTypes", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "SystemUtilities",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    UtilityText = table.Column<string>(maxLength: 150, nullable: true),
                    UtilityValue = table.Column<string>(maxLength: 250, nullable: true),
                    CompanyName = table.Column<string>(maxLength: 100, nullable: true),
                    CompanyLogo = table.Column<byte[]>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemUtilities", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "TradePolicies",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    Name_Arab = table.Column<string>(nullable: false),
                    Name_Eng = table.Column<string>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TradePolicies", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "TradeTypes",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: false),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TradeTypes", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "TransactionTypes",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: false),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    TableName = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransactionTypes", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "TransferOrderStatuses",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: false),
                    NameEng = table.Column<string>(maxLength: 100, nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransferOrderStatuses", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "Trucks",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 255, nullable: false),
                    NameEng = table.Column<string>(maxLength: 255, nullable: true),
                    CarPlate = table.Column<string>(maxLength: 255, nullable: true),
                    ChassisNo = table.Column<string>(maxLength: 255, nullable: true),
                    EngineNo = table.Column<string>(maxLength: 255, nullable: true),
                    CarModelNo = table.Column<string>(maxLength: 255, nullable: true),
                    RegCardNo = table.Column<string>(maxLength: 255, nullable: true),
                    EndOfRegDate = table.Column<DateTime>(type: "Date", nullable: false),
                    DriverId = table.Column<int>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trucks", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "Vendors",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 200, nullable: false),
                    NameEng = table.Column<string>(maxLength: 200, nullable: true),
                    VendorCode = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vendors", x => x.BaseId);
                });

            migrationBuilder.CreateTable(
                name: "ClientSubCategories",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: false),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    ClientCategoryId = table.Column<int>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientSubCategories", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_ClientSubCategories_ClientCategories_ClientCategoryId",
                        column: x => x.ClientCategoryId,
                        principalTable: "ClientCategories",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Cities",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    Name_Arab = table.Column<string>(nullable: false),
                    Name_Eng = table.Column<string>(nullable: true),
                    CountryId = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cities", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_Cities_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ActiveIngredientFlagDetails",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    ActiveIngredientFlagDefId = table.Column<int>(nullable: false),
                    SubFlagName = table.Column<string>(maxLength: 50, nullable: false),
                    FlagNatureId = table.Column<int>(nullable: false),
                    IsRequired = table.Column<bool>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActiveIngredientFlagDetails", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_ActiveIngredientFlagDetails_ActiveIngredientFlagDefs_ActiveIngredientFlagDefId",
                        column: x => x.ActiveIngredientFlagDefId,
                        principalTable: "ActiveIngredientFlagDefs",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ActiveIngredientFlagDetails_FlagNatures_FlagNatureId",
                        column: x => x.FlagNatureId,
                        principalTable: "FlagNatures",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ItemFlagMasters",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    FlagMasterName = table.Column<string>(maxLength: 250, nullable: false),
                    FlagNatureId = table.Column<int>(nullable: false),
                    FlagCount = table.Column<int>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemFlagMasters", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_ItemFlagMasters_FlagNatures_FlagNatureId",
                        column: x => x.FlagNatureId,
                        principalTable: "FlagNatures",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ApplicationSettingDetails",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    FlagMasterId = table.Column<int>(nullable: false),
                    FlagTypeId = table.Column<int>(nullable: true),
                    FlagDetailName = table.Column<string>(maxLength: 250, nullable: false),
                    IsRequired = table.Column<bool>(nullable: true),
                    FlagValue = table.Column<string>(maxLength: 250, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationSettingDetails", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_ApplicationSettingDetails_ApplicationSettingMasters_FlagMasterId",
                        column: x => x.FlagMasterId,
                        principalTable: "ApplicationSettingMasters",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ApplicationSettingDetails_FlagTypes_FlagTypeId",
                        column: x => x.FlagTypeId,
                        principalTable: "FlagTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MainItemFlagDefs",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    FlagNatureId = table.Column<int>(nullable: false),
                    FlagTypeId = table.Column<int>(nullable: false),
                    MainItemFlagDefName = table.Column<string>(maxLength: 50, nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MainItemFlagDefs", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_MainItemFlagDefs_FlagNatures_FlagNatureId",
                        column: x => x.FlagNatureId,
                        principalTable: "FlagNatures",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_MainItemFlagDefs_FlagTypes_FlagTypeId",
                        column: x => x.FlagTypeId,
                        principalTable: "FlagTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "SectionFlagDef",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    FlagNatureId = table.Column<int>(nullable: false),
                    FlagTypeId = table.Column<int>(nullable: false),
                    SectionFlagDefName = table.Column<string>(maxLength: 50, nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SectionFlagDef", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_SectionFlagDef_FlagNatures_FlagNatureId",
                        column: x => x.FlagNatureId,
                        principalTable: "FlagNatures",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SectionFlagDef_FlagTypes_FlagTypeId",
                        column: x => x.FlagTypeId,
                        principalTable: "FlagTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "SubItemFlagDef",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    FlagNatureId = table.Column<int>(nullable: false),
                    FlagTypeId = table.Column<int>(nullable: false),
                    SubItemFlagDefName = table.Column<string>(maxLength: 50, nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubItemFlagDef", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_SubItemFlagDef_FlagNatures_FlagNatureId",
                        column: x => x.FlagNatureId,
                        principalTable: "FlagNatures",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SubItemFlagDef_FlagTypes_FlagTypeId",
                        column: x => x.FlagTypeId,
                        principalTable: "FlagTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "MessagePortal",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    TextArab = table.Column<string>(maxLength: 500, nullable: false),
                    TextEng = table.Column<string>(maxLength: 500, nullable: true),
                    MessagePortalTypeId = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MessagePortal", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_MessagePortal_MessagePortalTypes_MessagePortalTypeId",
                        column: x => x.MessagePortalTypeId,
                        principalTable: "MessagePortalTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Requests",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    RequestId = table.Column<int>(nullable: false),
                    RequestDefId = table.Column<int>(nullable: false),
                    RequestContent = table.Column<string>(nullable: true),
                    Step = table.Column<int>(nullable: false),
                    Status = table.Column<int>(nullable: false),
                    LastStep = table.Column<int>(nullable: false),
                    LastStatus = table.Column<int>(nullable: false),
                    UserId = table.Column<string>(nullable: true),
                    MasterRequestId = table.Column<int>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Requests", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_Requests_Requests_MasterRequestId",
                        column: x => x.MasterRequestId,
                        principalTable: "Requests",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Requests_RequestDefs_RequestDefId",
                        column: x => x.RequestDefId,
                        principalTable: "RequestDefs",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Sections",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    SectionName = table.Column<string>(maxLength: 50, nullable: false),
                    SectionDescription = table.Column<string>(maxLength: 50, nullable: true),
                    IsParent = table.Column<bool>(nullable: true),
                    ChildSectionName = table.Column<string>(maxLength: 50, nullable: true),
                    SectionTypeId = table.Column<int>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sections", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_Sections_SectionTypes_SectionTypeId",
                        column: x => x.SectionTypeId,
                        principalTable: "SectionTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DataTemps",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    TransactionTypeId = table.Column<int>(nullable: false),
                    UserId = table.Column<string>(maxLength: 50, nullable: true),
                    IsHeader = table.Column<bool>(nullable: false),
                    TempOrder = table.Column<int>(nullable: false),
                    TempContent = table.Column<string>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataTemps", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_DataTemps_TransactionTypes_TransactionTypeId",
                        column: x => x.TransactionTypeId,
                        principalTable: "TransactionTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "DocHeaders",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    TransactionTypeId = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocHeaders", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_DocHeaders_TransactionTypes_TransactionTypeId",
                        column: x => x.TransactionTypeId,
                        principalTable: "TransactionTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "FormsTemps",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    TransactionTypeId = table.Column<int>(nullable: false),
                    UserId = table.Column<string>(nullable: true),
                    HeaderValue = table.Column<string>(nullable: true),
                    DetailValue = table.Column<string>(nullable: true),
                    DetailCount = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormsTemps", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_FormsTemps_TransactionTypes_TransactionTypeId",
                        column: x => x.TransactionTypeId,
                        principalTable: "TransactionTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "PharmacyGlobalTransferHeaders",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    DocDate = table.Column<DateTime>(type: "Date", nullable: false),
                    EntryDate = table.Column<DateTime>(type: "DateTime", nullable: false),
                    Reference = table.Column<string>(maxLength: 50, nullable: true),
                    FromBranchId = table.Column<int>(nullable: false),
                    ToBranchId = table.Column<int>(nullable: false),
                    Closed = table.Column<bool>(nullable: false),
                    JournalId = table.Column<int>(nullable: true),
                    PharmacyTransferOrderHeaderId = table.Column<int>(nullable: true),
                    Remarks = table.Column<string>(maxLength: 250, nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    ShipmentTypeId = table.Column<int>(nullable: false),
                    TransferOrderStatusId = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PharmacyGlobalTransferHeaders", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_PharmacyGlobalTransferHeaders_ShipmentTypes_ShipmentTypeId",
                        column: x => x.ShipmentTypeId,
                        principalTable: "ShipmentTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_PharmacyGlobalTransferHeaders_TransferOrderStatuses_TransferOrderStatusId",
                        column: x => x.TransferOrderStatusId,
                        principalTable: "TransferOrderStatuses",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "TransferOrderHeaders",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    ReceiptTypeId = table.Column<int>(nullable: false),
                    ReceiptId = table.Column<int>(nullable: false),
                    DocDate = table.Column<DateTime>(type: "Date", nullable: false),
                    EntryDate = table.Column<DateTime>(type: "DateTime", nullable: false),
                    Reference = table.Column<string>(maxLength: 50, nullable: true),
                    FromBranchId = table.Column<int>(nullable: false),
                    ToBranchId = table.Column<int>(nullable: false),
                    Closed = table.Column<bool>(nullable: false),
                    Remarks = table.Column<string>(maxLength: 250, nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    ShipmentTypeId = table.Column<int>(nullable: false),
                    TransferOrderStatusId = table.Column<int>(nullable: false),
                    IsPharmacyWritten = table.Column<bool>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransferOrderHeaders", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_TransferOrderHeaders_ReceiptTypes_ReceiptTypeId",
                        column: x => x.ReceiptTypeId,
                        principalTable: "ReceiptTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_TransferOrderHeaders_ShipmentTypes_ShipmentTypeId",
                        column: x => x.ShipmentTypeId,
                        principalTable: "ShipmentTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_TransferOrderHeaders_TransferOrderStatuses_TransferOrderStatusId",
                        column: x => x.TransferOrderStatusId,
                        principalTable: "TransferOrderStatuses",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "CarCosts",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    TruckId = table.Column<int>(nullable: false),
                    CarCostDefId = table.Column<int>(nullable: false),
                    Description = table.Column<string>(maxLength: 300, nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    KmNumber = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    ProcessDate = table.Column<DateTime>(type: "Date", nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarCosts", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_CarCosts_CarCostDefs_CarCostDefId",
                        column: x => x.CarCostDefId,
                        principalTable: "CarCostDefs",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_CarCosts_Trucks_TruckId",
                        column: x => x.TruckId,
                        principalTable: "Trucks",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Companies",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: false),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    Abbreviation = table.Column<string>(nullable: true),
                    Address = table.Column<string>(nullable: true),
                    CountryId = table.Column<int>(nullable: false),
                    CityId = table.Column<int>(nullable: false),
                    TaxReg = table.Column<string>(nullable: true),
                    Logo = table.Column<byte[]>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Companies", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_Companies_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Companies_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Districts",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    Name_Arab = table.Column<string>(nullable: false),
                    Name_Eng = table.Column<string>(nullable: true),
                    CityId = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Districts", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_Districts_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Suppliers",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    Name_Arab = table.Column<string>(nullable: false),
                    Name_Eng = table.Column<string>(nullable: true),
                    CountryId = table.Column<int>(nullable: false),
                    CityId = table.Column<int>(nullable: false),
                    Address = table.Column<string>(nullable: true),
                    PostalCode = table.Column<string>(nullable: true),
                    Phone = table.Column<string>(nullable: true),
                    Fax = table.Column<string>(nullable: true),
                    Website = table.Column<string>(nullable: true),
                    Email = table.Column<string>(nullable: true),
                    CompanyPerson = table.Column<string>(nullable: true),
                    EmployeeId = table.Column<int>(nullable: true),
                    SupplierCategoryId = table.Column<int>(nullable: false),
                    TradePolicyId = table.Column<int>(nullable: true),
                    Blocked = table.Column<bool>(nullable: false),
                    AccountId = table.Column<long>(nullable: true),
                    CommercialReg = table.Column<string>(nullable: true),
                    TaxReg = table.Column<string>(nullable: true),
                    VatIncluded = table.Column<bool>(nullable: true),
                    CreditPaymentDefId = table.Column<int>(nullable: true),
                    InternationalSupplier = table.Column<bool>(nullable: true),
                    Periority = table.Column<int>(nullable: true),
                    SupplyPeriodDays = table.Column<int>(nullable: true),
                    ShipmentTypeId = table.Column<int>(nullable: false),
                    ValueDiscount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MinValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PaymentDiscount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MinPaymentDays = table.Column<int>(nullable: true),
                    DeliveryPeriodDays = table.Column<int>(nullable: true),
                    SupplierCode = table.Column<string>(maxLength: 100, nullable: true),
                    SupplierClaimDay = table.Column<int>(nullable: true),
                    ClaimDaysCount = table.Column<int>(nullable: true),
                    LastClaimDate = table.Column<DateTime>(type: "Date", nullable: true),
                    Target = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PaymentPeriod = table.Column<int>(nullable: true),
                    CompanyBranchName = table.Column<string>(nullable: true),
                    ContactPersonTypeId = table.Column<int>(nullable: false),
                    NoWithholdingTax = table.Column<bool>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Suppliers", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_Suppliers_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Suppliers_ContactPersonTypes_ContactPersonTypeId",
                        column: x => x.ContactPersonTypeId,
                        principalTable: "ContactPersonTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Suppliers_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Suppliers_CreditPaymentDefs_CreditPaymentDefId",
                        column: x => x.CreditPaymentDefId,
                        principalTable: "CreditPaymentDefs",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Suppliers_ShipmentTypes_ShipmentTypeId",
                        column: x => x.ShipmentTypeId,
                        principalTable: "ShipmentTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Suppliers_SupplierCategories_SupplierCategoryId",
                        column: x => x.SupplierCategoryId,
                        principalTable: "SupplierCategories",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Suppliers_TradePolicies_TradePolicyId",
                        column: x => x.TradePolicyId,
                        principalTable: "TradePolicies",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ActiveIngredientFlagTypes",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    ActiveIngredientId = table.Column<int>(nullable: false),
                    FlagNatureId = table.Column<int>(nullable: false),
                    FlagTypeId = table.Column<int>(nullable: false),
                    ActiveIngredientFlagDefId = table.Column<int>(nullable: false),
                    ActiveIngredientFlagDetailId = table.Column<int>(nullable: false),
                    FlagText = table.Column<string>(maxLength: 100, nullable: true),
                    FlagTextValue = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActiveIngredientFlagTypes", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_ActiveIngredientFlagTypes_ActiveIngredientFlagDefs_ActiveIngredientFlagDefId",
                        column: x => x.ActiveIngredientFlagDefId,
                        principalTable: "ActiveIngredientFlagDefs",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ActiveIngredientFlagTypes_ActiveIngredientFlagDetails_ActiveIngredientFlagDetailId",
                        column: x => x.ActiveIngredientFlagDetailId,
                        principalTable: "ActiveIngredientFlagDetails",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ActiveIngredientFlagTypes_ActiveIngredients_ActiveIngredientId",
                        column: x => x.ActiveIngredientId,
                        principalTable: "ActiveIngredients",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ActiveIngredientFlagTypes_FlagNatures_FlagNatureId",
                        column: x => x.FlagNatureId,
                        principalTable: "FlagNatures",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ActiveIngredientFlagTypes_FlagTypes_FlagTypeId",
                        column: x => x.FlagTypeId,
                        principalTable: "FlagTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ItemFlagDetails",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    FlagTypeId = table.Column<int>(nullable: true),
                    ItemFlagMasterId = table.Column<int>(nullable: false),
                    FlagDetailName = table.Column<string>(maxLength: 250, nullable: false),
                    IsRequired = table.Column<bool>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemFlagDetails", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_ItemFlagDetails_FlagTypes_FlagTypeId",
                        column: x => x.FlagTypeId,
                        principalTable: "FlagTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItemFlagDetails_ItemFlagMasters_ItemFlagMasterId",
                        column: x => x.ItemFlagMasterId,
                        principalTable: "ItemFlagMasters",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ApplicationSettingValues",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    FlagDetailId = table.Column<int>(nullable: false),
                    FlagValue = table.Column<string>(maxLength: 250, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationSettingValues", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_ApplicationSettingValues_ApplicationSettingDetails_FlagDetailId",
                        column: x => x.FlagDetailId,
                        principalTable: "ApplicationSettingDetails",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "MainItemFlagDetails",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    FlagNatureId = table.Column<int>(nullable: false),
                    FlagTypeId = table.Column<int>(nullable: false),
                    MainItemFlagDefId = table.Column<int>(nullable: false),
                    MainItemFlagDetailsName = table.Column<string>(nullable: false),
                    FlagTypeCount = table.Column<int>(nullable: true),
                    IsRequired = table.Column<bool>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MainItemFlagDetails", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_MainItemFlagDetails_FlagNatures_FlagNatureId",
                        column: x => x.FlagNatureId,
                        principalTable: "FlagNatures",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_MainItemFlagDetails_FlagTypes_FlagTypeId",
                        column: x => x.FlagTypeId,
                        principalTable: "FlagTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_MainItemFlagDetails_MainItemFlagDefs_MainItemFlagDefId",
                        column: x => x.MainItemFlagDefId,
                        principalTable: "MainItemFlagDefs",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "SectionFlagDetails",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    FlagNatureId = table.Column<int>(nullable: false),
                    FlagTypeId = table.Column<int>(nullable: false),
                    SectionFlagDefId = table.Column<int>(nullable: false),
                    SectionFlagDetailsName = table.Column<string>(nullable: false),
                    FlagTypeCount = table.Column<int>(nullable: true),
                    IsRequired = table.Column<bool>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SectionFlagDetails", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_SectionFlagDetails_FlagNatures_FlagNatureId",
                        column: x => x.FlagNatureId,
                        principalTable: "FlagNatures",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SectionFlagDetails_FlagTypes_FlagTypeId",
                        column: x => x.FlagTypeId,
                        principalTable: "FlagTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SectionFlagDetails_SectionFlagDef_SectionFlagDefId",
                        column: x => x.SectionFlagDefId,
                        principalTable: "SectionFlagDef",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "SubItemFlagDetails",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    FlagNatureId = table.Column<int>(nullable: false),
                    FlagTypeId = table.Column<int>(nullable: false),
                    SubItemFlagDefId = table.Column<int>(nullable: false),
                    SubItemFlagDetailsName = table.Column<string>(nullable: false),
                    FlagTypeCount = table.Column<int>(nullable: true),
                    IsRequired = table.Column<bool>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubItemFlagDetails", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_SubItemFlagDetails_FlagNatures_FlagNatureId",
                        column: x => x.FlagNatureId,
                        principalTable: "FlagNatures",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SubItemFlagDetails_FlagTypes_FlagTypeId",
                        column: x => x.FlagTypeId,
                        principalTable: "FlagTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SubItemFlagDetails_SubItemFlagDef_SubItemFlagDefId",
                        column: x => x.SubItemFlagDefId,
                        principalTable: "SubItemFlagDef",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Items",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: false),
                    NameEng = table.Column<string>(maxLength: 100, nullable: false),
                    ActiveIngredientConcentrate = table.Column<decimal>(type: "decimal(10,5)", nullable: true),
                    SectionId = table.Column<int>(nullable: false),
                    MainItemId = table.Column<int>(nullable: false),
                    SubItemId = table.Column<int>(nullable: false),
                    VendorId = table.Column<int>(nullable: false),
                    Locked = table.Column<bool>(nullable: false),
                    MedicineFormId = table.Column<int>(nullable: false),
                    SellMainPackageId = table.Column<int>(nullable: false),
                    SellSubPackageId = table.Column<int>(nullable: true),
                    SellSubPackageCount = table.Column<int>(nullable: true),
                    BuyMainPackageId = table.Column<int>(nullable: false),
                    BuySubPackageId = table.Column<int>(nullable: true),
                    BuySubPackageCount = table.Column<int>(nullable: true),
                    TotalCost = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    CustomerPrice = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    BasicPrice = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    CostWithoutVat = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    ProfitAmount = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    UnitPrice = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    NoVat = table.Column<bool>(nullable: true),
                    MainDiscount = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    BuyTradeTypeId = table.Column<int>(nullable: true),
                    SellTradeTypeId = table.Column<int>(nullable: true),
                    ScientificGroupId = table.Column<int>(nullable: false),
                    Caution = table.Column<string>(maxLength: 150, nullable: true),
                    StockAccount = table.Column<long>(nullable: true),
                    TradeAccount = table.Column<long>(nullable: true),
                    VatAccount = table.Column<int>(nullable: true),
                    HowToUseId = table.Column<int>(nullable: false),
                    InternalBarCode = table.Column<string>(maxLength: 500, nullable: true),
                    ExternalBarCode = table.Column<string>(maxLength: 500, nullable: true),
                    AskQuantity = table.Column<decimal>(type: "decimal(19,2)", nullable: true),
                    SafeQuantity = table.Column<decimal>(type: "decimal(19,2)", nullable: true),
                    MaxQuantity = table.Column<decimal>(type: "decimal(19,2)", nullable: true),
                    AverageQuantityPeriodDays = table.Column<decimal>(type: "decimal(19,2)", nullable: true),
                    MinQuantity = table.Column<decimal>(type: "decimal(19,2)", nullable: true),
                    CoverageDays = table.Column<decimal>(type: "decimal(19,2)", nullable: true),
                    OrderMinQuantity = table.Column<decimal>(type: "decimal(19,2)", nullable: true),
                    OrderMaxQuantity = table.Column<decimal>(type: "decimal(19,2)", nullable: true),
                    NoReplenishment = table.Column<bool>(nullable: false),
                    ImportTypeId = table.Column<int>(nullable: true),
                    QuotaQuantity = table.Column<int>(nullable: true),
                    PackageCount = table.Column<int>(nullable: true),
                    IsUnderSelling = table.Column<bool>(nullable: false),
                    IsNoStock = table.Column<bool>(nullable: false),
                    IsUnTradable = table.Column<bool>(nullable: false),
                    IsDeficient = table.Column<bool>(nullable: false),
                    IsFridge = table.Column<bool>(nullable: false),
                    IsPos = table.Column<bool>(nullable: false),
                    IsOnline = table.Column<bool>(nullable: false),
                    IsPoints = table.Column<bool>(nullable: false),
                    IsGifts = table.Column<bool>(nullable: false),
                    IsPromoted = table.Column<bool>(nullable: false),
                    IsExpired = table.Column<bool>(nullable: false),
                    IsBatched = table.Column<bool>(nullable: false),
                    OfferStartDate = table.Column<DateTime>(type: "Date", nullable: true),
                    OfferEndDate = table.Column<DateTime>(type: "Date", nullable: true),
                    OfferEndedDate = table.Column<DateTime>(type: "Date", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Items", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_Items_Packages_BuyMainPackageId",
                        column: x => x.BuyMainPackageId,
                        principalTable: "Packages",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Items_Packages_BuySubPackageId",
                        column: x => x.BuySubPackageId,
                        principalTable: "Packages",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Items_TradeTypes_BuyTradeTypeId",
                        column: x => x.BuyTradeTypeId,
                        principalTable: "TradeTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Items_HowToUses_HowToUseId",
                        column: x => x.HowToUseId,
                        principalTable: "HowToUses",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Items_ImportTypes_ImportTypeId",
                        column: x => x.ImportTypeId,
                        principalTable: "ImportTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Items_MainItems_MainItemId",
                        column: x => x.MainItemId,
                        principalTable: "MainItems",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Items_MedicineForms_MedicineFormId",
                        column: x => x.MedicineFormId,
                        principalTable: "MedicineForms",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Items_ScientificGroups_ScientificGroupId",
                        column: x => x.ScientificGroupId,
                        principalTable: "ScientificGroups",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Items_Sections_SectionId",
                        column: x => x.SectionId,
                        principalTable: "Sections",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Items_Packages_SellMainPackageId",
                        column: x => x.SellMainPackageId,
                        principalTable: "Packages",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Items_Packages_SellSubPackageId",
                        column: x => x.SellSubPackageId,
                        principalTable: "Packages",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Items_TradeTypes_SellTradeTypeId",
                        column: x => x.SellTradeTypeId,
                        principalTable: "TradeTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Items_SubItems_SubItemId",
                        column: x => x.SubItemId,
                        principalTable: "SubItems",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Items_Vendors_VendorId",
                        column: x => x.VendorId,
                        principalTable: "Vendors",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "SectionMainItems",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    SectionId = table.Column<int>(nullable: false),
                    MainItemId = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SectionMainItems", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_SectionMainItems_MainItems_MainItemId",
                        column: x => x.MainItemId,
                        principalTable: "MainItems",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SectionMainItems_Sections_SectionId",
                        column: x => x.SectionId,
                        principalTable: "Sections",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "SectionMainSubItems",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    SectionId = table.Column<int>(nullable: false),
                    MainItemId = table.Column<int>(nullable: false),
                    SubItemId = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SectionMainSubItems", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_SectionMainSubItems_MainItems_MainItemId",
                        column: x => x.MainItemId,
                        principalTable: "MainItems",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SectionMainSubItems_Sections_SectionId",
                        column: x => x.SectionId,
                        principalTable: "Sections",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SectionMainSubItems_SubItems_SubItemId",
                        column: x => x.SubItemId,
                        principalTable: "SubItems",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "DocDetails",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    HeaderId = table.Column<int>(nullable: false),
                    Doc = table.Column<byte[]>(nullable: true),
                    FileName = table.Column<string>(maxLength: 500, nullable: true),
                    FileType = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocDetails", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_DocDetails_DocHeaders_HeaderId",
                        column: x => x.HeaderId,
                        principalTable: "DocHeaders",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Branches",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    Name_Arab = table.Column<string>(nullable: false),
                    Name_Eng = table.Column<string>(nullable: true),
                    BranchTypeId = table.Column<int>(nullable: false),
                    CityId = table.Column<int>(nullable: false),
                    DistrictId = table.Column<int>(nullable: false),
                    Address = table.Column<string>(nullable: true),
                    Long = table.Column<string>(nullable: true),
                    Lat = table.Column<string>(nullable: true),
                    Gmap = table.Column<string>(nullable: true),
                    Phone = table.Column<string>(nullable: true),
                    Email = table.Column<string>(nullable: true),
                    NoReplenishment = table.Column<bool>(nullable: false),
                    DeliveryHour = table.Column<int>(nullable: true),
                    AccountId = table.Column<int>(nullable: true),
                    License = table.Column<string>(maxLength: 100, nullable: true),
                    Expire = table.Column<bool>(nullable: false),
                    BranchClassificationId = table.Column<int>(nullable: true),
                    MainBranchId = table.Column<int>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Branches", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_Branches_BranchClassifications_BranchClassificationId",
                        column: x => x.BranchClassificationId,
                        principalTable: "BranchClassifications",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Branches_BranchTypes_BranchTypeId",
                        column: x => x.BranchTypeId,
                        principalTable: "BranchTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Branches_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Branches_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "DistrictTrucks",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    DistrictId = table.Column<int>(nullable: false),
                    TruckId = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DistrictTrucks", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_DistrictTrucks_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_DistrictTrucks_Trucks_TruckId",
                        column: x => x.TruckId,
                        principalTable: "Trucks",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "TrafficLines",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: false),
                    DistrictId = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrafficLines", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_TrafficLines_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "SupplierClaimHeaders",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    SupplierId = table.Column<int>(nullable: false),
                    DocDate = table.Column<DateTime>(type: "Date", nullable: false),
                    Remarks = table.Column<string>(maxLength: 250, nullable: true),
                    EntryDate = table.Column<DateTime>(nullable: false),
                    InvoiceTotal = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    ReturnTotal = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    DeductionTotal = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    TotalAfterDeduction = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    IsClosed = table.Column<bool>(nullable: true),
                    ReturnStockTotal = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    JournalIdOut = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplierClaimHeaders", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_SupplierClaimHeaders_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "SupplierContractInfos",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    SupplierId = table.Column<int>(nullable: false),
                    Name_Arab = table.Column<string>(nullable: false),
                    Phone = table.Column<string>(nullable: true),
                    Fax = table.Column<string>(nullable: true),
                    Email = table.Column<string>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplierContractInfos", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_SupplierContractInfos_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "SupplierInvoiceDiscounts",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    SupplierId = table.Column<int>(nullable: false),
                    Percent = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    MinValue = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplierInvoiceDiscounts", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_SupplierInvoiceDiscounts_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "MainItemFlagTypes",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    MainItemId = table.Column<int>(nullable: false),
                    FlagNatureId = table.Column<int>(nullable: false),
                    FlagTypeId = table.Column<int>(nullable: false),
                    MainItemFlagDefId = table.Column<int>(nullable: false),
                    MainItemFlagDetailId = table.Column<int>(nullable: false),
                    FlagText = table.Column<string>(maxLength: 100, nullable: true),
                    FlagTextValue = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MainItemFlagTypes", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_MainItemFlagTypes_FlagNatures_FlagNatureId",
                        column: x => x.FlagNatureId,
                        principalTable: "FlagNatures",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_MainItemFlagTypes_FlagTypes_FlagTypeId",
                        column: x => x.FlagTypeId,
                        principalTable: "FlagTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_MainItemFlagTypes_MainItemFlagDefs_MainItemFlagDefId",
                        column: x => x.MainItemFlagDefId,
                        principalTable: "MainItemFlagDefs",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_MainItemFlagTypes_MainItemFlagDetails_MainItemFlagDetailId",
                        column: x => x.MainItemFlagDetailId,
                        principalTable: "MainItemFlagDetails",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_MainItemFlagTypes_MainItems_MainItemId",
                        column: x => x.MainItemId,
                        principalTable: "MainItems",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "SectionFlagTypes",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    SectionId = table.Column<int>(nullable: false),
                    FlagNatureId = table.Column<int>(nullable: false),
                    FlagTypeId = table.Column<int>(nullable: false),
                    SectionFlagDefId = table.Column<int>(nullable: false),
                    SectionFlagDetailId = table.Column<int>(nullable: false),
                    FlagText = table.Column<string>(maxLength: 100, nullable: true),
                    FlagTextValue = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SectionFlagTypes", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_SectionFlagTypes_FlagNatures_FlagNatureId",
                        column: x => x.FlagNatureId,
                        principalTable: "FlagNatures",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SectionFlagTypes_FlagTypes_FlagTypeId",
                        column: x => x.FlagTypeId,
                        principalTable: "FlagTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SectionFlagTypes_SectionFlagDef_SectionFlagDefId",
                        column: x => x.SectionFlagDefId,
                        principalTable: "SectionFlagDef",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SectionFlagTypes_SectionFlagDetails_SectionFlagDetailId",
                        column: x => x.SectionFlagDetailId,
                        principalTable: "SectionFlagDetails",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SectionFlagTypes_Sections_SectionId",
                        column: x => x.SectionId,
                        principalTable: "Sections",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "SubItemFlagTypes",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    SubItemId = table.Column<int>(nullable: false),
                    FlagNatureId = table.Column<int>(nullable: false),
                    FlagTypeId = table.Column<int>(nullable: false),
                    SubItemFlagDefId = table.Column<int>(nullable: false),
                    SubItemFlagDetailId = table.Column<int>(nullable: false),
                    FlagText = table.Column<string>(maxLength: 100, nullable: true),
                    FlagTextValue = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubItemFlagTypes", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_SubItemFlagTypes_FlagNatures_FlagNatureId",
                        column: x => x.FlagNatureId,
                        principalTable: "FlagNatures",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SubItemFlagTypes_FlagTypes_FlagTypeId",
                        column: x => x.FlagTypeId,
                        principalTable: "FlagTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SubItemFlagTypes_SubItemFlagDef_SubItemFlagDefId",
                        column: x => x.SubItemFlagDefId,
                        principalTable: "SubItemFlagDef",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SubItemFlagTypes_SubItemFlagDetails_SubItemFlagDetailId",
                        column: x => x.SubItemFlagDetailId,
                        principalTable: "SubItemFlagDetails",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SubItemFlagTypes_SubItems_SubItemId",
                        column: x => x.SubItemId,
                        principalTable: "SubItems",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ItemActiveingreds",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    ItemId = table.Column<int>(nullable: false),
                    ActiveIngId = table.Column<int>(nullable: false),
                    ActiveIngredientConcentrate = table.Column<string>(maxLength: 50, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemActiveingreds", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_ItemActiveingreds_ActiveIngredients_ActiveIngId",
                        column: x => x.ActiveIngId,
                        principalTable: "ActiveIngredients",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ItemActiveingreds_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ItemDiscounts",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    TradeTypeId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: false),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    IsPercent = table.Column<bool>(nullable: false),
                    Value = table.Column<decimal>(nullable: false),
                    MinValue = table.Column<decimal>(nullable: false),
                    MaxValue = table.Column<decimal>(nullable: false),
                    ItemId = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemDiscounts", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_ItemDiscounts_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ItemDiscounts_TradeTypes_TradeTypeId",
                        column: x => x.TradeTypeId,
                        principalTable: "TradeTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ItemFlag",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    ItemId = table.Column<int>(nullable: false),
                    FlagId = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemFlag", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_ItemFlag_ItemFlagDef_FlagId",
                        column: x => x.FlagId,
                        principalTable: "ItemFlagDef",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ItemFlag_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ItemFlagValues",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    ItemFlagDetailId = table.Column<int>(nullable: false),
                    ItemId = table.Column<int>(nullable: false),
                    FlagValue = table.Column<string>(maxLength: 250, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemFlagValues", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_ItemFlagValues_ItemFlagDetails_ItemFlagDetailId",
                        column: x => x.ItemFlagDetailId,
                        principalTable: "ItemFlagDetails",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ItemFlagValues_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ItemPriceHistories",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    ItemId = table.Column<int>(nullable: false),
                    PriceDate = table.Column<DateTime>(type: "Date", nullable: false),
                    OldPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NewPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemPriceHistories", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_ItemPriceHistories_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ItemsStockAreas",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    ItemId = table.Column<int>(nullable: false),
                    StockAreaId = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemsStockAreas", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_ItemsStockAreas_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ItemsStockAreas_ItemsStockAreas_StockAreaId",
                        column: x => x.StockAreaId,
                        principalTable: "ItemsStockAreas",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "PharmacyGlobalTransferOrderDetails",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    PharmacyGlobalTransferHeaderId = table.Column<int>(nullable: false),
                    Serial = table.Column<int>(nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    InQuantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OutQuantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RemarksArab = table.Column<string>(maxLength: 300, nullable: true),
                    RemarksEng = table.Column<string>(maxLength: 300, nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CostPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ItemId = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PharmacyGlobalTransferOrderDetails", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_PharmacyGlobalTransferOrderDetails_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_PharmacyGlobalTransferOrderDetails_PharmacyGlobalTransferHeaders_PharmacyGlobalTransferHeaderId",
                        column: x => x.PharmacyGlobalTransferHeaderId,
                        principalTable: "PharmacyGlobalTransferHeaders",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "SellOrderBonusLevels",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    ItemId = table.Column<int>(nullable: false),
                    FromDate = table.Column<DateTime>(type: "DateTime", nullable: false),
                    ToDate = table.Column<DateTime>(type: "DateTime", nullable: false),
                    Quantity = table.Column<int>(nullable: false),
                    BonusQuantity = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SellOrderBonusLevels", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_SellOrderBonusLevels_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "SupplierItemDiscounts",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    SupplierId = table.Column<int>(nullable: false),
                    ItemId = table.Column<int>(nullable: false),
                    PackageId = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplierItemDiscounts", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_SupplierItemDiscounts_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SupplierItemDiscounts_Packages_PackageId",
                        column: x => x.PackageId,
                        principalTable: "Packages",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SupplierItemDiscounts_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "SupplierItemPrices",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    SupplierId = table.Column<int>(nullable: false),
                    ItemId = table.Column<int>(nullable: false),
                    MinQuantity = table.Column<int>(nullable: true),
                    MainDiscount = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    QuantityDiscount = table.Column<int>(nullable: true),
                    AddedDiscount = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    SupplierPrice = table.Column<bool>(nullable: true),
                    Price = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    VatIncluded = table.Column<bool>(nullable: true),
                    StartDate = table.Column<DateTime>(type: "Date", nullable: false),
                    EndDate = table.Column<DateTime>(type: "Date", nullable: true),
                    SupplierItemId = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplierItemPrices", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_SupplierItemPrices_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SupplierItemPrices_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "SupplierItems",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    SupplierId = table.Column<int>(nullable: false),
                    ItemId = table.Column<int>(nullable: false),
                    SupplyPeriodTypeId = table.Column<int>(nullable: false),
                    SupplyPeriod = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplierItems", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_SupplierItems_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SupplierItems_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SupplierItems_SupplyPeriodTypes_SupplyPeriodTypeId",
                        column: x => x.SupplyPeriodTypeId,
                        principalTable: "SupplyPeriodTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "TransferOrderDetails",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    TransferOrderId = table.Column<int>(nullable: false),
                    Serial = table.Column<int>(nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    InQuantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OutQuantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RemarksArab = table.Column<string>(maxLength: 300, nullable: true),
                    RemarksEng = table.Column<string>(maxLength: 300, nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CostPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ItemId = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransferOrderDetails", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_TransferOrderDetails_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_TransferOrderDetails_TransferOrderHeaders_TransferOrderId",
                        column: x => x.TransferOrderId,
                        principalTable: "TransferOrderHeaders",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "BranchContractInfos",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    BranchId = table.Column<int>(nullable: false),
                    Name_Arab = table.Column<string>(nullable: false),
                    Phone = table.Column<string>(nullable: true),
                    Fax = table.Column<string>(nullable: true),
                    Email = table.Column<string>(nullable: true),
                    EmployeeId = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BranchContractInfos", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_BranchContractInfos_Branches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branches",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "BranchStock",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: false),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    BranchId = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BranchStock", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_BranchStock_Branches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branches",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ItemCosts",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    BranchId = table.Column<int>(nullable: false),
                    ItemId = table.Column<int>(nullable: false),
                    CostValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemCosts", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_ItemCosts_Branches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branches",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ItemCosts_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ItemCurrentBalances",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    BalanceQuantity = table.Column<int>(nullable: false),
                    BranchId = table.Column<int>(nullable: false),
                    ItemId = table.Column<int>(nullable: false),
                    ExpireDate = table.Column<DateTime>(type: "Date", nullable: true),
                    PackageId = table.Column<int>(nullable: false),
                    ConsumerPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BatchNumber = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemCurrentBalances", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_ItemCurrentBalances_Branches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branches",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ItemCurrentBalances_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ItemCurrentBalances_Packages_PackageId",
                        column: x => x.PackageId,
                        principalTable: "Packages",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ItemOpenBalances",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    OpenQuantity = table.Column<int>(nullable: false),
                    BalanceQuantity = table.Column<int>(nullable: false),
                    CostPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PackageId = table.Column<int>(nullable: false),
                    StockDate = table.Column<DateTime>(type: "Date", nullable: false),
                    BranchId = table.Column<int>(nullable: false),
                    ItemId = table.Column<int>(nullable: false),
                    ExpireDate = table.Column<DateTime>(type: "Date", nullable: true),
                    ConsumerPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BatchNumber = table.Column<string>(maxLength: 100, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemOpenBalances", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_ItemOpenBalances_Branches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branches",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ItemOpenBalances_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ItemOpenBalances_Packages_PackageId",
                        column: x => x.PackageId,
                        principalTable: "Packages",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "PosFinTransactions",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    ShiftId = table.Column<int>(nullable: false),
                    ShiftDate = table.Column<DateTime>(type: "Date", nullable: false),
                    PosTransTypeId = table.Column<int>(nullable: false),
                    SectionId = table.Column<int>(nullable: true),
                    TransValue = table.Column<decimal>(nullable: false),
                    ClientId = table.Column<int>(nullable: true),
                    BranchId = table.Column<int>(nullable: false),
                    JournalId = table.Column<int>(nullable: true),
                    JournalEntryDate = table.Column<DateTime>(nullable: true),
                    IsReturn = table.Column<bool>(nullable: false),
                    ErrorMessage = table.Column<string>(maxLength: 250, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PosFinTransactions", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_PosFinTransactions_Branches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branches",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_PosFinTransactions_PosFinTransTypes_PosTransTypeId",
                        column: x => x.PosTransTypeId,
                        principalTable: "PosFinTransTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "PosStockIns",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    StockInHeaderId = table.Column<int>(nullable: false),
                    DocDate = table.Column<DateTime>(type: "Date", nullable: false),
                    SectionTypeId = table.Column<int>(nullable: true),
                    TransValue = table.Column<decimal>(nullable: false),
                    BranchId = table.Column<int>(nullable: false),
                    FromBranchId = table.Column<int>(nullable: false),
                    JournalId = table.Column<int>(nullable: true),
                    JournalEntryDate = table.Column<DateTime>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PosStockIns", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_PosStockIns_Branches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branches",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_PosStockIns_Branches_FromBranchId",
                        column: x => x.FromBranchId,
                        principalTable: "Branches",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_PosStockIns_SectionTypes_SectionTypeId",
                        column: x => x.SectionTypeId,
                        principalTable: "SectionTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Clients",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: false),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    CityId = table.Column<int>(nullable: false),
                    DistrictId = table.Column<int>(nullable: false),
                    AddressArab = table.Column<string>(maxLength: 100, nullable: true),
                    AddressEng = table.Column<string>(maxLength: 100, nullable: true),
                    Phone = table.Column<string>(maxLength: 50, nullable: true),
                    Fax = table.Column<string>(maxLength: 50, nullable: true),
                    Email = table.Column<string>(maxLength: 50, nullable: true),
                    DealerId = table.Column<int>(nullable: true),
                    ClientCategoryId = table.Column<int>(nullable: false),
                    ContractTypeId = table.Column<int>(nullable: true),
                    ContractStartDate = table.Column<DateTime>(type: "Date", nullable: false),
                    ContractEndDate = table.Column<DateTime>(type: "Date", nullable: true),
                    CreditLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreditDays = table.Column<int>(nullable: true),
                    MaxDepositValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SalesPerson = table.Column<string>(maxLength: 50, nullable: true),
                    EmployeeId = table.Column<int>(nullable: true),
                    AccountId = table.Column<long>(nullable: false),
                    VatAccount = table.Column<long>(nullable: false),
                    Suspended = table.Column<int>(nullable: true),
                    DiscountPercentNational = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DiscountPercentExported = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ClientTarget = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PaidPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MaxDiscountValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ContractDiscountType = table.Column<int>(nullable: true),
                    VatIncluded = table.Column<bool>(nullable: false),
                    LicenseNumber = table.Column<int>(nullable: true),
                    LicenseDate = table.Column<DateTime>(type: "Date", nullable: true),
                    DoctorName = table.Column<string>(nullable: true),
                    ClientSubCategoryId = table.Column<int>(nullable: true),
                    TrafficLineId = table.Column<int>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clients", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_Clients_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Clients_ClientCategories_ClientCategoryId",
                        column: x => x.ClientCategoryId,
                        principalTable: "ClientCategories",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Clients_ClientSubCategories_ClientSubCategoryId",
                        column: x => x.ClientSubCategoryId,
                        principalTable: "ClientSubCategories",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Clients_ContractDiscountTypes_ContractDiscountType",
                        column: x => x.ContractDiscountType,
                        principalTable: "ContractDiscountTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Clients_ContractTypes_ContractTypeId",
                        column: x => x.ContractTypeId,
                        principalTable: "ContractTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Clients_Dealers_DealerId",
                        column: x => x.DealerId,
                        principalTable: "Dealers",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Clients_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Clients_ClientSuspendedDefs_Suspended",
                        column: x => x.Suspended,
                        principalTable: "ClientSuspendedDefs",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Clients_TrafficLines_TrafficLineId",
                        column: x => x.TrafficLineId,
                        principalTable: "TrafficLines",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DistributionCycles",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    FromTime = table.Column<DateTime>(nullable: false),
                    ToTime = table.Column<DateTime>(nullable: false),
                    TrafficLineId = table.Column<int>(nullable: false),
                    TruckId = table.Column<int>(nullable: false),
                    DriverId = table.Column<int>(nullable: true),
                    DayId = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DistributionCycles", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_DistributionCycles_Days_DayId",
                        column: x => x.DayId,
                        principalTable: "Days",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_DistributionCycles_TrafficLines_TrafficLineId",
                        column: x => x.TrafficLineId,
                        principalTable: "TrafficLines",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_DistributionCycles_Trucks_TruckId",
                        column: x => x.TruckId,
                        principalTable: "Trucks",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseOrderHeaders",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    ReceiptTypeId = table.Column<int>(nullable: false),
                    ReceiptId = table.Column<int>(nullable: false),
                    DocDate = table.Column<DateTime>(type: "Date", nullable: false),
                    EntryDate = table.Column<DateTime>(type: "DateTime", nullable: false),
                    SupplierId = table.Column<int>(nullable: false),
                    Reference = table.Column<string>(maxLength: 50, nullable: true),
                    SupplierDelegate = table.Column<string>(maxLength: 100, nullable: true),
                    InvoiceId = table.Column<long>(nullable: true),
                    StatusId = table.Column<int>(nullable: false),
                    TotalValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    VatPercent = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    VatValue = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    CreditPayment = table.Column<bool>(nullable: false),
                    DueDate = table.Column<DateTime>(type: "Date", nullable: true),
                    PaymentPeriodDays = table.Column<int>(nullable: true),
                    BranchId = table.Column<int>(nullable: false),
                    BranchStockId = table.Column<int>(nullable: true),
                    ShipmentTypeId = table.Column<int>(nullable: true),
                    DeliveryDate = table.Column<DateTime>(type: "Date", nullable: false),
                    CustomerId = table.Column<int>(nullable: true),
                    Closed = table.Column<bool>(nullable: true),
                    RemarksArab = table.Column<string>(maxLength: 300, nullable: true),
                    RemarksEng = table.Column<string>(maxLength: 300, nullable: true),
                    TotalDiscount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalAddedDiscount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NetValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    JournalIdOut = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseOrderHeaders", x => x.BaseId);
                    table.UniqueConstraint("IX_PurchaseOrderHeader", x => new { x.ReceiptId, x.ReceiptTypeId });
                    table.ForeignKey(
                        name: "FK_PurchaseOrderHeaders_Branches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branches",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderHeaders_BranchStock_BranchStockId",
                        column: x => x.BranchStockId,
                        principalTable: "BranchStock",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderHeaders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderHeaders_ReceiptTypes_ReceiptTypeId",
                        column: x => x.ReceiptTypeId,
                        principalTable: "ReceiptTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderHeaders_ShipmentTypes_ShipmentTypeId",
                        column: x => x.ShipmentTypeId,
                        principalTable: "ShipmentTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderHeaders_Statuses_StatusId",
                        column: x => x.StatusId,
                        principalTable: "Statuses",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderHeaders_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseOrderHeadersB",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    DocDate = table.Column<DateTime>(type: "Date", nullable: false),
                    EntryDate = table.Column<DateTime>(type: "DateTime", nullable: false),
                    SupplierId = table.Column<int>(nullable: false),
                    OrderNo = table.Column<int>(nullable: false),
                    InvoiceId = table.Column<long>(nullable: true),
                    StatusId = table.Column<int>(nullable: false),
                    TotalValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    VatPercent = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    VatValue = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    NetAfterTax = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    CreditPayment = table.Column<bool>(nullable: false),
                    DueDate = table.Column<DateTime>(type: "Date", nullable: true),
                    PaymentPeriodDays = table.Column<int>(nullable: true),
                    BranchId = table.Column<int>(nullable: false),
                    BranchStockId = table.Column<int>(nullable: true),
                    ShipmentTypeId = table.Column<int>(nullable: true),
                    DeliveryDate = table.Column<DateTime>(type: "Date", nullable: false),
                    CustomerId = table.Column<int>(nullable: true),
                    Closed = table.Column<bool>(nullable: true),
                    RemarksArab = table.Column<string>(maxLength: 300, nullable: true),
                    RemarksEng = table.Column<string>(maxLength: 300, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseOrderHeadersB", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderHeadersB_Branches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branches",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderHeadersB_BranchStock_BranchStockId",
                        column: x => x.BranchStockId,
                        principalTable: "BranchStock",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderHeadersB_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderHeadersB_ShipmentTypes_ShipmentTypeId",
                        column: x => x.ShipmentTypeId,
                        principalTable: "ShipmentTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderHeadersB_Statuses_StatusId",
                        column: x => x.StatusId,
                        principalTable: "Statuses",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderHeadersB_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "StockInHeadersB",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    BranchId = table.Column<int>(nullable: false),
                    BranchStockId = table.Column<int>(nullable: true),
                    PurchaseOrderId = table.Column<int>(nullable: false),
                    SupplierId = table.Column<int>(nullable: false),
                    EntryDate = table.Column<DateTime>(nullable: true),
                    DocDate = table.Column<DateTime>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: true),
                    InvoiceIssued = table.Column<bool>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockInHeadersB", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_StockInHeadersB_Branches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branches",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_StockInHeadersB_BranchStock_BranchStockId",
                        column: x => x.BranchStockId,
                        principalTable: "BranchStock",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockInHeadersB_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "StockInReturnHeaders",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    ReceiptTypeId = table.Column<int>(nullable: false),
                    ReceiptId = table.Column<int>(nullable: false),
                    SupplierId = table.Column<int>(nullable: false),
                    BranchId = table.Column<int>(nullable: false),
                    BranchStockId = table.Column<int>(nullable: true),
                    EntryDate = table.Column<DateTime>(nullable: true),
                    DocDate = table.Column<DateTime>(type: "Date", nullable: false),
                    Reference = table.Column<string>(maxLength: 250, nullable: true),
                    IsDeleted = table.Column<bool>(nullable: true),
                    IsClosed = table.Column<bool>(nullable: true),
                    Remarks = table.Column<string>(maxLength: 250, nullable: true),
                    Claimed = table.Column<bool>(nullable: true),
                    ReturnReasonId = table.Column<int>(nullable: true),
                    TotalDiscount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalAddedDiscount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    VatValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NetValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    JournalIdOut = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockInReturnHeaders", x => x.BaseId);
                    table.UniqueConstraint("IX_StockInReturnHeader", x => new { x.ReceiptId, x.ReceiptTypeId });
                    table.ForeignKey(
                        name: "FK_StockInReturnHeaders_Branches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branches",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_StockInReturnHeaders_BranchStock_BranchStockId",
                        column: x => x.BranchStockId,
                        principalTable: "BranchStock",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockInReturnHeaders_ReceiptTypes_ReceiptTypeId",
                        column: x => x.ReceiptTypeId,
                        principalTable: "ReceiptTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_StockInReturnHeaders_ReturnReasons_ReturnReasonId",
                        column: x => x.ReturnReasonId,
                        principalTable: "ReturnReasons",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockInReturnHeaders_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ClientBranches",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    ClientId = table.Column<int>(nullable: false),
                    BranchId = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientBranches", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_ClientBranches_Branches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branches",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ClientBranches_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ClientClaimHeaders",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    ClientId = table.Column<int>(nullable: false),
                    DocDate = table.Column<DateTime>(type: "Date", nullable: false),
                    EntryDate = table.Column<DateTime>(nullable: false),
                    InvoiceTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ReturnTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DeductionTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalAfterDeduction = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Remarks = table.Column<string>(maxLength: 250, nullable: true),
                    IsClosed = table.Column<bool>(nullable: true),
                    CashValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ChequeValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    JournalIdOut = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientClaimHeaders", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_ClientClaimHeaders_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ClientContact",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    ClientId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(maxLength: 100, nullable: false),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true),
                    Phone = table.Column<string>(nullable: true),
                    Fax = table.Column<string>(nullable: true),
                    Email = table.Column<string>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientContact", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_ClientContact_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ClientItemPrices",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    MainDiscount = table.Column<decimal>(type: "decimal(19,0)", nullable: true),
                    Remarks = table.Column<string>(maxLength: 255, nullable: true),
                    PriceDate = table.Column<DateTime>(type: "Date", nullable: false),
                    ClientId = table.Column<int>(nullable: false),
                    ItemTypeId = table.Column<int>(nullable: false),
                    ItemId = table.Column<int>(nullable: false),
                    ImportTypeId = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientItemPrices", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_ClientItemPrices_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ClientItemPrices_ImportTypes_ImportTypeId",
                        column: x => x.ImportTypeId,
                        principalTable: "ImportTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ClientItemPrices_ItemTypes_ItemTypeId",
                        column: x => x.ItemTypeId,
                        principalTable: "ItemTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ClientItemQuotas",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    ItemId = table.Column<int>(nullable: false),
                    ClientId = table.Column<int>(nullable: false),
                    QuotaQuantity = table.Column<int>(nullable: false),
                    FromDate = table.Column<DateTime>(type: "DateTime", nullable: false),
                    ToDate = table.Column<DateTime>(type: "DateTime", nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientItemQuotas", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_ClientItemQuotas_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ClientItemQuotas_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ClientRequestedItems",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    EntryDate = table.Column<DateTime>(type: "Date", nullable: false),
                    ClientId = table.Column<int>(nullable: false),
                    ItemId = table.Column<int>(nullable: false),
                    AskQuantity = table.Column<int>(nullable: false),
                    BalanceQuantity = table.Column<int>(nullable: false),
                    QtyClosed = table.Column<bool>(nullable: false),
                    StockInQty = table.Column<int>(nullable: false),
                    IsDelivered = table.Column<bool>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientRequestedItems", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_ClientRequestedItems_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ClientRequestedItems_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "SellOrderHeaders",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    ReceiptTypeId = table.Column<int>(nullable: false),
                    ReceiptId = table.Column<int>(nullable: false),
                    DocDate = table.Column<DateTime>(type: "Date", nullable: false),
                    EntryDate = table.Column<DateTime>(type: "DateTime", nullable: false),
                    ClientId = table.Column<int>(nullable: false),
                    Reference = table.Column<string>(maxLength: 50, nullable: true),
                    ClientPurchaseOrderId = table.Column<string>(nullable: true),
                    StatusId = table.Column<int>(nullable: false),
                    TotalValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    VatPercent = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    VatValue = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    NetValue = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    CreditPayment = table.Column<bool>(nullable: false),
                    DueDate = table.Column<DateTime>(type: "Date", nullable: true),
                    PaymentPeriodDays = table.Column<int>(nullable: true),
                    BranchId = table.Column<int>(nullable: true),
                    BranchStockId = table.Column<int>(nullable: true),
                    ShipmentTypeId = table.Column<int>(nullable: true),
                    DeliveryDate = table.Column<DateTime>(type: "Date", nullable: false),
                    ClientDelegate = table.Column<string>(maxLength: 100, nullable: true),
                    Closed = table.Column<bool>(nullable: true),
                    RemarksArab = table.Column<string>(maxLength: 300, nullable: true),
                    RemarksEng = table.Column<string>(maxLength: 300, nullable: true),
                    IsRevised = table.Column<bool>(nullable: false),
                    OrdersStatusDefId = table.Column<int>(nullable: true),
                    TotalDiscount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalAddedDiscount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    JournalIdOut = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SellOrderHeaders", x => x.BaseId);
                    table.UniqueConstraint("IX_SellOrderHeader", x => new { x.ReceiptId, x.ReceiptTypeId });
                    table.ForeignKey(
                        name: "FK_SellOrderHeaders_Branches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branches",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SellOrderHeaders_BranchStock_BranchStockId",
                        column: x => x.BranchStockId,
                        principalTable: "BranchStock",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SellOrderHeaders_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SellOrderHeaders_OrdersStatusDefs_OrdersStatusDefId",
                        column: x => x.OrdersStatusDefId,
                        principalTable: "OrdersStatusDefs",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SellOrderHeaders_ReceiptTypes_ReceiptTypeId",
                        column: x => x.ReceiptTypeId,
                        principalTable: "ReceiptTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SellOrderHeaders_ShipmentTypes_ShipmentTypeId",
                        column: x => x.ShipmentTypeId,
                        principalTable: "ShipmentTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SellOrderHeaders_Statuses_StatusId",
                        column: x => x.StatusId,
                        principalTable: "Statuses",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "StockOutReturnHeaders",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    ReceiptTypeId = table.Column<int>(nullable: false),
                    ReceiptId = table.Column<int>(nullable: false),
                    TransactionTypeId = table.Column<int>(nullable: false),
                    OrderId = table.Column<int>(nullable: false),
                    ClientId = table.Column<int>(nullable: false),
                    BranchId = table.Column<int>(nullable: false),
                    BranchStockId = table.Column<int>(nullable: true),
                    EntryDate = table.Column<DateTime>(nullable: true),
                    DocDate = table.Column<DateTime>(type: "Date", nullable: false),
                    Remarks = table.Column<string>(maxLength: 250, nullable: true),
                    Reference = table.Column<string>(maxLength: 250, nullable: true),
                    IsDeleted = table.Column<bool>(nullable: true),
                    TotalDiscount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalAddedDiscount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    VatValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NetValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    JournalIdOut = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockOutReturnHeaders", x => x.BaseId);
                    table.UniqueConstraint("IX_StockOutReturnHeader", x => new { x.ReceiptId, x.ReceiptTypeId });
                    table.ForeignKey(
                        name: "FK_StockOutReturnHeaders_Branches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branches",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_StockOutReturnHeaders_BranchStock_BranchStockId",
                        column: x => x.BranchStockId,
                        principalTable: "BranchStock",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockOutReturnHeaders_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_StockOutReturnHeaders_ReceiptTypes_ReceiptTypeId",
                        column: x => x.ReceiptTypeId,
                        principalTable: "ReceiptTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_StockOutReturnHeaders_TransactionTypes_TransactionTypeId",
                        column: x => x.TransactionTypeId,
                        principalTable: "TransactionTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "PharmaReplenishmentDetail",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    ReplenishmentId = table.Column<int>(nullable: false),
                    ItemId = table.Column<int>(nullable: false),
                    TotalQuantity = table.Column<int>(nullable: false),
                    BalanceQuantity = table.Column<int>(nullable: false),
                    NotReceivedQuantity = table.Column<int>(nullable: false),
                    RequestQuantity = table.Column<int>(nullable: false),
                    SupplierId = table.Column<int>(nullable: true),
                    PurchaseOrderId = table.Column<int>(nullable: true),
                    PurchaseOrderQuantity = table.Column<int>(nullable: false),
                    Price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    ActualAverage = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    IsDeficient = table.Column<bool>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PharmaReplenishmentDetail", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_PharmaReplenishmentDetail_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_PharmaReplenishmentDetail_PurchaseOrderHeaders_PurchaseOrderId",
                        column: x => x.PurchaseOrderId,
                        principalTable: "PurchaseOrderHeaders",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PharmaReplenishmentDetail_PharmaReplenishmentHeader_ReplenishmentId",
                        column: x => x.ReplenishmentId,
                        principalTable: "PharmaReplenishmentHeader",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_PharmaReplenishmentDetail_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseOrderDetails",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    PurchaseOrderId = table.Column<int>(nullable: false),
                    Serial = table.Column<int>(nullable: true),
                    ItemId = table.Column<int>(nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    PackageId = table.Column<int>(nullable: false),
                    Price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    TotalValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    InQuantity = table.Column<int>(nullable: true),
                    InQuantityBonus = table.Column<int>(nullable: true),
                    MainDiscountPercent = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    MainDiscountValue = table.Column<decimal>(nullable: true),
                    AddedDiscountPercent = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    AddedDiscountValue = table.Column<decimal>(nullable: true),
                    BonusQuantity = table.Column<int>(nullable: true),
                    VatValue = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    NetValue = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsNew = table.Column<bool>(nullable: true),
                    IsZeroStock = table.Column<bool>(nullable: true),
                    RemarksArab = table.Column<string>(maxLength: 300, nullable: true),
                    RemarksEng = table.Column<string>(maxLength: 300, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseOrderDetails", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderDetails_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderDetails_Packages_PackageId",
                        column: x => x.PackageId,
                        principalTable: "Packages",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderDetails_PurchaseOrderHeaders_PurchaseOrderId",
                        column: x => x.PurchaseOrderId,
                        principalTable: "PurchaseOrderHeaders",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseOrderReturnHeaders",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    PurchaseOrderId = table.Column<int>(nullable: false),
                    SupplierId = table.Column<int>(nullable: false),
                    BranchId = table.Column<int>(nullable: false),
                    BranchStockId = table.Column<int>(nullable: true),
                    EntryDate = table.Column<DateTime>(nullable: true),
                    DocDate = table.Column<DateTime>(nullable: false),
                    Remarks = table.Column<string>(maxLength: 250, nullable: true),
                    Reference = table.Column<string>(maxLength: 250, nullable: true),
                    IsDeleted = table.Column<bool>(nullable: true),
                    Claimed = table.Column<bool>(nullable: true),
                    TotalDiscount = table.Column<decimal>(nullable: false),
                    TotalAddedDiscount = table.Column<decimal>(nullable: false),
                    TotalValue = table.Column<decimal>(nullable: false),
                    VatValue = table.Column<decimal>(nullable: false),
                    NetValue = table.Column<decimal>(nullable: false),
                    TotalPrice = table.Column<decimal>(nullable: false),
                    ReturnReasonId = table.Column<int>(nullable: true),
                    JournalIdOut = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseOrderReturnHeaders", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderReturnHeaders_Branches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branches",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderReturnHeaders_BranchStock_BranchStockId",
                        column: x => x.BranchStockId,
                        principalTable: "BranchStock",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderReturnHeaders_PurchaseOrderHeaders_PurchaseOrderId",
                        column: x => x.PurchaseOrderId,
                        principalTable: "PurchaseOrderHeaders",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderReturnHeaders_ReturnReasons_ReturnReasonId",
                        column: x => x.ReturnReasonId,
                        principalTable: "ReturnReasons",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderReturnHeaders_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "SupplierClaimDetails",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    SupplierClaimId = table.Column<int>(nullable: false),
                    Serial = table.Column<int>(nullable: false),
                    ContentTypeId = table.Column<int>(nullable: true),
                    DocId = table.Column<int>(nullable: true),
                    PurchaseOrderId = table.Column<int>(nullable: true),
                    SupplierClaimDocTypeId = table.Column<int>(nullable: true),
                    ContentValue = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Remarks = table.Column<string>(maxLength: 250, nullable: true),
                    ItemsCount = table.Column<int>(nullable: true),
                    ItemsValue = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplierClaimDetails", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_SupplierClaimDetails_SupplierClaimContents_ContentTypeId",
                        column: x => x.ContentTypeId,
                        principalTable: "SupplierClaimContents",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SupplierClaimDetails_PurchaseOrderHeaders_PurchaseOrderId",
                        column: x => x.PurchaseOrderId,
                        principalTable: "PurchaseOrderHeaders",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SupplierClaimDetails_SupplierClaimDocTypes_SupplierClaimDocTypeId",
                        column: x => x.SupplierClaimDocTypeId,
                        principalTable: "SupplierClaimDocTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SupplierClaimDetails_SupplierClaimHeaders_SupplierClaimId",
                        column: x => x.SupplierClaimId,
                        principalTable: "SupplierClaimHeaders",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "SupplierInvoiceHeaders",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    ReceiptTypeId = table.Column<int>(nullable: false),
                    ReceiptId = table.Column<int>(nullable: false),
                    PurchaseOrderId = table.Column<int>(nullable: true),
                    SupplierId = table.Column<int>(nullable: false),
                    Remarks = table.Column<string>(maxLength: 250, nullable: true),
                    Reference = table.Column<string>(maxLength: 250, nullable: true),
                    EntryDate = table.Column<DateTime>(nullable: true),
                    DocDate = table.Column<DateTime>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: true),
                    Claimed = table.Column<bool>(nullable: true),
                    TotalDiscount = table.Column<decimal>(nullable: false),
                    TotalAddedDiscount = table.Column<decimal>(nullable: false),
                    TotalValue = table.Column<decimal>(nullable: false),
                    VatValue = table.Column<decimal>(nullable: false),
                    NetValue = table.Column<decimal>(nullable: false),
                    TotalPrice = table.Column<decimal>(nullable: false),
                    BranchId = table.Column<int>(nullable: false),
                    JournalIdOut = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplierInvoiceHeaders", x => x.BaseId);
                    table.UniqueConstraint("IX_SupplierInvoiceHeader", x => new { x.ReceiptId, x.ReceiptTypeId });
                    table.ForeignKey(
                        name: "FK_SupplierInvoiceHeaders_Branches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branches",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SupplierInvoiceHeaders_PurchaseOrderHeaders_PurchaseOrderId",
                        column: x => x.PurchaseOrderId,
                        principalTable: "PurchaseOrderHeaders",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SupplierInvoiceHeaders_ReceiptTypes_ReceiptTypeId",
                        column: x => x.ReceiptTypeId,
                        principalTable: "ReceiptTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SupplierInvoiceHeaders_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseOrderDetailsB",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    PurchaseOrderId = table.Column<int>(nullable: false),
                    Serial = table.Column<int>(nullable: true),
                    ItemId = table.Column<int>(nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    PackageId = table.Column<int>(nullable: false),
                    Price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    TotalValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    InQuantity = table.Column<int>(nullable: true),
                    InQuantityBonus = table.Column<int>(nullable: true),
                    MainDiscountPercent = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    MainDiscountValue = table.Column<decimal>(nullable: true),
                    AddedDiscountPercent = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    AddedDiscountValue = table.Column<decimal>(nullable: true),
                    BonusQuantity = table.Column<int>(nullable: true),
                    VatValue = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    NetValue = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    RemarksArab = table.Column<string>(maxLength: 300, nullable: true),
                    RemarksEng = table.Column<string>(maxLength: 300, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseOrderDetailsB", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderDetailsB_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderDetailsB_Packages_PackageId",
                        column: x => x.PackageId,
                        principalTable: "Packages",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderDetailsB_PurchaseOrderHeadersB_PurchaseOrderId",
                        column: x => x.PurchaseOrderId,
                        principalTable: "PurchaseOrderHeadersB",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "StockInDetailsB",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    StockInId = table.Column<int>(nullable: false),
                    Serial = table.Column<int>(nullable: false),
                    ItemId = table.Column<int>(nullable: false),
                    PackageId = table.Column<int>(nullable: false),
                    PurchaseOrderQuantity = table.Column<int>(nullable: false),
                    QuantityReceived = table.Column<int>(nullable: false),
                    RejectedQuantity = table.Column<int>(nullable: true),
                    RejectComment = table.Column<string>(maxLength: 300, nullable: true),
                    BonusQuantity = table.Column<int>(nullable: true),
                    BonusReceived = table.Column<int>(nullable: true),
                    BonusComment = table.Column<string>(maxLength: 300, nullable: true),
                    BadQuantity = table.Column<int>(nullable: true),
                    BadComment = table.Column<string>(maxLength: 300, nullable: true),
                    ExpireDate = table.Column<DateTime>(type: "Date", nullable: true),
                    BonusExpireDate = table.Column<DateTime>(type: "Date", nullable: true),
                    RemarksArab = table.Column<string>(maxLength: 300, nullable: true),
                    RemarksEng = table.Column<string>(maxLength: 300, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockInDetailsB", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_StockInDetailsB_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_StockInDetailsB_Packages_PackageId",
                        column: x => x.PackageId,
                        principalTable: "Packages",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_StockInDetailsB_StockInHeadersB_StockInId",
                        column: x => x.StockInId,
                        principalTable: "StockInHeadersB",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ClientClaimDetails",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    ClientClaimId = table.Column<int>(nullable: false),
                    Serial = table.Column<int>(nullable: false),
                    ContentTypeId = table.Column<int>(nullable: true),
                    TransactionTypeId = table.Column<int>(nullable: true),
                    DocId = table.Column<int>(nullable: true),
                    SellOrderId = table.Column<int>(nullable: true),
                    ContentValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ItemsCount = table.Column<int>(nullable: true),
                    ItemsValue = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Remarks = table.Column<string>(maxLength: 250, nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientClaimDetails", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_ClientClaimDetails_ClientClaimHeaders_ClientClaimId",
                        column: x => x.ClientClaimId,
                        principalTable: "ClientClaimHeaders",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ClientClaimDetails_ClientClaimContents_ContentTypeId",
                        column: x => x.ContentTypeId,
                        principalTable: "ClientClaimContents",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClientClaimDetails_SellOrderHeaders_SellOrderId",
                        column: x => x.SellOrderId,
                        principalTable: "SellOrderHeaders",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClientClaimDetails_TransactionTypes_TransactionTypeId",
                        column: x => x.TransactionTypeId,
                        principalTable: "TransactionTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ClientInvoiceHeaders",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    ReceiptTypeId = table.Column<int>(nullable: false),
                    ReceiptId = table.Column<int>(nullable: false),
                    SellOrderId = table.Column<int>(nullable: true),
                    ClientId = table.Column<int>(nullable: true),
                    Reference = table.Column<string>(maxLength: 250, nullable: true),
                    TotalValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NetValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    VatValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    InvIsBouns = table.Column<bool>(nullable: false),
                    EntryDate = table.Column<DateTime>(nullable: true),
                    DocDate = table.Column<DateTime>(type: "Date", nullable: false),
                    Remarks = table.Column<string>(maxLength: 250, nullable: true),
                    IsDeleted = table.Column<bool>(nullable: true),
                    TotalDiscount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalAddedDiscount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    JournalIdOut = table.Column<int>(nullable: false),
                    BranchId = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientInvoiceHeaders", x => x.BaseId);
                    table.UniqueConstraint("IX_ClientInvoiceHeader", x => new { x.ReceiptId, x.ReceiptTypeId });
                    table.ForeignKey(
                        name: "FK_ClientInvoiceHeaders_Branches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branches",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ClientInvoiceHeaders_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClientInvoiceHeaders_ReceiptTypes_ReceiptTypeId",
                        column: x => x.ReceiptTypeId,
                        principalTable: "ReceiptTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ClientInvoiceHeaders_SellOrderHeaders_SellOrderId",
                        column: x => x.SellOrderId,
                        principalTable: "SellOrderHeaders",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PharmacyTransferOrderStockInHeaders",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    PharmacyGlobalTransferHeaderId = table.Column<int>(nullable: false),
                    BranchId = table.Column<int>(nullable: false),
                    BranchStockId = table.Column<int>(nullable: true),
                    SellOrderId = table.Column<int>(nullable: true),
                    ClientId = table.Column<int>(nullable: true),
                    EntryDate = table.Column<DateTime>(nullable: true),
                    DocDate = table.Column<DateTime>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: true),
                    InvoiceIssued = table.Column<bool>(nullable: true),
                    ToBranch = table.Column<int>(nullable: true),
                    TransactionTypeId = table.Column<int>(nullable: false),
                    IsRevised = table.Column<bool>(nullable: false),
                    TotalValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalDiscount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalAddedDiscount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    VatValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NetValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TransferOrderId = table.Column<int>(nullable: true),
                    JournalId = table.Column<int>(nullable: true),
                    PharmacyStockOutHeaderId = table.Column<int>(nullable: true),
                    IsReviewed = table.Column<bool>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PharmacyTransferOrderStockInHeaders", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_PharmacyTransferOrderStockInHeaders_Branches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branches",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_PharmacyTransferOrderStockInHeaders_BranchStock_BranchStockId",
                        column: x => x.BranchStockId,
                        principalTable: "BranchStock",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PharmacyTransferOrderStockInHeaders_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PharmacyTransferOrderStockInHeaders_PharmacyGlobalTransferHeaders_PharmacyGlobalTransferHeaderId",
                        column: x => x.PharmacyGlobalTransferHeaderId,
                        principalTable: "PharmacyGlobalTransferHeaders",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_PharmacyTransferOrderStockInHeaders_SellOrderHeaders_SellOrderId",
                        column: x => x.SellOrderId,
                        principalTable: "SellOrderHeaders",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PharmacyTransferOrderStockInHeaders_TransactionTypes_TransactionTypeId",
                        column: x => x.TransactionTypeId,
                        principalTable: "TransactionTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "SellOrderDetails",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    SellOrderId = table.Column<int>(nullable: false),
                    Serial = table.Column<int>(nullable: true),
                    ItemId = table.Column<int>(nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    PackageId = table.Column<int>(nullable: false),
                    Price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    TotalValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    InQuantity = table.Column<int>(nullable: true),
                    InQuantityBonus = table.Column<int>(nullable: true),
                    MainDiscountPercent = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    MainDiscountValue = table.Column<decimal>(nullable: true),
                    AddedDiscountPercent = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    AddedDiscountValue = table.Column<decimal>(nullable: true),
                    BonusQuantity = table.Column<int>(nullable: true),
                    VatValue = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    NetValue = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    RemarksArab = table.Column<string>(maxLength: 300, nullable: true),
                    RemarksEng = table.Column<string>(maxLength: 300, nullable: true),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SellOrderDetails", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_SellOrderDetails_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SellOrderDetails_Packages_PackageId",
                        column: x => x.PackageId,
                        principalTable: "Packages",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SellOrderDetails_SellOrderHeaders_SellOrderId",
                        column: x => x.SellOrderId,
                        principalTable: "SellOrderHeaders",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "StockOutHeaders",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    ReceiptTypeId = table.Column<int>(nullable: false),
                    ReceiptId = table.Column<int>(nullable: false),
                    BranchId = table.Column<int>(nullable: false),
                    BranchStockId = table.Column<int>(nullable: true),
                    SellOrderId = table.Column<int>(nullable: true),
                    ClientId = table.Column<int>(nullable: true),
                    EntryDate = table.Column<DateTime>(nullable: true),
                    DocDate = table.Column<DateTime>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: true),
                    InvoiceIssued = table.Column<bool>(nullable: true),
                    ToBranch = table.Column<int>(nullable: true),
                    TransactionTypeId = table.Column<int>(nullable: false),
                    IsRevised = table.Column<bool>(nullable: false),
                    TotalValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalDiscount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalAddedDiscount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    VatValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NetValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    JournalIdOut = table.Column<int>(nullable: false),
                    TransferOrderId = table.Column<int>(nullable: true),
                    IsReviewed = table.Column<bool>(nullable: false),
                    IsPharmacyWritten = table.Column<bool>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockOutHeaders", x => x.BaseId);
                    table.UniqueConstraint("IX_StockOutHeader", x => new { x.ReceiptId, x.ReceiptTypeId });
                    table.ForeignKey(
                        name: "FK_StockOutHeaders_Branches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branches",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_StockOutHeaders_BranchStock_BranchStockId",
                        column: x => x.BranchStockId,
                        principalTable: "BranchStock",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockOutHeaders_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockOutHeaders_ReceiptTypes_ReceiptTypeId",
                        column: x => x.ReceiptTypeId,
                        principalTable: "ReceiptTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_StockOutHeaders_SellOrderHeaders_SellOrderId",
                        column: x => x.SellOrderId,
                        principalTable: "SellOrderHeaders",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockOutHeaders_TransactionTypes_TransactionTypeId",
                        column: x => x.TransactionTypeId,
                        principalTable: "TransactionTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_StockOutHeaders_TransferOrderHeaders_TransferOrderId",
                        column: x => x.TransferOrderId,
                        principalTable: "TransferOrderHeaders",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseOrderReturnDetails",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    PoReturnId = table.Column<int>(nullable: false),
                    Serial = table.Column<int>(nullable: false),
                    ItemId = table.Column<int>(nullable: false),
                    PackageId = table.Column<int>(nullable: false),
                    Quantity = table.Column<int>(nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Value = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Remarks = table.Column<string>(maxLength: 250, nullable: true),
                    DiscountValue = table.Column<decimal>(nullable: false),
                    DiscountPercent = table.Column<decimal>(nullable: false),
                    AddedDiscountValue = table.Column<decimal>(nullable: false),
                    AddedDiscountPercent = table.Column<decimal>(nullable: false),
                    TotalValue = table.Column<decimal>(nullable: false),
                    VatValue = table.Column<decimal>(nullable: false),
                    NetValue = table.Column<decimal>(nullable: false),
                    ConsumerPrice = table.Column<decimal>(nullable: false),
                    TotalPrice = table.Column<decimal>(nullable: false),
                    BonusQuantity = table.Column<int>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseOrderReturnDetails", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderReturnDetails_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderReturnDetails_Packages_PackageId",
                        column: x => x.PackageId,
                        principalTable: "Packages",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderReturnDetails_PurchaseOrderReturnHeaders_PoReturnId",
                        column: x => x.PoReturnId,
                        principalTable: "PurchaseOrderReturnHeaders",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "SupplierInvoiceDetails",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    InvoiceHeaderId = table.Column<int>(nullable: false),
                    Serial = table.Column<int>(nullable: false),
                    ItemId = table.Column<int>(nullable: false),
                    PackageId = table.Column<int>(nullable: false),
                    Quantity = table.Column<int>(nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Value = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Remarks = table.Column<string>(maxLength: 250, nullable: true),
                    DiscountValue = table.Column<decimal>(nullable: false),
                    DiscountPercent = table.Column<decimal>(nullable: false),
                    AddedDiscountValue = table.Column<decimal>(nullable: false),
                    AddedDiscountPercent = table.Column<decimal>(nullable: false),
                    TotalValue = table.Column<decimal>(nullable: false),
                    VatValue = table.Column<decimal>(nullable: false),
                    NetValue = table.Column<decimal>(nullable: false),
                    ConsumerPrice = table.Column<decimal>(nullable: false),
                    TotalPrice = table.Column<decimal>(nullable: false),
                    TransactionTypeId = table.Column<int>(nullable: false),
                    TransactionId = table.Column<int>(nullable: false),
                    TransactionDetailId = table.Column<int>(nullable: false),
                    BatchNumber = table.Column<string>(maxLength: 50, nullable: true),
                    ExpireDate = table.Column<DateTime>(type: "Date", nullable: true),
                    BonusQuantity = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplierInvoiceDetails", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_SupplierInvoiceDetails_SupplierInvoiceHeaders_InvoiceHeaderId",
                        column: x => x.InvoiceHeaderId,
                        principalTable: "SupplierInvoiceHeaders",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SupplierInvoiceDetails_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SupplierInvoiceDetails_Packages_PackageId",
                        column: x => x.PackageId,
                        principalTable: "Packages",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SupplierInvoiceDetails_TransactionTypes_TransactionTypeId",
                        column: x => x.TransactionTypeId,
                        principalTable: "TransactionTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ClientInvoiceDetails",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    ClientInvoiceHeaderId = table.Column<int>(nullable: false),
                    Serial = table.Column<int>(nullable: false),
                    ItemId = table.Column<int>(nullable: false),
                    PackageId = table.Column<int>(nullable: false),
                    Quantity = table.Column<int>(nullable: true),
                    Value = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    VatValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Remarks = table.Column<string>(maxLength: 250, nullable: true),
                    DiscountValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DiscountPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AddedDiscountValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AddedDiscountPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NetValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ConsumerPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BatchNumber = table.Column<string>(maxLength: 50, nullable: true),
                    ExpireDate = table.Column<DateTime>(type: "Date", nullable: true),
                    StockOutDetailId = table.Column<int>(nullable: false),
                    StockOutHeaderId = table.Column<int>(nullable: false),
                    BonusQuantity = table.Column<int>(nullable: false),
                    Exclude = table.Column<bool>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientInvoiceDetails", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_ClientInvoiceDetails_ClientInvoiceHeaders_ClientInvoiceHeaderId",
                        column: x => x.ClientInvoiceHeaderId,
                        principalTable: "ClientInvoiceHeaders",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ClientInvoiceDetails_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ClientInvoiceDetails_Packages_PackageId",
                        column: x => x.PackageId,
                        principalTable: "Packages",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "PharmacyTransferOrderStockInDetails",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    PharmacyTransferOrderStockInHeaderId = table.Column<int>(nullable: false),
                    Serial = table.Column<int>(nullable: false),
                    ItemId = table.Column<int>(nullable: false),
                    PackageId = table.Column<int>(nullable: false),
                    Quantity = table.Column<int>(nullable: false),
                    StockInQty = table.Column<int>(nullable: true),
                    BonusQuantity = table.Column<int>(nullable: true),
                    ExpireDate = table.Column<DateTime>(type: "Date", nullable: true),
                    BonusExpireDate = table.Column<DateTime>(type: "Date", nullable: true),
                    RemarksArab = table.Column<string>(maxLength: 300, nullable: true),
                    MainDiscountValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MainDiscountPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AddedDiscountValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AddedDiscountPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    VatValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NetValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CostPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BatchNumber = table.Column<string>(maxLength: 100, nullable: true),
                    ConsumerPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PharmacyTransferOrderStockInDetails", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_PharmacyTransferOrderStockInDetails_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_PharmacyTransferOrderStockInDetails_Packages_PackageId",
                        column: x => x.PackageId,
                        principalTable: "Packages",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_PharmacyTransferOrderStockInDetails_PharmacyTransferOrderStockInHeaders_PharmacyTransferOrderStockInHeaderId",
                        column: x => x.PharmacyTransferOrderStockInHeaderId,
                        principalTable: "PharmacyTransferOrderStockInHeaders",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "StockInHeaders",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    ReceiptTypeId = table.Column<int>(nullable: false),
                    ReceiptId = table.Column<int>(nullable: false),
                    BranchId = table.Column<int>(nullable: false),
                    BranchStockId = table.Column<int>(nullable: true),
                    PurchaseOrderId = table.Column<int>(nullable: true),
                    SupplierId = table.Column<int>(nullable: true),
                    EntryDate = table.Column<DateTime>(nullable: true),
                    DocDate = table.Column<DateTime>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: true),
                    InvoiceIssued = table.Column<bool>(nullable: true),
                    TotalDiscount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalAddedDiscount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    VatValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NetValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    JournalIdOut = table.Column<int>(nullable: false),
                    TransferOrderId = table.Column<int>(nullable: true),
                    TransactionTypeId = table.Column<int>(nullable: false),
                    StockOutHeaderId = table.Column<int>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockInHeaders", x => x.BaseId);
                    table.UniqueConstraint("IX_StockInHeader", x => new { x.ReceiptId, x.ReceiptTypeId });
                    table.ForeignKey(
                        name: "FK_StockInHeaders_Branches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branches",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_StockInHeaders_BranchStock_BranchStockId",
                        column: x => x.BranchStockId,
                        principalTable: "BranchStock",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockInHeaders_PurchaseOrderHeaders_PurchaseOrderId",
                        column: x => x.PurchaseOrderId,
                        principalTable: "PurchaseOrderHeaders",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockInHeaders_ReceiptTypes_ReceiptTypeId",
                        column: x => x.ReceiptTypeId,
                        principalTable: "ReceiptTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_StockInHeaders_StockOutHeaders_StockOutHeaderId",
                        column: x => x.StockOutHeaderId,
                        principalTable: "StockOutHeaders",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockInHeaders_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockInHeaders_TransactionTypes_TransactionTypeId",
                        column: x => x.TransactionTypeId,
                        principalTable: "TransactionTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_StockInHeaders_TransferOrderHeaders_TransferOrderId",
                        column: x => x.TransferOrderId,
                        principalTable: "TransferOrderHeaders",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StockOutDetails",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    StockOutHeaderId = table.Column<int>(nullable: false),
                    Serial = table.Column<int>(nullable: false),
                    ItemId = table.Column<int>(nullable: false),
                    PackageId = table.Column<int>(nullable: false),
                    Quantity = table.Column<int>(nullable: false),
                    BonusQuantity = table.Column<int>(nullable: true),
                    ExpireDate = table.Column<DateTime>(type: "Date", nullable: true),
                    BonusExpireDate = table.Column<DateTime>(type: "Date", nullable: true),
                    RemarksArab = table.Column<string>(maxLength: 300, nullable: true),
                    MainDiscountValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MainDiscountPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AddedDiscountValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AddedDiscountPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    VatValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NetValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CostPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BatchNumber = table.Column<string>(maxLength: 100, nullable: true),
                    ConsumerPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockOutDetails", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_StockOutDetails_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_StockOutDetails_Packages_PackageId",
                        column: x => x.PackageId,
                        principalTable: "Packages",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_StockOutDetails_StockOutHeaders_StockOutHeaderId",
                        column: x => x.StockOutHeaderId,
                        principalTable: "StockOutHeaders",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "StockOutReturnDetails",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    StockOutReturnHeaderId = table.Column<int>(nullable: false),
                    Serial = table.Column<int>(nullable: false),
                    ItemId = table.Column<int>(nullable: false),
                    PackageId = table.Column<int>(nullable: false),
                    Quantity = table.Column<int>(nullable: true),
                    Value = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Remarks = table.Column<string>(maxLength: 250, nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BatchNumber = table.Column<string>(maxLength: 100, nullable: true),
                    ConsumerPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ExpireDate = table.Column<DateTime>(type: "Date", nullable: true),
                    StockOutHeaderId = table.Column<int>(nullable: true),
                    StockOutQuantity = table.Column<int>(nullable: true),
                    BonusQuantity = table.Column<int>(nullable: true),
                    DiscountValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DiscountPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AddedDiscountValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AddedDiscountPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    VatValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NetValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CostPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockOutReturnDetails", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_StockOutReturnDetails_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_StockOutReturnDetails_Packages_PackageId",
                        column: x => x.PackageId,
                        principalTable: "Packages",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_StockOutReturnDetails_StockOutHeaders_StockOutHeaderId",
                        column: x => x.StockOutHeaderId,
                        principalTable: "StockOutHeaders",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockOutReturnDetails_StockOutReturnHeaders_StockOutReturnHeaderId",
                        column: x => x.StockOutReturnHeaderId,
                        principalTable: "StockOutReturnHeaders",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "StockOutReviews",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    StockOutHeaderId = table.Column<int>(nullable: false),
                    Serial = table.Column<int>(nullable: false),
                    ItemId = table.Column<int>(nullable: false),
                    PackageId = table.Column<int>(nullable: false),
                    Quantity = table.Column<int>(nullable: false),
                    ReviewedQuantity = table.Column<int>(nullable: false),
                    BonusQuantity = table.Column<int>(nullable: true),
                    ExpireDate = table.Column<DateTime>(type: "Date", nullable: true),
                    BonusExpireDate = table.Column<DateTime>(type: "Date", nullable: true),
                    RemarksArab = table.Column<string>(maxLength: 300, nullable: true),
                    MainDiscountValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MainDiscountPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AddedDiscountValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AddedDiscountPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    VatValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NetValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CostPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BatchNumber = table.Column<string>(maxLength: 100, nullable: true),
                    ConsumerPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockOutReviews", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_StockOutReviews_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_StockOutReviews_Packages_PackageId",
                        column: x => x.PackageId,
                        principalTable: "Packages",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_StockOutReviews_StockOutHeaders_StockOutHeaderId",
                        column: x => x.StockOutHeaderId,
                        principalTable: "StockOutHeaders",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "StockInDetails",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    StockInId = table.Column<int>(nullable: false),
                    Serial = table.Column<int>(nullable: false),
                    ItemId = table.Column<int>(nullable: false),
                    PackageId = table.Column<int>(nullable: false),
                    PurchaseOrderQuantity = table.Column<int>(nullable: false),
                    QuantityReceived = table.Column<int>(nullable: true),
                    BonusQuantity = table.Column<int>(nullable: true),
                    BonusReceived = table.Column<int>(nullable: true),
                    BonusComment = table.Column<string>(maxLength: 300, nullable: true),
                    ExpireDate = table.Column<DateTime>(type: "Date", nullable: true),
                    BonusExpireDate = table.Column<DateTime>(type: "Date", nullable: true),
                    RemarksArab = table.Column<string>(maxLength: 300, nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BatchNumber = table.Column<string>(maxLength: 100, nullable: true),
                    ConsumerPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DiscountValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DiscountPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AddedDiscountValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AddedDiscountPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    VatValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NetValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockInDetails", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_StockInDetails_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_StockInDetails_Packages_PackageId",
                        column: x => x.PackageId,
                        principalTable: "Packages",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_StockInDetails_StockInHeaders_StockInId",
                        column: x => x.StockInId,
                        principalTable: "StockInHeaders",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "StockInReturnDetails",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    StockInReturnHeaderId = table.Column<int>(nullable: false),
                    StockInHeaderId = table.Column<int>(nullable: true),
                    PurchaseOrderHeaderId = table.Column<int>(nullable: true),
                    Serial = table.Column<int>(nullable: false),
                    ItemId = table.Column<int>(nullable: false),
                    PackageId = table.Column<int>(nullable: false),
                    StockInQuantity = table.Column<int>(nullable: true),
                    Quantity = table.Column<int>(nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BatchNumber = table.Column<string>(maxLength: 100, nullable: true),
                    ConsumerPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ExpireDate = table.Column<DateTime>(type: "Date", nullable: true),
                    Value = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Remarks = table.Column<string>(maxLength: 250, nullable: true),
                    StockInQuantityBonus = table.Column<int>(nullable: true),
                    BonusQuantity = table.Column<int>(nullable: true),
                    DiscountValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DiscountPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AddedDiscountValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AddedDiscountPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    VatValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NetValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockInReturnDetails", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_StockInReturnDetails_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_StockInReturnDetails_Packages_PackageId",
                        column: x => x.PackageId,
                        principalTable: "Packages",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_StockInReturnDetails_PurchaseOrderHeaders_PurchaseOrderHeaderId",
                        column: x => x.PurchaseOrderHeaderId,
                        principalTable: "PurchaseOrderHeaders",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockInReturnDetails_StockInHeaders_StockInHeaderId",
                        column: x => x.StockInHeaderId,
                        principalTable: "StockInHeaders",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockInReturnDetails_StockInReturnHeaders_StockInReturnHeaderId",
                        column: x => x.StockInReturnHeaderId,
                        principalTable: "StockInReturnHeaders",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.InsertData(
                table: "BranchClassifications",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "DocHeaderId", "Hide", "NameArab", "NameEng", "Notes", "UserDesc" },
                values: new object[,]
                {
                    { 1, null, null, null, null, "عادي", "Normal", null, null },
                    { 2, null, null, null, null, "أمانات", "Deposits", null, null }
                });

            migrationBuilder.InsertData(
                table: "CarCostDefs",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "DocHeaderId", "Hide", "NameArab", "NameEng", "Notes", "UserDesc" },
                values: new object[,]
                {
                    { 1, null, null, null, null, "تزويد وقود", "تزويد وقود", null, null },
                    { 2, null, null, null, null, "غيار زيت", "غيار زيت", null, null },
                    { 3, null, null, null, null, "صيانة", "صيانة", null, null },
                    { 4, null, null, null, null, "إصلاح", "إصلاح", null, null },
                    { 5, null, null, null, null, "أخري", "أخري", null, null }
                });

            migrationBuilder.InsertData(
                table: "ClientCategories",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "DocHeaderId", "Hide", "NameArab", "NameEng", "Notes", "UserDesc" },
                values: new object[,]
                {
                    { 1, null, null, null, null, "شركة", "Company", null, null },
                    { 2, null, null, null, null, "صيدلية", "Pharmacy", null, null }
                });

            migrationBuilder.InsertData(
                table: "ClientClaimContents",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "DefaultValue", "DocHeaderId", "Hide", "NameArab", "NameEng", "Notes", "Order", "UserDesc" },
                values: new object[,]
                {
                    { 5, null, null, 0m, null, null, "%ضرائب 1", "%ضرائب 1", null, 5, null },
                    { 3, null, null, 0m, null, null, "ايراد برموتر", "ايراد برموتر", null, 3, null },
                    { 4, null, null, 0m, null, null, "incentive", "incentive", null, 4, null },
                    { 1, null, null, 0m, null, null, "خصم إضافي", "خصم إضافي", null, 1, null },
                    { 2, null, null, 0m, null, null, "خصم ديل", "خصم ديل", null, 2, null }
                });

            migrationBuilder.InsertData(
                table: "ClientSuspendedDefs",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "DocHeaderId", "Hide", "NameArab", "NameEng", "Notes", "UserDesc" },
                values: new object[,]
                {
                    { 1, null, null, null, null, "ممنوع إصدار أوامر", null, null, null },
                    { 2, null, null, null, null, "ممنوع إصدار فواتير حتي لأوامر الشراء المعلقة", null, null, null },
                    { 3, null, null, null, null, "ممنوع كافة المعاملات", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "ContactPersonTypes",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "DocHeaderId", "Hide", "NameArab", "NameEng", "Notes", "UserDesc" },
                values: new object[,]
                {
                    { 1, null, null, null, null, "مندوب", "مندوب", null, null },
                    { 2, null, null, null, null, "تيلى سيلز", "تيلى سيلز", null, null }
                });

            migrationBuilder.InsertData(
                table: "ContractDiscountTypes",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "DocHeaderId", "Hide", "NameArab", "NameEng", "Notes", "UserDesc" },
                values: new object[,]
                {
                    { 6, null, null, null, null, "من إجمالي الإذن بعد الخصم أو الحد الأقصي أيهما أكبر", null, null, null },
                    { 1, null, null, null, null, "من إجمالي الإذن قبل الخصم", null, null, null },
                    { 2, null, null, null, null, "من إجمالي الإذن بعد الخصم", null, null, null },
                    { 3, null, null, null, null, "من إجمالي الإذن قبل الخصم أو الحد الأقصي أيهما أقل", null, null, null },
                    { 4, null, null, null, null, "من إجمالي الإذن قبل الخصم أو الحد الأقصي أيهما أكبر", null, null, null },
                    { 5, null, null, null, null, "من إجمالي الإذن بعد الخصم أو الحد الأقصي أيهما أقل", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "ContractTypes",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "DocHeaderId", "Hide", "NameArab", "NameEng", "Notes", "UserDesc" },
                values: new object[,]
                {
                    { 2, null, null, null, null, "ربع سنوي", "Semi-Annual", null, null },
                    { 3, null, null, null, null, "سنوي", "Annual", null, null },
                    { 1, null, null, null, null, "شهري", "Monthly", null, null }
                });

            migrationBuilder.InsertData(
                table: "Days",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "DocHeaderId", "Hide", "NameArab", "NameEng", "Notes", "UserDesc" },
                values: new object[,]
                {
                    { 1, null, null, null, null, "الأحد", "Sunday", null, null },
                    { 2, null, null, null, null, "الأثنين", "Monday", null, null },
                    { 3, null, null, null, null, "الثلاثاء", "Tuesday", null, null },
                    { 4, null, null, null, null, "الأربعاء", "Wednesday", null, null },
                    { 5, null, null, null, null, "الخميس", "Thursday", null, null },
                    { 6, null, null, null, null, "الجمعة", "Friday", null, null },
                    { 7, null, null, null, null, "السبت", "Saturday", null, null }
                });

            migrationBuilder.InsertData(
                table: "Dealers",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "DocHeaderId", "Hide", "NameArab", "NameEng", "Notes", "UserDesc" },
                values: new object[,]
                {
                    { 1, null, null, null, null, "شركات تأمين", "Insurance Company", null, null },
                    { 2, null, null, null, null, "دكاترة", "Doctors", null, null }
                });

            migrationBuilder.InsertData(
                table: "FlagNatures",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "DocHeaderId", "FlagNatureName", "Hide", "Notes", "UserDesc" },
                values: new object[,]
                {
                    { 2, null, null, null, "متغيرة", null, null, null },
                    { 1, null, null, null, "ثابتة", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "FlagTypes",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "DocHeaderId", "FlagTypeName", "Hide", "Notes", "UserDesc" },
                values: new object[,]
                {
                    { 4, null, null, null, "نعم أم لا", null, null, null },
                    { 3, null, null, null, "تاريخ", null, null, null },
                    { 1, null, null, null, "نص", null, null, null },
                    { 2, null, null, null, "رقم", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "ImportTypes",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "DocHeaderId", "Hide", "NameArab", "NameEng", "Notes", "UserDesc" },
                values: new object[,]
                {
                    { 1, null, null, null, null, "محلى", "Local", null, null },
                    { 2, null, null, null, null, "مستورد", "Imported", null, null },
                    { 3, null, null, null, null, "الكل", "All", null, null }
                });

            migrationBuilder.InsertData(
                table: "ItemFlagDef",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "DocHeaderId", "Hide", "NameArab", "NameEng", "Notes", "UserDesc" },
                values: new object[,]
                {
                    { 6, null, null, null, null, "Pos", null, null, null },
                    { 8, null, null, null, null, "يصرف بنظام النقاط", null, null, null },
                    { 7, null, null, null, null, "Online", null, null, null },
                    { 5, null, null, null, null, "ثلاجة", null, null, null },
                    { 9, null, null, null, null, "يصرف هدايا", null, null, null },
                    { 3, null, null, null, null, "جدول", null, null, null },
                    { 2, null, null, null, null, "لا يتم الترحيل على المخزن", null, null, null },
                    { 1, null, null, null, null, "تحت التصريف", null, null, null },
                    { 4, null, null, null, null, "نواقص", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "ItemTypes",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "DocHeaderId", "Hide", "NameArab", "NameEng", "Notes", "UserDesc" },
                values: new object[,]
                {
                    { 3, null, null, null, null, "مجموعات الأصناف", "SubItems", null, null },
                    { 4, null, null, null, null, "اصناف", "Items", null, null },
                    { 1, null, null, null, null, "قسم رئيسى", "Department", null, null },
                    { 2, null, null, null, null, "قسم فرعى", "MainItems", null, null }
                });

            migrationBuilder.InsertData(
                table: "MessagePortalTypes",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "DocHeaderId", "Hide", "NameArab", "NameEng", "Notes", "UserDesc" },
                values: new object[,]
                {
                    { 1, null, null, null, null, "العملاء", "Clients", null, null },
                    { 2, null, null, null, null, "الموردين", "Suppliers", null, null },
                    { 3, null, null, null, null, "الموظفين", "Employees", null, null }
                });

            migrationBuilder.InsertData(
                table: "OrdersStatusDefs",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "DocHeaderId", "Hide", "Notes", "StateName", "StateType", "UserDesc" },
                values: new object[,]
                {
                    { 1, null, null, null, null, null, "معلق", "حالة أوامر التوريد", null },
                    { 2, null, null, null, null, null, "جارى الصرف", "حالة أوامر التوريد", null },
                    { 3, null, null, null, null, null, "تم الصرف", "حالة أوامر التوريد", null }
                });

            migrationBuilder.InsertData(
                table: "PosFinTransTypes",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "DocHeaderId", "Hide", "Notes", "TransTypeName", "UserDesc" },
                values: new object[,]
                {
                    { 1, null, null, null, null, null, "مبيعات نقدية", null },
                    { 2, null, null, null, null, null, "مبيعات فيزا", null },
                    { 3, null, null, null, null, null, "مبيعات آجل", null },
                    { 4, null, null, null, null, null, "تكلفة مبيعات", null },
                    { 5, null, null, null, null, null, "مصروفات", null },
                    { 6, null, null, null, null, null, "إجمالى الخصومات", null },
                    { 7, null, null, null, null, null, "المبيعات", null }
                });

            migrationBuilder.InsertData(
                table: "ReceiptTypes",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "DocHeaderId", "Hide", "NameArab", "NameEng", "Notes", "UserDesc" },
                values: new object[,]
                {
                    { 2, null, null, null, null, "أمانات", "Deposits", null, null },
                    { 1, null, null, null, null, "عادي", "Ordinary", null, null }
                });

            migrationBuilder.InsertData(
                table: "RequestDefs",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "ApproveDefinitionId", "DetailIds", "DocHeaderId", "Hide", "IsHeader", "Notes", "RequestName_Arab", "RequestName_Eng", "TableName", "TypeName", "UserDesc" },
                values: new object[,]
                {
                    { 1, null, null, 0, "2", null, null, true, null, "PurchaseOrderHeader", "PurchaseOrderHeader", "PurchaseOrderHeaders", "PurchaseOrderHeaderType", null },
                    { 2, null, null, 0, null, null, null, false, null, "PurchaseOrderDetail", "PurchaseOrderDetail", "PurchaseOrderDetails", "PurchaseOrderDetailType", null }
                });

            migrationBuilder.InsertData(
                table: "ReturnReasons",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "DocHeaderId", "Hide", "NameArab", "NameEng", "Notes", "UserDesc" },
                values: new object[,]
                {
                    { 1, null, null, null, null, "منتهي الصلاحية", "Expired", null, null },
                    { 2, null, null, null, null, "تالف", "Damaged", null, null }
                });

            migrationBuilder.InsertData(
                table: "SectionTypes",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "DocHeaderId", "Hide", "NameArab", "NameEng", "Notes", "UserDesc" },
                values: new object[,]
                {
                    { 1, null, null, null, null, "أدوية", "Medicines", null, null },
                    { 2, null, null, null, null, "مستحضرات", "Cosmetics", null, null },
                    { 3, null, null, null, null, "مستلزمات", "Accessories", null, null }
                });

            migrationBuilder.InsertData(
                table: "SupplierClaimContents",
                columns: new[] { "BaseId", "Account", "ActionDate", "ActionType", "DefaultValue", "DocHeaderId", "Hide", "NameArab", "NameEng", "Notes", "Order", "UserDesc" },
                values: new object[,]
                {
                    { 1, null, null, null, 0m, null, null, "خصم إضافي", "خصم إضافي", null, 1, null },
                    { 2, null, null, null, 0m, null, null, "خصم ديل", "خصم ديل", null, 2, null },
                    { 3, null, null, null, 0m, null, null, "ايراد برموتر", "ايراد برموتر", null, 3, null },
                    { 4, null, null, null, 0m, null, null, "incentive", "incentive", null, 4, null },
                    { 5, null, null, null, 0m, null, null, "%ضرائب 1", "%ضرائب 1", null, 5, null },
                    { 6, null, null, null, 1m, null, null, "ضريبة الخصم والإضافة", "ضريبة الخصم والإضافة", null, 6, null }
                });

            migrationBuilder.InsertData(
                table: "SupplierClaimDocTypes",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "DocHeaderId", "Hide", "NameArab", "NameEng", "Notes", "UserDesc" },
                values: new object[,]
                {
                    { 3, null, null, null, null, "مرتجع", "مرتجع", null, null },
                    { 1, null, null, null, null, "فاتورة مورد", "فاتورة مورد", null, null },
                    { 2, null, null, null, null, "كميات لم يتم استلامها", "كميات لم يتم استلامها", null, null }
                });

            migrationBuilder.InsertData(
                table: "SystemUtilities",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "CompanyLogo", "CompanyName", "DocHeaderId", "Hide", "Notes", "UserDesc", "UtilityText", "UtilityValue" },
                values: new object[,]
                {
                    { 10, null, null, null, "ALNOUR", null, null, "الدواء مسعر جبرياً ولا يخضع لرسم الدمغة النسبية طبقاً للمادة (و)المادة 82 من قانون الدمغة رقم 11 لسنة 1980", null, "تسجيل ض ق.م", "54546485" },
                    { 1, null, null, null, "ALNOUR", null, null, null, null, "VAT", "0.14" },
                    { 2, null, null, null, "ALNOUR", null, null, null, null, "CompanyName Ar", "النور" },
                    { 3, null, null, null, "ALNOUR", null, null, null, null, "CompanyName Eng", "ALNOUR" },
                    { 4, null, null, null, "ALNOUR", null, null, null, null, "Company Desc Ar", "شركة مساهمة مصرية" },
                    { 5, null, null, null, "ALNOUR", null, null, null, null, "Company Desc Eng", "Egyptain Joint-Stock Company  " },
                    { 6, null, null, null, "ALNOUR", null, null, null, null, "ايميل", "ahmedayman@outlook.com" },
                    { 7, null, null, null, "ALNOUR", null, null, null, null, "ت", "01008884322" },
                    { 8, null, null, null, "ALNOUR", null, null, null, null, "العنوان", "عباس العقاد - القاهرة" },
                    { 9, null, null, null, "ALNOUR", null, null, null, null, "ملف ضريبي", "5445878/541548545" },
                    { 11, null, null, null, "ALNOUR", null, null, null, null, "للشكاوي", "الاتصال بـ 19973 " },
                    { 12, null, null, null, "ALNOUR", null, null, null, null, "رخصة", "القاهرة 23-26/6/2000" },
                    { 13, null, null, null, "ALNOUR", null, null, null, null, "ClientInvoiceFooter", "لا تعد الفاتورة خالصة السداد إلا بايصال سداد رسمي من الشركة *تسري أحكام القرار الوزاري رقم 499 لسنة 2012" }
                });

            migrationBuilder.InsertData(
                table: "TransactionTypes",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "DocHeaderId", "Hide", "NameArab", "NameEng", "Notes", "TableName", "UserDesc" },
                values: new object[,]
                {
                    { 10, null, null, null, null, "مطالبة العميل", null, null, "ClientClaim", null },
                    { 11, null, null, null, null, "طلب شراء", null, null, "Transfer", null },
                    { 14, null, null, null, null, "طلب شراء مباشر", null, null, "DirectPurchaseOrder", null },
                    { 13, null, null, null, null, "استلام مباشر", null, null, "DirectSell", null },
                    { 9, null, null, null, null, "أمر ارتجاع", null, null, "StockOutReturn", null },
                    { 12, null, null, null, null, "شراء/استلام/فواتير", null, null, "DirectPO_StockIn_Invoice", null },
                    { 8, null, null, null, null, "فاتورة العميل", null, null, "ClientInvoice", null },
                    { 1, null, null, null, null, "أمر شراء", null, null, "PurchaseOrder", null },
                    { 6, null, null, null, null, "أمر بيع", null, null, "SellOrder", null },
                    { 5, null, null, null, null, "مطالبة المورد", null, null, "SupplierClaim", null },
                    { 4, null, null, null, null, "مرتجع أمر الشراء", null, null, "PurchaseOrderReturn", null },
                    { 3, null, null, null, null, "فاتورة المورد", null, null, "SupplierInvoice", null },
                    { 2, null, null, null, null, "اذن استلام", null, null, "StockIn", null },
                    { 7, null, null, null, null, "أمر توريد", null, null, "StockOut", null },
                    { 15, null, null, null, null, "مرتجع اذن استلام", null, null, "StockInReturn", null }
                });

            migrationBuilder.InsertData(
                table: "ClientSubCategories",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "ClientCategoryId", "DocHeaderId", "Hide", "NameArab", "NameEng", "Notes", "UserDesc" },
                values: new object[] { 1, null, null, 2, null, null, "OutDoor", "OutDoor", null, null });

            migrationBuilder.InsertData(
                table: "ClientSubCategories",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "ClientCategoryId", "DocHeaderId", "Hide", "NameArab", "NameEng", "Notes", "UserDesc" },
                values: new object[] { 2, null, null, 2, null, null, "Franchise", "Franchise", null, null });

            migrationBuilder.CreateIndex(
                name: "IX_ActiveIngredientFlagDetails_ActiveIngredientFlagDefId",
                table: "ActiveIngredientFlagDetails",
                column: "ActiveIngredientFlagDefId");

            migrationBuilder.CreateIndex(
                name: "IX_ActiveIngredientFlagDetails_FlagNatureId",
                table: "ActiveIngredientFlagDetails",
                column: "FlagNatureId");

            migrationBuilder.CreateIndex(
                name: "IX_ActiveIngredientFlagTypes_ActiveIngredientFlagDefId",
                table: "ActiveIngredientFlagTypes",
                column: "ActiveIngredientFlagDefId");

            migrationBuilder.CreateIndex(
                name: "IX_ActiveIngredientFlagTypes_ActiveIngredientFlagDetailId",
                table: "ActiveIngredientFlagTypes",
                column: "ActiveIngredientFlagDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_ActiveIngredientFlagTypes_ActiveIngredientId",
                table: "ActiveIngredientFlagTypes",
                column: "ActiveIngredientId");

            migrationBuilder.CreateIndex(
                name: "IX_ActiveIngredientFlagTypes_FlagNatureId",
                table: "ActiveIngredientFlagTypes",
                column: "FlagNatureId");

            migrationBuilder.CreateIndex(
                name: "IX_ActiveIngredientFlagTypes_FlagTypeId",
                table: "ActiveIngredientFlagTypes",
                column: "FlagTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationSettingDetails_FlagMasterId",
                table: "ApplicationSettingDetails",
                column: "FlagMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationSettingDetails_FlagTypeId",
                table: "ApplicationSettingDetails",
                column: "FlagTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationSettingValues_FlagDetailId",
                table: "ApplicationSettingValues",
                column: "FlagDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_BranchContractInfos_BranchId",
                table: "BranchContractInfos",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_Branches_BranchClassificationId",
                table: "Branches",
                column: "BranchClassificationId");

            migrationBuilder.CreateIndex(
                name: "IX_Branches_BranchTypeId",
                table: "Branches",
                column: "BranchTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Branches_CityId",
                table: "Branches",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_Branches_DistrictId",
                table: "Branches",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_BranchStock_BranchId",
                table: "BranchStock",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_CarCosts_CarCostDefId",
                table: "CarCosts",
                column: "CarCostDefId");

            migrationBuilder.CreateIndex(
                name: "IX_CarCosts_TruckId",
                table: "CarCosts",
                column: "TruckId");

            migrationBuilder.CreateIndex(
                name: "IX_Cities_CountryId",
                table: "Cities",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientBranches_BranchId",
                table: "ClientBranches",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientBranches_ClientId",
                table: "ClientBranches",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientClaimDetails_ClientClaimId",
                table: "ClientClaimDetails",
                column: "ClientClaimId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientClaimDetails_ContentTypeId",
                table: "ClientClaimDetails",
                column: "ContentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientClaimDetails_SellOrderId",
                table: "ClientClaimDetails",
                column: "SellOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientClaimDetails_TransactionTypeId",
                table: "ClientClaimDetails",
                column: "TransactionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientClaimHeaders_ClientId",
                table: "ClientClaimHeaders",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientContact_ClientId",
                table: "ClientContact",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientInvoiceDetails_ClientInvoiceHeaderId",
                table: "ClientInvoiceDetails",
                column: "ClientInvoiceHeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientInvoiceDetails_ItemId",
                table: "ClientInvoiceDetails",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientInvoiceDetails_PackageId",
                table: "ClientInvoiceDetails",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientInvoiceHeaders_BranchId",
                table: "ClientInvoiceHeaders",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientInvoiceHeaders_ClientId",
                table: "ClientInvoiceHeaders",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientInvoiceHeaders_ReceiptTypeId",
                table: "ClientInvoiceHeaders",
                column: "ReceiptTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientInvoiceHeaders_SellOrderId",
                table: "ClientInvoiceHeaders",
                column: "SellOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientItemPrices_ClientId",
                table: "ClientItemPrices",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientItemPrices_ImportTypeId",
                table: "ClientItemPrices",
                column: "ImportTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientItemPrices_ItemTypeId",
                table: "ClientItemPrices",
                column: "ItemTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientItemQuotas_ClientId",
                table: "ClientItemQuotas",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientItemQuotas_ItemId",
                table: "ClientItemQuotas",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientRequestedItems_ClientId",
                table: "ClientRequestedItems",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientRequestedItems_ItemId",
                table: "ClientRequestedItems",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_Clients_CityId",
                table: "Clients",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_Clients_ClientCategoryId",
                table: "Clients",
                column: "ClientCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Clients_ClientSubCategoryId",
                table: "Clients",
                column: "ClientSubCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Clients_ContractDiscountType",
                table: "Clients",
                column: "ContractDiscountType");

            migrationBuilder.CreateIndex(
                name: "IX_Clients_ContractTypeId",
                table: "Clients",
                column: "ContractTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Clients_DealerId",
                table: "Clients",
                column: "DealerId");

            migrationBuilder.CreateIndex(
                name: "IX_Clients_DistrictId",
                table: "Clients",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_Clients_Suspended",
                table: "Clients",
                column: "Suspended");

            migrationBuilder.CreateIndex(
                name: "IX_Clients_TrafficLineId",
                table: "Clients",
                column: "TrafficLineId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientSubCategories_ClientCategoryId",
                table: "ClientSubCategories",
                column: "ClientCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Companies_CityId",
                table: "Companies",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_Companies_CountryId",
                table: "Companies",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_DataTemps_TransactionTypeId",
                table: "DataTemps",
                column: "TransactionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_DistributionCycles_DayId",
                table: "DistributionCycles",
                column: "DayId");

            migrationBuilder.CreateIndex(
                name: "IX_DistributionCycles_TrafficLineId",
                table: "DistributionCycles",
                column: "TrafficLineId");

            migrationBuilder.CreateIndex(
                name: "IX_DistributionCycles_TruckId",
                table: "DistributionCycles",
                column: "TruckId");

            migrationBuilder.CreateIndex(
                name: "IX_Districts_CityId",
                table: "Districts",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_DistrictTrucks_DistrictId",
                table: "DistrictTrucks",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_DistrictTrucks_TruckId",
                table: "DistrictTrucks",
                column: "TruckId");

            migrationBuilder.CreateIndex(
                name: "IX_DocDetails_HeaderId",
                table: "DocDetails",
                column: "HeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_DocHeaders_TransactionTypeId",
                table: "DocHeaders",
                column: "TransactionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_FormsTemps_TransactionTypeId",
                table: "FormsTemps",
                column: "TransactionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemActiveingreds_ActiveIngId",
                table: "ItemActiveingreds",
                column: "ActiveIngId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemActiveingreds_ItemId",
                table: "ItemActiveingreds",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemCosts_BranchId",
                table: "ItemCosts",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemCosts_ItemId",
                table: "ItemCosts",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemCurrentBalances_BranchId",
                table: "ItemCurrentBalances",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemCurrentBalances_ItemId",
                table: "ItemCurrentBalances",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemCurrentBalances_PackageId",
                table: "ItemCurrentBalances",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemDiscounts_ItemId",
                table: "ItemDiscounts",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemDiscounts_TradeTypeId",
                table: "ItemDiscounts",
                column: "TradeTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemFlag_FlagId",
                table: "ItemFlag",
                column: "FlagId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemFlag_ItemId",
                table: "ItemFlag",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemFlagDetails_FlagTypeId",
                table: "ItemFlagDetails",
                column: "FlagTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemFlagDetails_ItemFlagMasterId",
                table: "ItemFlagDetails",
                column: "ItemFlagMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemFlagMasters_FlagNatureId",
                table: "ItemFlagMasters",
                column: "FlagNatureId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemFlagValues_ItemFlagDetailId",
                table: "ItemFlagValues",
                column: "ItemFlagDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemFlagValues_ItemId",
                table: "ItemFlagValues",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemOpenBalances_BranchId",
                table: "ItemOpenBalances",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemOpenBalances_ItemId",
                table: "ItemOpenBalances",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemOpenBalances_PackageId",
                table: "ItemOpenBalances",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemPriceHistories_ItemId",
                table: "ItemPriceHistories",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_BuyMainPackageId",
                table: "Items",
                column: "BuyMainPackageId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_BuySubPackageId",
                table: "Items",
                column: "BuySubPackageId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_BuyTradeTypeId",
                table: "Items",
                column: "BuyTradeTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_HowToUseId",
                table: "Items",
                column: "HowToUseId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_ImportTypeId",
                table: "Items",
                column: "ImportTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_MainItemId",
                table: "Items",
                column: "MainItemId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_MedicineFormId",
                table: "Items",
                column: "MedicineFormId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_ScientificGroupId",
                table: "Items",
                column: "ScientificGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_SectionId",
                table: "Items",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_SellMainPackageId",
                table: "Items",
                column: "SellMainPackageId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_SellSubPackageId",
                table: "Items",
                column: "SellSubPackageId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_SellTradeTypeId",
                table: "Items",
                column: "SellTradeTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_SubItemId",
                table: "Items",
                column: "SubItemId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_VendorId",
                table: "Items",
                column: "VendorId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemsStockAreas_ItemId",
                table: "ItemsStockAreas",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemsStockAreas_StockAreaId",
                table: "ItemsStockAreas",
                column: "StockAreaId");

            migrationBuilder.CreateIndex(
                name: "IX_MainItemFlagDefs_FlagNatureId",
                table: "MainItemFlagDefs",
                column: "FlagNatureId");

            migrationBuilder.CreateIndex(
                name: "IX_MainItemFlagDefs_FlagTypeId",
                table: "MainItemFlagDefs",
                column: "FlagTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_MainItemFlagDetails_FlagNatureId",
                table: "MainItemFlagDetails",
                column: "FlagNatureId");

            migrationBuilder.CreateIndex(
                name: "IX_MainItemFlagDetails_FlagTypeId",
                table: "MainItemFlagDetails",
                column: "FlagTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_MainItemFlagDetails_MainItemFlagDefId",
                table: "MainItemFlagDetails",
                column: "MainItemFlagDefId");

            migrationBuilder.CreateIndex(
                name: "IX_MainItemFlagTypes_FlagNatureId",
                table: "MainItemFlagTypes",
                column: "FlagNatureId");

            migrationBuilder.CreateIndex(
                name: "IX_MainItemFlagTypes_FlagTypeId",
                table: "MainItemFlagTypes",
                column: "FlagTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_MainItemFlagTypes_MainItemFlagDefId",
                table: "MainItemFlagTypes",
                column: "MainItemFlagDefId");

            migrationBuilder.CreateIndex(
                name: "IX_MainItemFlagTypes_MainItemFlagDetailId",
                table: "MainItemFlagTypes",
                column: "MainItemFlagDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_MainItemFlagTypes_MainItemId",
                table: "MainItemFlagTypes",
                column: "MainItemId");

            migrationBuilder.CreateIndex(
                name: "IX_MessagePortal_MessagePortalTypeId",
                table: "MessagePortal",
                column: "MessagePortalTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PharmacyGlobalTransferHeaders_ShipmentTypeId",
                table: "PharmacyGlobalTransferHeaders",
                column: "ShipmentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PharmacyGlobalTransferHeaders_TransferOrderStatusId",
                table: "PharmacyGlobalTransferHeaders",
                column: "TransferOrderStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_PharmacyGlobalTransferOrderDetails_ItemId",
                table: "PharmacyGlobalTransferOrderDetails",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_PharmacyGlobalTransferOrderDetails_PharmacyGlobalTransferHeaderId",
                table: "PharmacyGlobalTransferOrderDetails",
                column: "PharmacyGlobalTransferHeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_PharmacyTransferOrderStockInDetails_ItemId",
                table: "PharmacyTransferOrderStockInDetails",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_PharmacyTransferOrderStockInDetails_PackageId",
                table: "PharmacyTransferOrderStockInDetails",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_PharmacyTransferOrderStockInDetails_PharmacyTransferOrderStockInHeaderId",
                table: "PharmacyTransferOrderStockInDetails",
                column: "PharmacyTransferOrderStockInHeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_PharmacyTransferOrderStockInHeaders_BranchId",
                table: "PharmacyTransferOrderStockInHeaders",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_PharmacyTransferOrderStockInHeaders_BranchStockId",
                table: "PharmacyTransferOrderStockInHeaders",
                column: "BranchStockId");

            migrationBuilder.CreateIndex(
                name: "IX_PharmacyTransferOrderStockInHeaders_ClientId",
                table: "PharmacyTransferOrderStockInHeaders",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_PharmacyTransferOrderStockInHeaders_PharmacyGlobalTransferHeaderId",
                table: "PharmacyTransferOrderStockInHeaders",
                column: "PharmacyGlobalTransferHeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_PharmacyTransferOrderStockInHeaders_SellOrderId",
                table: "PharmacyTransferOrderStockInHeaders",
                column: "SellOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_PharmacyTransferOrderStockInHeaders_TransactionTypeId",
                table: "PharmacyTransferOrderStockInHeaders",
                column: "TransactionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PharmaReplenishmentDetail_ItemId",
                table: "PharmaReplenishmentDetail",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_PharmaReplenishmentDetail_PurchaseOrderId",
                table: "PharmaReplenishmentDetail",
                column: "PurchaseOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_PharmaReplenishmentDetail_ReplenishmentId",
                table: "PharmaReplenishmentDetail",
                column: "ReplenishmentId");

            migrationBuilder.CreateIndex(
                name: "IX_PharmaReplenishmentDetail_SupplierId",
                table: "PharmaReplenishmentDetail",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_PosFinTransactions_BranchId",
                table: "PosFinTransactions",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_PosFinTransactions_PosTransTypeId",
                table: "PosFinTransactions",
                column: "PosTransTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PosStockIns_BranchId",
                table: "PosStockIns",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_PosStockIns_FromBranchId",
                table: "PosStockIns",
                column: "FromBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_PosStockIns_SectionTypeId",
                table: "PosStockIns",
                column: "SectionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderDetails_ItemId",
                table: "PurchaseOrderDetails",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderDetails_PackageId",
                table: "PurchaseOrderDetails",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderDetails_PurchaseOrderId",
                table: "PurchaseOrderDetails",
                column: "PurchaseOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderDetailsB_ItemId",
                table: "PurchaseOrderDetailsB",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderDetailsB_PackageId",
                table: "PurchaseOrderDetailsB",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderDetailsB_PurchaseOrderId",
                table: "PurchaseOrderDetailsB",
                column: "PurchaseOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderHeaders_BranchId",
                table: "PurchaseOrderHeaders",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderHeaders_BranchStockId",
                table: "PurchaseOrderHeaders",
                column: "BranchStockId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderHeaders_CustomerId",
                table: "PurchaseOrderHeaders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderHeaders_ReceiptTypeId",
                table: "PurchaseOrderHeaders",
                column: "ReceiptTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderHeaders_ShipmentTypeId",
                table: "PurchaseOrderHeaders",
                column: "ShipmentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderHeaders_StatusId",
                table: "PurchaseOrderHeaders",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderHeaders_SupplierId",
                table: "PurchaseOrderHeaders",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderHeadersB_BranchId",
                table: "PurchaseOrderHeadersB",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderHeadersB_BranchStockId",
                table: "PurchaseOrderHeadersB",
                column: "BranchStockId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderHeadersB_CustomerId",
                table: "PurchaseOrderHeadersB",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderHeadersB_ShipmentTypeId",
                table: "PurchaseOrderHeadersB",
                column: "ShipmentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderHeadersB_StatusId",
                table: "PurchaseOrderHeadersB",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderHeadersB_SupplierId",
                table: "PurchaseOrderHeadersB",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderReturnDetails_ItemId",
                table: "PurchaseOrderReturnDetails",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderReturnDetails_PackageId",
                table: "PurchaseOrderReturnDetails",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderReturnDetails_PoReturnId",
                table: "PurchaseOrderReturnDetails",
                column: "PoReturnId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderReturnHeaders_BranchId",
                table: "PurchaseOrderReturnHeaders",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderReturnHeaders_BranchStockId",
                table: "PurchaseOrderReturnHeaders",
                column: "BranchStockId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderReturnHeaders_PurchaseOrderId",
                table: "PurchaseOrderReturnHeaders",
                column: "PurchaseOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderReturnHeaders_ReturnReasonId",
                table: "PurchaseOrderReturnHeaders",
                column: "ReturnReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderReturnHeaders_SupplierId",
                table: "PurchaseOrderReturnHeaders",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_Requests_MasterRequestId",
                table: "Requests",
                column: "MasterRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_Requests_RequestDefId",
                table: "Requests",
                column: "RequestDefId");

            migrationBuilder.CreateIndex(
                name: "IX_SectionFlagDef_FlagNatureId",
                table: "SectionFlagDef",
                column: "FlagNatureId");

            migrationBuilder.CreateIndex(
                name: "IX_SectionFlagDef_FlagTypeId",
                table: "SectionFlagDef",
                column: "FlagTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SectionFlagDetails_FlagNatureId",
                table: "SectionFlagDetails",
                column: "FlagNatureId");

            migrationBuilder.CreateIndex(
                name: "IX_SectionFlagDetails_FlagTypeId",
                table: "SectionFlagDetails",
                column: "FlagTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SectionFlagDetails_SectionFlagDefId",
                table: "SectionFlagDetails",
                column: "SectionFlagDefId");

            migrationBuilder.CreateIndex(
                name: "IX_SectionFlagTypes_FlagNatureId",
                table: "SectionFlagTypes",
                column: "FlagNatureId");

            migrationBuilder.CreateIndex(
                name: "IX_SectionFlagTypes_FlagTypeId",
                table: "SectionFlagTypes",
                column: "FlagTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SectionFlagTypes_SectionFlagDefId",
                table: "SectionFlagTypes",
                column: "SectionFlagDefId");

            migrationBuilder.CreateIndex(
                name: "IX_SectionFlagTypes_SectionFlagDetailId",
                table: "SectionFlagTypes",
                column: "SectionFlagDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_SectionFlagTypes_SectionId",
                table: "SectionFlagTypes",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_SectionMainItems_MainItemId",
                table: "SectionMainItems",
                column: "MainItemId");

            migrationBuilder.CreateIndex(
                name: "IX_SectionMainItems_SectionId",
                table: "SectionMainItems",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_SectionMainSubItems_MainItemId",
                table: "SectionMainSubItems",
                column: "MainItemId");

            migrationBuilder.CreateIndex(
                name: "IX_SectionMainSubItems_SectionId",
                table: "SectionMainSubItems",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_SectionMainSubItems_SubItemId",
                table: "SectionMainSubItems",
                column: "SubItemId");

            migrationBuilder.CreateIndex(
                name: "IX_Sections_SectionTypeId",
                table: "Sections",
                column: "SectionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SellOrderBonusLevels_ItemId",
                table: "SellOrderBonusLevels",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_SellOrderDetails_ItemId",
                table: "SellOrderDetails",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_SellOrderDetails_PackageId",
                table: "SellOrderDetails",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_SellOrderDetails_SellOrderId",
                table: "SellOrderDetails",
                column: "SellOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_SellOrderHeaders_BranchId",
                table: "SellOrderHeaders",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_SellOrderHeaders_BranchStockId",
                table: "SellOrderHeaders",
                column: "BranchStockId");

            migrationBuilder.CreateIndex(
                name: "IX_SellOrderHeaders_ClientId",
                table: "SellOrderHeaders",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_SellOrderHeaders_OrdersStatusDefId",
                table: "SellOrderHeaders",
                column: "OrdersStatusDefId");

            migrationBuilder.CreateIndex(
                name: "IX_SellOrderHeaders_ReceiptTypeId",
                table: "SellOrderHeaders",
                column: "ReceiptTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SellOrderHeaders_ShipmentTypeId",
                table: "SellOrderHeaders",
                column: "ShipmentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SellOrderHeaders_StatusId",
                table: "SellOrderHeaders",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_StockInDetails_ItemId",
                table: "StockInDetails",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_StockInDetails_PackageId",
                table: "StockInDetails",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_StockInDetails_StockInId",
                table: "StockInDetails",
                column: "StockInId");

            migrationBuilder.CreateIndex(
                name: "IX_StockInDetailsB_ItemId",
                table: "StockInDetailsB",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_StockInDetailsB_PackageId",
                table: "StockInDetailsB",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_StockInDetailsB_StockInId",
                table: "StockInDetailsB",
                column: "StockInId");

            migrationBuilder.CreateIndex(
                name: "IX_StockInHeaders_BranchId",
                table: "StockInHeaders",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_StockInHeaders_BranchStockId",
                table: "StockInHeaders",
                column: "BranchStockId");

            migrationBuilder.CreateIndex(
                name: "IX_StockInHeaders_PurchaseOrderId",
                table: "StockInHeaders",
                column: "PurchaseOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_StockInHeaders_ReceiptTypeId",
                table: "StockInHeaders",
                column: "ReceiptTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_StockInHeaders_StockOutHeaderId",
                table: "StockInHeaders",
                column: "StockOutHeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_StockInHeaders_SupplierId",
                table: "StockInHeaders",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_StockInHeaders_TransactionTypeId",
                table: "StockInHeaders",
                column: "TransactionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_StockInHeaders_TransferOrderId",
                table: "StockInHeaders",
                column: "TransferOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_StockInHeadersB_BranchId",
                table: "StockInHeadersB",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_StockInHeadersB_BranchStockId",
                table: "StockInHeadersB",
                column: "BranchStockId");

            migrationBuilder.CreateIndex(
                name: "IX_StockInHeadersB_SupplierId",
                table: "StockInHeadersB",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_StockInReturnDetails_ItemId",
                table: "StockInReturnDetails",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_StockInReturnDetails_PackageId",
                table: "StockInReturnDetails",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_StockInReturnDetails_PurchaseOrderHeaderId",
                table: "StockInReturnDetails",
                column: "PurchaseOrderHeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_StockInReturnDetails_StockInHeaderId",
                table: "StockInReturnDetails",
                column: "StockInHeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_StockInReturnDetails_StockInReturnHeaderId",
                table: "StockInReturnDetails",
                column: "StockInReturnHeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_StockInReturnHeaders_BranchId",
                table: "StockInReturnHeaders",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_StockInReturnHeaders_BranchStockId",
                table: "StockInReturnHeaders",
                column: "BranchStockId");

            migrationBuilder.CreateIndex(
                name: "IX_StockInReturnHeaders_ReceiptTypeId",
                table: "StockInReturnHeaders",
                column: "ReceiptTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_StockInReturnHeaders_ReturnReasonId",
                table: "StockInReturnHeaders",
                column: "ReturnReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_StockInReturnHeaders_SupplierId",
                table: "StockInReturnHeaders",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_StockOutDetails_ItemId",
                table: "StockOutDetails",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_StockOutDetails_PackageId",
                table: "StockOutDetails",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_StockOutDetails_StockOutHeaderId",
                table: "StockOutDetails",
                column: "StockOutHeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_StockOutHeaders_BranchId",
                table: "StockOutHeaders",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_StockOutHeaders_BranchStockId",
                table: "StockOutHeaders",
                column: "BranchStockId");

            migrationBuilder.CreateIndex(
                name: "IX_StockOutHeaders_ClientId",
                table: "StockOutHeaders",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_StockOutHeaders_ReceiptTypeId",
                table: "StockOutHeaders",
                column: "ReceiptTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_StockOutHeaders_SellOrderId",
                table: "StockOutHeaders",
                column: "SellOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_StockOutHeaders_TransactionTypeId",
                table: "StockOutHeaders",
                column: "TransactionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_StockOutHeaders_TransferOrderId",
                table: "StockOutHeaders",
                column: "TransferOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_StockOutReturnDetails_ItemId",
                table: "StockOutReturnDetails",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_StockOutReturnDetails_PackageId",
                table: "StockOutReturnDetails",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_StockOutReturnDetails_StockOutHeaderId",
                table: "StockOutReturnDetails",
                column: "StockOutHeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_StockOutReturnDetails_StockOutReturnHeaderId",
                table: "StockOutReturnDetails",
                column: "StockOutReturnHeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_StockOutReturnHeaders_BranchId",
                table: "StockOutReturnHeaders",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_StockOutReturnHeaders_BranchStockId",
                table: "StockOutReturnHeaders",
                column: "BranchStockId");

            migrationBuilder.CreateIndex(
                name: "IX_StockOutReturnHeaders_ClientId",
                table: "StockOutReturnHeaders",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_StockOutReturnHeaders_ReceiptTypeId",
                table: "StockOutReturnHeaders",
                column: "ReceiptTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_StockOutReturnHeaders_TransactionTypeId",
                table: "StockOutReturnHeaders",
                column: "TransactionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_StockOutReviews_ItemId",
                table: "StockOutReviews",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_StockOutReviews_PackageId",
                table: "StockOutReviews",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_StockOutReviews_StockOutHeaderId",
                table: "StockOutReviews",
                column: "StockOutHeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_SubItemFlagDef_FlagNatureId",
                table: "SubItemFlagDef",
                column: "FlagNatureId");

            migrationBuilder.CreateIndex(
                name: "IX_SubItemFlagDef_FlagTypeId",
                table: "SubItemFlagDef",
                column: "FlagTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SubItemFlagDetails_FlagNatureId",
                table: "SubItemFlagDetails",
                column: "FlagNatureId");

            migrationBuilder.CreateIndex(
                name: "IX_SubItemFlagDetails_FlagTypeId",
                table: "SubItemFlagDetails",
                column: "FlagTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SubItemFlagDetails_SubItemFlagDefId",
                table: "SubItemFlagDetails",
                column: "SubItemFlagDefId");

            migrationBuilder.CreateIndex(
                name: "IX_SubItemFlagTypes_FlagNatureId",
                table: "SubItemFlagTypes",
                column: "FlagNatureId");

            migrationBuilder.CreateIndex(
                name: "IX_SubItemFlagTypes_FlagTypeId",
                table: "SubItemFlagTypes",
                column: "FlagTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SubItemFlagTypes_SubItemFlagDefId",
                table: "SubItemFlagTypes",
                column: "SubItemFlagDefId");

            migrationBuilder.CreateIndex(
                name: "IX_SubItemFlagTypes_SubItemFlagDetailId",
                table: "SubItemFlagTypes",
                column: "SubItemFlagDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_SubItemFlagTypes_SubItemId",
                table: "SubItemFlagTypes",
                column: "SubItemId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierClaimDetails_ContentTypeId",
                table: "SupplierClaimDetails",
                column: "ContentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierClaimDetails_PurchaseOrderId",
                table: "SupplierClaimDetails",
                column: "PurchaseOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierClaimDetails_SupplierClaimDocTypeId",
                table: "SupplierClaimDetails",
                column: "SupplierClaimDocTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierClaimDetails_SupplierClaimId",
                table: "SupplierClaimDetails",
                column: "SupplierClaimId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierClaimHeaders_SupplierId",
                table: "SupplierClaimHeaders",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierContractInfos_SupplierId",
                table: "SupplierContractInfos",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierInvoiceDetails_InvoiceHeaderId",
                table: "SupplierInvoiceDetails",
                column: "InvoiceHeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierInvoiceDetails_ItemId",
                table: "SupplierInvoiceDetails",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierInvoiceDetails_PackageId",
                table: "SupplierInvoiceDetails",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierInvoiceDetails_TransactionTypeId",
                table: "SupplierInvoiceDetails",
                column: "TransactionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierInvoiceDiscounts_SupplierId",
                table: "SupplierInvoiceDiscounts",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierInvoiceHeaders_BranchId",
                table: "SupplierInvoiceHeaders",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierInvoiceHeaders_PurchaseOrderId",
                table: "SupplierInvoiceHeaders",
                column: "PurchaseOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierInvoiceHeaders_ReceiptTypeId",
                table: "SupplierInvoiceHeaders",
                column: "ReceiptTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierInvoiceHeaders_SupplierId",
                table: "SupplierInvoiceHeaders",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierItemDiscounts_ItemId",
                table: "SupplierItemDiscounts",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierItemDiscounts_PackageId",
                table: "SupplierItemDiscounts",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierItemDiscounts_SupplierId",
                table: "SupplierItemDiscounts",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierItemPrices_ItemId",
                table: "SupplierItemPrices",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierItemPrices_SupplierId",
                table: "SupplierItemPrices",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierItems_ItemId",
                table: "SupplierItems",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierItems_SupplierId",
                table: "SupplierItems",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierItems_SupplyPeriodTypeId",
                table: "SupplierItems",
                column: "SupplyPeriodTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_CityId",
                table: "Suppliers",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_ContactPersonTypeId",
                table: "Suppliers",
                column: "ContactPersonTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_CountryId",
                table: "Suppliers",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_CreditPaymentDefId",
                table: "Suppliers",
                column: "CreditPaymentDefId");

            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_ShipmentTypeId",
                table: "Suppliers",
                column: "ShipmentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_SupplierCategoryId",
                table: "Suppliers",
                column: "SupplierCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_TradePolicyId",
                table: "Suppliers",
                column: "TradePolicyId");

            migrationBuilder.CreateIndex(
                name: "IX_TrafficLines_DistrictId",
                table: "TrafficLines",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_TransferOrderDetails_ItemId",
                table: "TransferOrderDetails",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_TransferOrderDetails_TransferOrderId",
                table: "TransferOrderDetails",
                column: "TransferOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_TransferOrderHeaders_ReceiptTypeId",
                table: "TransferOrderHeaders",
                column: "ReceiptTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_TransferOrderHeaders_ShipmentTypeId",
                table: "TransferOrderHeaders",
                column: "ShipmentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_TransferOrderHeaders_TransferOrderStatusId",
                table: "TransferOrderHeaders",
                column: "TransferOrderStatusId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ActiveIngredientFlagTypes");

            migrationBuilder.DropTable(
                name: "ApplicationSettingValues");

            migrationBuilder.DropTable(
                name: "BranchContractInfos");

            migrationBuilder.DropTable(
                name: "CarCosts");

            migrationBuilder.DropTable(
                name: "ClientBranches");

            migrationBuilder.DropTable(
                name: "ClientClaimDetails");

            migrationBuilder.DropTable(
                name: "ClientContact");

            migrationBuilder.DropTable(
                name: "ClientInvoiceDetails");

            migrationBuilder.DropTable(
                name: "ClientItemPrices");

            migrationBuilder.DropTable(
                name: "ClientItemQuotas");

            migrationBuilder.DropTable(
                name: "ClientRequestedItems");

            migrationBuilder.DropTable(
                name: "Companies");

            migrationBuilder.DropTable(
                name: "CriticalLogs");

            migrationBuilder.DropTable(
                name: "CRMCallers");

            migrationBuilder.DropTable(
                name: "DataTemps");

            migrationBuilder.DropTable(
                name: "DistributionCycles");

            migrationBuilder.DropTable(
                name: "DistrictTrucks");

            migrationBuilder.DropTable(
                name: "DocDetails");

            migrationBuilder.DropTable(
                name: "DoctorGrades");

            migrationBuilder.DropTable(
                name: "FormsTemps");

            migrationBuilder.DropTable(
                name: "ItemActiveingreds");

            migrationBuilder.DropTable(
                name: "ItemCosts");

            migrationBuilder.DropTable(
                name: "ItemCurrentBalances");

            migrationBuilder.DropTable(
                name: "ItemDiscounts");

            migrationBuilder.DropTable(
                name: "ItemFlag");

            migrationBuilder.DropTable(
                name: "ItemFlagValues");

            migrationBuilder.DropTable(
                name: "ItemOpenBalances");

            migrationBuilder.DropTable(
                name: "ItemPriceHistories");

            migrationBuilder.DropTable(
                name: "ItemsStockAreas");

            migrationBuilder.DropTable(
                name: "Logs");

            migrationBuilder.DropTable(
                name: "MainItemFlagTypes");

            migrationBuilder.DropTable(
                name: "Menus");

            migrationBuilder.DropTable(
                name: "MessagePortal");

            migrationBuilder.DropTable(
                name: "PharmacyGlobalTransferOrderDetails");

            migrationBuilder.DropTable(
                name: "PharmacyTransferOrderStockInDetails");

            migrationBuilder.DropTable(
                name: "PharmaReplenishmentDetail");

            migrationBuilder.DropTable(
                name: "PosFinTransactions");

            migrationBuilder.DropTable(
                name: "PosStockIns");

            migrationBuilder.DropTable(
                name: "PurchaseOrderDetails");

            migrationBuilder.DropTable(
                name: "PurchaseOrderDetailsB");

            migrationBuilder.DropTable(
                name: "PurchaseOrderReturnDetails");

            migrationBuilder.DropTable(
                name: "Requests");

            migrationBuilder.DropTable(
                name: "SectionFlagTypes");

            migrationBuilder.DropTable(
                name: "SectionMainItems");

            migrationBuilder.DropTable(
                name: "SectionMainSubItems");

            migrationBuilder.DropTable(
                name: "SellOrderBonusLevels");

            migrationBuilder.DropTable(
                name: "SellOrderDetails");

            migrationBuilder.DropTable(
                name: "SocialInsurances");

            migrationBuilder.DropTable(
                name: "StockInDetails");

            migrationBuilder.DropTable(
                name: "StockInDetailsB");

            migrationBuilder.DropTable(
                name: "StockInReturnDetails");

            migrationBuilder.DropTable(
                name: "StockOutDetails");

            migrationBuilder.DropTable(
                name: "StockOutReturnDetails");

            migrationBuilder.DropTable(
                name: "StockOutReviews");

            migrationBuilder.DropTable(
                name: "SubItemFlagTypes");

            migrationBuilder.DropTable(
                name: "SupplierClaimDetails");

            migrationBuilder.DropTable(
                name: "SupplierContractInfos");

            migrationBuilder.DropTable(
                name: "SupplierInvoiceDetails");

            migrationBuilder.DropTable(
                name: "SupplierInvoiceDiscounts");

            migrationBuilder.DropTable(
                name: "SupplierItemDiscounts");

            migrationBuilder.DropTable(
                name: "SupplierItemPrices");

            migrationBuilder.DropTable(
                name: "SupplierItems");

            migrationBuilder.DropTable(
                name: "SystemUtilities");

            migrationBuilder.DropTable(
                name: "TransferOrderDetails");

            migrationBuilder.DropTable(
                name: "ActiveIngredientFlagDetails");

            migrationBuilder.DropTable(
                name: "ApplicationSettingDetails");

            migrationBuilder.DropTable(
                name: "CarCostDefs");

            migrationBuilder.DropTable(
                name: "ClientClaimHeaders");

            migrationBuilder.DropTable(
                name: "ClientClaimContents");

            migrationBuilder.DropTable(
                name: "ClientInvoiceHeaders");

            migrationBuilder.DropTable(
                name: "ItemTypes");

            migrationBuilder.DropTable(
                name: "Days");

            migrationBuilder.DropTable(
                name: "Trucks");

            migrationBuilder.DropTable(
                name: "DocHeaders");

            migrationBuilder.DropTable(
                name: "ActiveIngredients");

            migrationBuilder.DropTable(
                name: "ItemFlagDef");

            migrationBuilder.DropTable(
                name: "ItemFlagDetails");

            migrationBuilder.DropTable(
                name: "MainItemFlagDetails");

            migrationBuilder.DropTable(
                name: "MessagePortalTypes");

            migrationBuilder.DropTable(
                name: "PharmacyTransferOrderStockInHeaders");

            migrationBuilder.DropTable(
                name: "PharmaReplenishmentHeader");

            migrationBuilder.DropTable(
                name: "PosFinTransTypes");

            migrationBuilder.DropTable(
                name: "PurchaseOrderHeadersB");

            migrationBuilder.DropTable(
                name: "PurchaseOrderReturnHeaders");

            migrationBuilder.DropTable(
                name: "RequestDefs");

            migrationBuilder.DropTable(
                name: "SectionFlagDetails");

            migrationBuilder.DropTable(
                name: "StockInHeadersB");

            migrationBuilder.DropTable(
                name: "StockInHeaders");

            migrationBuilder.DropTable(
                name: "StockInReturnHeaders");

            migrationBuilder.DropTable(
                name: "StockOutReturnHeaders");

            migrationBuilder.DropTable(
                name: "SubItemFlagDetails");

            migrationBuilder.DropTable(
                name: "SupplierClaimContents");

            migrationBuilder.DropTable(
                name: "SupplierClaimDocTypes");

            migrationBuilder.DropTable(
                name: "SupplierClaimHeaders");

            migrationBuilder.DropTable(
                name: "SupplierInvoiceHeaders");

            migrationBuilder.DropTable(
                name: "SupplyPeriodTypes");

            migrationBuilder.DropTable(
                name: "Items");

            migrationBuilder.DropTable(
                name: "ActiveIngredientFlagDefs");

            migrationBuilder.DropTable(
                name: "ApplicationSettingMasters");

            migrationBuilder.DropTable(
                name: "ItemFlagMasters");

            migrationBuilder.DropTable(
                name: "MainItemFlagDefs");

            migrationBuilder.DropTable(
                name: "PharmacyGlobalTransferHeaders");

            migrationBuilder.DropTable(
                name: "SectionFlagDef");

            migrationBuilder.DropTable(
                name: "StockOutHeaders");

            migrationBuilder.DropTable(
                name: "ReturnReasons");

            migrationBuilder.DropTable(
                name: "SubItemFlagDef");

            migrationBuilder.DropTable(
                name: "PurchaseOrderHeaders");

            migrationBuilder.DropTable(
                name: "Packages");

            migrationBuilder.DropTable(
                name: "TradeTypes");

            migrationBuilder.DropTable(
                name: "HowToUses");

            migrationBuilder.DropTable(
                name: "ImportTypes");

            migrationBuilder.DropTable(
                name: "MainItems");

            migrationBuilder.DropTable(
                name: "MedicineForms");

            migrationBuilder.DropTable(
                name: "ScientificGroups");

            migrationBuilder.DropTable(
                name: "Sections");

            migrationBuilder.DropTable(
                name: "SubItems");

            migrationBuilder.DropTable(
                name: "Vendors");

            migrationBuilder.DropTable(
                name: "SellOrderHeaders");

            migrationBuilder.DropTable(
                name: "TransactionTypes");

            migrationBuilder.DropTable(
                name: "TransferOrderHeaders");

            migrationBuilder.DropTable(
                name: "FlagNatures");

            migrationBuilder.DropTable(
                name: "FlagTypes");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Suppliers");

            migrationBuilder.DropTable(
                name: "SectionTypes");

            migrationBuilder.DropTable(
                name: "BranchStock");

            migrationBuilder.DropTable(
                name: "Clients");

            migrationBuilder.DropTable(
                name: "OrdersStatusDefs");

            migrationBuilder.DropTable(
                name: "Statuses");

            migrationBuilder.DropTable(
                name: "ReceiptTypes");

            migrationBuilder.DropTable(
                name: "TransferOrderStatuses");

            migrationBuilder.DropTable(
                name: "ContactPersonTypes");

            migrationBuilder.DropTable(
                name: "CreditPaymentDefs");

            migrationBuilder.DropTable(
                name: "ShipmentTypes");

            migrationBuilder.DropTable(
                name: "SupplierCategories");

            migrationBuilder.DropTable(
                name: "TradePolicies");

            migrationBuilder.DropTable(
                name: "Branches");

            migrationBuilder.DropTable(
                name: "ClientSubCategories");

            migrationBuilder.DropTable(
                name: "ContractDiscountTypes");

            migrationBuilder.DropTable(
                name: "ContractTypes");

            migrationBuilder.DropTable(
                name: "Dealers");

            migrationBuilder.DropTable(
                name: "ClientSuspendedDefs");

            migrationBuilder.DropTable(
                name: "TrafficLines");

            migrationBuilder.DropTable(
                name: "BranchClassifications");

            migrationBuilder.DropTable(
                name: "BranchTypes");

            migrationBuilder.DropTable(
                name: "ClientCategories");

            migrationBuilder.DropTable(
                name: "Districts");

            migrationBuilder.DropTable(
                name: "Cities");

            migrationBuilder.DropTable(
                name: "Countries");
        }
    }
}
