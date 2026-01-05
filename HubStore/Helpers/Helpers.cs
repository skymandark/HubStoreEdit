using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Security.Claims;
using CoreOne.HubStore.Dtos.UserDetail;
using CoreOne.HubStore.Helpers;
using CoreOne.HubStore.ViewModels;
using HubStore;
using HubStore.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Repository;

namespace HubStore.Helpers
{
    public static class Helpers
    {

        public static T IdentityCall<T>(Func<ApplicationIdentityDbContext, T> func)
        {
            using (var db = new ApplicationIdentityDbContext(new DbContextOptions<ApplicationIdentityDbContext>()))
            {
                return func(db);
            }
        }

        public static string GetAPI(string link)
        {
            var httpClient = new HttpClient();
            var response = httpClient.GetAsync(link);
            return response.Result.Content.ReadAsStringAsync().Result;
        }

        public static string GetUserName(this IHttpContextAccessor httpContextAccessor)
        {
            var claims = httpContextAccessor.HttpContext.User?.Claims?.ToList();
            var claimsData = claims?.Select(x => new IdentityClaimsDto
            {
                Value = x.Value,
                ValueType = x.Type,
                Issuer = x.Issuer
            }).ToList();
            var userName = claimsData?.Where(x => x.ValueType.Equals("name")).Select(x => x.Value).FirstOrDefault();
            return userName;
        }

        public static void InitializeSessions(this IHttpContextAccessor httpContextAccessor)
        {


            if (httpContextAccessor.HttpContext.Session.GetString("UserName") != null) return;

            var claims = GetUserDetail(httpContextAccessor);
            
            var userId = claims?.UserId;
            var userName = claims?.UserName;

            
            if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(userId))
            {
             
                return;
            }

            httpContextAccessor.HttpContext.Session.SetString("UserName", userName);
            httpContextAccessor.HttpContext.Session.SetString("UserId", userId);

            var menusFromUserDetail = claims?.Menus;

            if (menusFromUserDetail != null)
            {
                var menuJson = JsonConvert.SerializeObject(menusFromUserDetail);
                httpContextAccessor.HttpContext.Session.SetString("menus", menuJson);
            }
        }


        public static int GetEmployeeId(this ApplicationIdentityDbContext context, string userName)
        {
            return IdentityCall(db =>
            {
                return db.Users.AsQueryable().Where(x => x.UserName == userName).Select(s => s.EmployeeId).FirstOrDefault() ?? 0;
            });
        }

        public static List<int> GetUserBranches(this IHttpContextAccessor httpContextAccessor)
        {
            var userName = GetUserName(httpContextAccessor);
            System.Diagnostics.Debug.WriteLine("UserName from session/claims: " + userName); // <
            return IdentityCall(identityDb =>
            {
                var userId = identityDb.Users
                                       .Where(x => x.UserName == userName)
                                       .Select(x => x.Id)
                                       .FirstOrDefault();

                var allowedBranches = identityDb.UserValidations
                                                .Where(x => x.UserId == userId
                                                            && x.ApplicationId == AuthApps.PosId
                                                            && x.ValidId == 1)
                                                .Select(x => x.ValidValue)
                                                .Distinct()
                                                .ToList();

                return allowedBranches;
            });
        }


        public static List<int> GetUserApps(this IHttpContextAccessor httpContextAccessor)
        {
            var userName = GetUserName(httpContextAccessor);
            return IdentityCall(db =>
            {
                var userId = db.Users.AsQueryable().Where(x => x.UserName == userName).Select(s => s.Id).FirstOrDefault();
                var apps = db.UserValidations.AsQueryable().Where(x => x.UserId == userId).Select(s => s.ApplicationId).Distinct().ToList();
                return apps;
            });
        }

        public static List<MenuDto> GetUserMenus(this IHttpContextAccessor httpContextAccessor)
        {
            var menus = new List<MenuDto>();
            var user = httpContextAccessor.HttpContext.User;
            var userName = user.FindFirst(ClaimTypes.Name)?.Value;

            var posMenus = IdentityCall(db =>
            {
                var userId = db.Users.AsQueryable()
                    .Where(x => x.UserName == userName)
                    .Select(s => s.Id)
                    .FirstOrDefault();

                var menuListId = (from roles in db.Roles.AsQueryable()
                                  .Where(x => x.ApplicationId == AuthApps.HubStoreId && x.RoleType == "menus")
                                  from userRoles in db.UserRoles.AsQueryable()
                                      .Where(x => x.UserId == userId && x.RoleId == roles.Id)
                                  select roles.RoleValue).ToList();

                var menuIds = new List<int>();
                var sendMenu = new List<MenuDto>();

                if (menuListId.Any())
                {
                    foreach (var newMenu in menuListId.Select(JsonConvert.DeserializeObject<List<int>>))
                    {
                        menuIds.AddRange(newMenu);
                    }

                    var finalMenusId = menuIds.Distinct().ToList();
                    sendMenu = db.Menus.AsQueryable()
                        .Where(x => finalMenusId.Any(s => x.MenuId == s))
                        .Select(w => new MenuDto
                        {
                            ApplicationId = w.ApplicationId,
                            HeaderName = w.HeaderName,
                            Icon = w.Icon,
                            IsFavorite = w.IsFavorite,
                            IsMain = w.IsMain,
                            MainMenu = w.MainMenu,
                            MenuId = w.MenuId,
                            MenuName = w.MenuName,
                            MenuOrder = w.MenuOrder,
                            MenuUrl = w.MenuUrl,
                            Section = w.Section,
                            Show = w.Show 
                        }).OrderBy(o => o.MenuId).ThenBy(t => t.MenuOrder).ToList();
                }

                return sendMenu;
            });
            menus = posMenus.Select(x => new MenuDto
            {
                ApplicationId = x.ApplicationId,
                HeaderName = x.HeaderName,
                Icon = x.Icon,
                IsFavorite = x.IsFavorite,
                IsMain = x.IsMain,
                items = x.items,
                MainMenu = x.MainMenu,
                MenuId = x.MenuId,
                MenuName = x.MenuName,
                MenuOrder = x.MenuOrder,
                MenuUrl = x.MenuUrl,
                Section = x.Section,
                Show = x.Show
            }).ToList();

            return menus;
        }




        public static List<int> GetUserFlags(this IHttpContextAccessor httpContextAccessor)
        {
            var userName = GetUserName(httpContextAccessor);
            var data = IdentityCall(db =>
            {
                var userId = db.Users.AsQueryable().Where(x => x.UserName == userName).Select(s => s.Id).FirstOrDefault();
                var flags = db.UserFlags.AsQueryable().Where(x => x.UserId == userId).Select(s => s.FlagId).ToList();
                return flags;
            });
            return data;
        }

        public static UserInfoDto GetUserData(this IHttpContextAccessor httpContextAccessor)
        {
            var data = GetUserDetail(httpContextAccessor);
            var userData = new UserInfoDto()
            {
                UserName = data.UserName,
                UserId = data.UserId,
                PinCode = data.PinCode,
                UserSerial = data.UserSerial,
                Apps = data.Apps,
                Branches = data.Branches,
                Flags = GetUserFlags(httpContextAccessor),
                Menus = data.Menus,
                EmployeeId = data.EmployeeId
            };

            return userData;
        }

        public static UserInfoDto GetUserBasicData(this IHttpContextAccessor httpContextAccessor)
        {
            var userName = GetUserName(httpContextAccessor);
            var data = IdentityCall(db =>
            {
                var data = db.Users.AsQueryable().Where(x => x.UserName == userName).Select(s =>
                new UserInfoDto()
                {
                    UserName = s.UserName,
                    UserId = s.Id,
                    IsAdmin = s.IsAdmin,
                    UserSerial = s.UserSerial,
                    PinCode = s.PinCode,
                    EmployeeId = s.EmployeeId,
                }).FirstOrDefault();
                return data;
            });
            return data;
        }

        public static bool UserHasAccess(int pinCode, int userSerial, int flag)
        {
            var data = IdentityCall(db =>
            {
                var userId = db.Users.AsQueryable()
                .Where(x => x.PinCode == pinCode.ToString() && x.UserSerial == userSerial).Select(s => s.Id).FirstOrDefault();
                var hasAccess = db.UserFlags.AsQueryable().Where(x => x.UserId == userId).Any(a => a.FlagId == flag);
                return hasAccess;
            });
            return data;
        }


        public static bool UserCanDo(string userId, int flag)
        {
            var data = IdentityCall(db =>
            {
                var canDo = db.UserFlags.AsQueryable().Where(x => x.UserId == userId).Any(a => a.FlagId == flag);
                return canDo;
            });
            return data;
        }
        public static bool UserValid(string userName)
        {
            var data = IdentityCall(db =>
            {
                var valid = db.Users.AsQueryable().Where(s => s.UserName == userName).Select(x => x.LockoutEnd.GetValueOrDefault())
                .FirstOrDefault() < DateTimeOffset.Now;
                return valid;
            });
            return data;
        }
        public static bool IsAdminUser(string userName)
        {
            var data = IdentityCall(db =>
            {
                var isAdmin = db.Users.AsQueryable().Where(x => x.UserName == userName)
                .Select(s => s.IsAdmin).FirstOrDefault();
                return isAdmin;
            });
            return data;
        }
        private static UserInfoDto GetUserDetail(this IHttpContextAccessor httpContextAccessor)
        {
            var claims = httpContextAccessor.HttpContext.User?.Claims?.ToList();
            var claimsData = claims?.Select(x => new IdentityClaimsDto
            {
                Value = x.Value,
                ValueType = x.Type,
                Issuer = x.Issuer
            }).ToList();
            var userName = claimsData?.Where(x => x.ValueType.Equals("name")).Select(x => x.Value).FirstOrDefault();
            var data = GetUserInfo(userName, AuthApps.HubStoreId);
            return data;
        }


        private static UserInfoDto GetUserInfo(string userName, int applicationId)
        {
            var data = IdentityCall(db =>
            {
                var userId = db.Users.AsQueryable().Where(x => x.UserName == userName).Select(s => s.Id).FirstOrDefault();

                var data = db.Users.AsQueryable().Where(x => x.Id == userId).Select(s =>
                    new UserInfoDto()
                    {
                        UserName = s.UserName,
                        UserId = s.Id,
                        IsAdmin = s.IsAdmin,
                        UserSerial = s.UserSerial,
                        PinCode = s.PinCode,
                        EmployeeId = s.EmployeeId,
                    }).FirstOrDefault();

                if (data != null)
                {
                    var menuIds = new List<int>();

                    var menuListId =
                        (from roles in db.Roles.AsQueryable().Where(x => x.ApplicationId == applicationId && x.RoleType == "menus")
                         from userRoles in db.UserRoles.AsQueryable()
                             .Where(x => x.UserId == userId && x.RoleId == roles.Id)
                         select roles.RoleValue).ToList();

                    if (menuListId.Any())
                    {
                        foreach (var newMenu in menuListId.Select(JsonConvert.DeserializeObject<List<int>>))
                        {
                            menuIds.AddRange(newMenu);
                        }
                        var finalMenusId = menuIds.Distinct().ToList();
                        var finalMenu = db.Menus.AsQueryable().Where(x => finalMenusId.Any(s => x.MenuId == s)).Select(w => new MenuDto
                        {
                            ApplicationId = w.ApplicationId,
                            HeaderName = w.HeaderName,
                            Icon = w.Icon,
                            IsFavorite = w.IsFavorite,
                            IsMain = w.IsMain,
                            MainMenu = w.MainMenu,
                            MenuId = w.MenuId,
                            MenuName = w.MenuName,
                            MenuOrder = w.MenuOrder,
                            MenuUrl = w.MenuUrl,
                            Section = w.Section,
                            Show = w.Show
                        }).OrderBy(o => o.MenuId).ThenBy(t => t.MenuOrder).ToList();
                        data.Menus = finalMenu;
                    }

                    var flags = db.UserFlags.AsQueryable().Where(x => x.UserId == userId).Select(s => s.FlagId).ToList();
                    var userValidations = db.UserValidations.AsQueryable().Where(x => x.UserId == userId).ToList();
                    var apps = userValidations.Select(s => s.ApplicationId).Distinct().ToList();
                    var branches = userValidations.Where(x => x.ApplicationId == applicationId && x.ValidId == 1)
                        .Select(s => s.ValidValue).ToList();

                    data.Flags = flags;
                    data.Apps = apps;
                    data.Branches = branches;
                }
                return data;
            });
            return data;
        }

        public static DataTable SqlQuery(string query, string connectionString, params SqlParameter[] sqlParameters)
        {
            DataTable dataTable = new DataTable();
            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand(query, connection);
            foreach (var param in sqlParameters)
            {
                cmd.Parameters.Add(param);
            }
            connection.Open();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dataTable);
            connection.Close();
            da.Dispose();
            return dataTable;
        }

        public static List<UserFlagDto> GetUserFlagsData(string userId)
        {
            var connectionString = Startup.Configuration.GetConnectionString("IdentityServer");

            var result = SqlQuery("SELECT * FROM [IdentityServer4Admin].[dbo].[UserFlags] Where UserId = @UserId", connectionString, new SqlParameter("@UserId", userId));

            var data = result.AsEnumerable().Select(dataRow => new UserFlagDto()
            {
                UserId = dataRow.Field<string>("UserId"),
                FlagId = dataRow.Field<int>("FlagId"),
                FlagValue = dataRow.Field<string>("FlagValue"),
            }).ToList();

            return data;
        }

        //public static List<EmployeeAPIDto> CheckEmpIdExistance(int id)
        //{
        //    var connectionString = Startup.Configuration.GetConnectionString("Payroll");

        //    var result = SqlQuery("SELECT * FROM [PAYROLL_NOUR].[dbo].[EmployeeData] Where BaseId = @BaseId", connectionString, new SqlParameter("@BaseId", id));
        //    var data = result.AsEnumerable().Select(dataRow => new EmployeeAPIDto()
        //    {
        //        BaseId = dataRow.Field<int>("BaseId"),
        //        NameArab = dataRow.Field<string>("Name"),
        //    }).ToList();
        //    return data;
        //}

        public static SupplierAccountVm GetSupplierBalance(DateTime InvoiceDate, int SupplierId)
        {
            var connectionString = Startup.Configuration.GetConnectionString("Gl");
            var result = SqlQuery("SELECT * FROM [GL_IEFI].[dbo].[GetSupplierBalanceBeforeDate] (@Date,@SupplierId)", connectionString, new SqlParameter("@Date", InvoiceDate.Date.AddDays(-1)), new SqlParameter("@SupplierId", SupplierId));
            var data = result.AsEnumerable().Select(dataRow => new SupplierAccountVm()
            {
                ACCOUNTID = dataRow.Field<string>("ACCOUNTID"),
                CURRID = dataRow.Field<int>("CURRID"),
                currentbal = dataRow.Field<double>("currentbal")
            }).FirstOrDefault();
            return data;
        }

        public static SupplierAccountVm GetCreditSupplierVal(int SupplierId, DateTime InvoiceDate, DateTime? LastClaimDate)
        {
            var model = GetSupplierBalance(InvoiceDate, SupplierId);

            if (model != null)
            {
                var connectionString = Startup.Configuration.GetConnectionString("Gl");

                var lastClaimDate = new SqlParameter();

                if (LastClaimDate == null)
                    lastClaimDate = new SqlParameter("@LastClaimDate", DBNull.Value);
                else
                    lastClaimDate = new SqlParameter("@LastClaimDate", LastClaimDate);


                var result = SqlQuery("SELECT * FROM [GL_IEFI].[dbo].[GetCreditSupplierVal] (@AccountId,@LastClaimDate,@InvoiceDate)", connectionString, new SqlParameter("@AccountId", model.ACCOUNTID), lastClaimDate, new SqlParameter("@InvoiceDate", InvoiceDate));
                var data = result.AsEnumerable().Select(dataRow => new SupplierAccountVm()
                {
                    TotalValue = dataRow.Field<double?>("TotalValue")
                }).FirstOrDefault();
                return data;
            }

            return null;
        }

        public static List<ApproveDefDto> GetApproveDefs()
        {
            var connectionString = Startup.Configuration.GetConnectionString("IdentityServer");
            var result = SqlQuery("SELECT * FROM [IdentityServer4Admin].[dbo].[ApproveDefnetions]", connectionString);

            var data = result.AsEnumerable().Select(dataRow => new ApproveDefDto()
            {
                Id = dataRow.Field<int>("Id"),
                ApprovName = dataRow.Field<string>("ApprovName"),
            }).ToList();
            return data;
        }

        //Others
        public static List<List<MenuUrlAssemblyDto>> GetAllMenusUrlFromAssembly()
        {
            var projectName = Assembly.GetExecutingAssembly().FullName.Split(',')[0];
            Assembly asm = Assembly.GetExecutingAssembly();
            var model = asm.GetTypes().
                SelectMany(t => t.GetMethods(BindingFlags.Instance | BindingFlags.DeclaredOnly | BindingFlags.Public))
                .Where(d => d.ReturnType.Name == "IActionResult").Select(n => new MenuUrlAssemblyDto()
                {
                    Controller = n.DeclaringType?.Name.Replace("Controller", ""),
                    Action = n.Name,
                    ReturnType = n.ReturnType.Name,  //HttpPostOrHttpGet
                    Attributes = string.Join(",", n.GetCustomAttributes().Select(a => a.GetType().Name.Replace("Attribute", "")))   //Like >> IActionResult
                });

            var groupedUrls = model
                .GroupBy(x => x.Controller)
                .Select(s => s.ToList())
                .ToList();

            return groupedUrls;
        }

        public static bool CheckUserFlag(int PinCode, int serial, int flag)
        {

            var connectionString = Startup.Configuration.GetConnectionString("IdentityServer");
            var CheckPinCode = SqlQuery("SELECT * FROM [IdentityServer4Admin].[dbo].[Users] Where PinCode =@PinCode And UserSerial = @UserSerial", connectionString, new SqlParameter("@PinCode", PinCode), new SqlParameter("@UserSerial", serial));

            if (CheckPinCode.Rows.Count > 0)
            {
                //var UserId = CheckPinCode.Rows[0].ItemArray[0];

                //if (UserId != null)
                //{
                //    var UserFlags = SqlQuery("SELECT * FROM [IdentityServer4Admin].[dbo].[UserFlags] Where UserId = @UserId", connectionString, new SqlParameter("@UserId", UserId));

                //    if (UserFlags.Rows.Count > 0)
                //    {
                //        for (var i = 0; i < UserFlags.Rows.Count; i++)
                //        {

                //            var GetFlag = UserFlags.Rows[i].ItemArray[1];
                //            if (Convert.ToInt32(GetFlag) == flag)
                //            {
                //                return true;
                //            }

                //            else
                //            {
                //                continue;
                //            }
                //        }
                //    }
                //    else
                //    {
                //        return false;
                //    }
                //}
                //return false;
                return true;
            }
            else
            {
                return false;
            }
        }


        public static bool AddExpiredRow(string UserId, int flag)
        {
            var IsFound = false;
            var connectionString = Startup.Configuration.GetConnectionString("IdentityServer");
            var UserFlags = SqlQuery("SELECT * FROM [IdentityServer4Admin].[dbo].[UserFlags] Where UserId = @UserId", connectionString, new SqlParameter("@UserId", UserId));

            if (UserFlags.Rows.Count > 0)
            {
                for (var i = 0; i < UserFlags.Rows.Count; i++)
                {

                    var GetFlag = UserFlags.Rows[i].ItemArray[1];
                    if (Convert.ToInt32(GetFlag) == flag)
                    {
                        IsFound = true;
                    }

                    else
                    {
                        continue;
                    }
                }
            }
            else
            {
                IsFound = false;
            }
            return IsFound;
        }

        public static bool CheckValidFlag(int flag, string UserId)
        {

            var connectionString = Startup.Configuration.GetConnectionString("IdentityServer");
            var UserFlags = SqlQuery("SELECT * FROM [IdentityServer4Admin].[dbo].[UserFlags] Where UserId = @UserId", connectionString, new SqlParameter("@UserId", UserId));
            var IsTrue = false;

            if (UserFlags.Rows.Count > 0)
            {
                for (var i = 0; i < UserFlags.Rows.Count; i++)
                {

                    var GetFlag = UserFlags.Rows[i].ItemArray[1];
                    if (Convert.ToInt32(GetFlag) == flag)
                    {
                        IsTrue = true;
                    }

                    else
                    {
                        continue;
                    }
                }
            }
            else
            {
                IsTrue = false;
            }

            return IsTrue;

        }
    }
}
