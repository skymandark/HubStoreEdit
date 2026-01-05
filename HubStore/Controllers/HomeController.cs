using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using HubStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using CoreOne.HubStore.Dtos.UserDetail;
using CoreOne.HubStore.Helpers;
using Microsoft.Extensions.Configuration;
using HubStore.Helpers;
using Microsoft.AspNetCore.Hosting;

namespace HubStore.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IConfiguration _configuration;

        public HomeController(IHttpContextAccessor httpContextAccessor, IWebHostEnvironment webHostEnvironment, IConfiguration configuration)
        {
            _httpContextAccessor = httpContextAccessor;
            _webHostEnvironment = webHostEnvironment;
            _configuration = configuration;
        }

        [AuthorizedAction]
        public IActionResult Index()
        {
            _httpContextAccessor.InitializeSessions();
            return View();
        }
        public IActionResult LogOut()
        {
            _httpContextAccessor.HttpContext.Session.SetString("UserName", "LoggedOut");
            _httpContextAccessor.HttpContext.Session.SetString("UserId", "");
            _httpContextAccessor.HttpContext.Session.SetString("menus", "");
            return RedirectToAction("LoggedOut", "Home");
        }
        public IActionResult LoggedOut()
        {
            return View();
        }
        public IActionResult ChangePassword()
        {
            var identity = _configuration.GetSection("Identity")?.Value;
            return Redirect($"{identity}/Manage/ChangePassword");
        }
        public IActionResult UserLocked()
        {
            return View();
        }
        public IActionResult GetMenus()
        {
            var menus = _httpContextAccessor.GetUserMenus();
            var finalMenus = BuildMenus(menus);
            return Json(finalMenus);
        }

        private List<MenuDto> BuildMenus(List<MenuDto> menus)
        {
            var allMenus = menus;
            if (allMenus != null)
            {
                var menusInOrder = allMenus.Where(x => x.MainMenu == null && x.Show == true)
                    .Select(x => new MenuDto
                    {
                        MainMenu = x.MainMenu,
                        MenuId = x.MenuId,
                        Icon = x.Icon,
                        MenuUrl = x.MenuUrl,
                        ApplicationId = x.ApplicationId,
                        MenuName = x.MenuName,
                        IsFavorite = x.IsFavorite,
                        MenuOrder = x.MenuOrder,
                        Show = x.Show,
                        Section = x.Section,
                        HeaderName = x.HeaderName,
                        IsMain = x.IsMain,
                        items = GetChildren(menus, x.MenuId)
                    }).ToList();
                return menusInOrder;
            }
            return new List<MenuDto>();

        }

        private List<MenuDto> GetChildren(List<MenuDto> menus, int parentId)
        {
            return menus.Where(x => x.MainMenu == parentId && x.Show == true)
                .Select(x => new MenuDto
                {
                    MainMenu = x.MainMenu,
                    MenuId = x.MenuId,
                    Icon = x.Icon,
                    MenuUrl = x.MenuUrl,
                    ApplicationId = x.ApplicationId,
                    MenuName = x.MenuName,
                    IsFavorite = x.IsFavorite,
                    MenuOrder = x.MenuOrder,
                    Show = x.Show,
                    Section = x.Section,
                    HeaderName = x.HeaderName,
                    IsMain = x.IsMain,
                    items = GetChildren(menus, x.MenuId)
                }).ToList();
        }

        public async Task<IActionResult> CallAPI()
        {

            var apiUrl = "http://localhost:5002/api/values/getdata/6223000173664";

            var apititles = "http://localhost:5002/api/titles/getTitles";

            var accesToken = Microsoft.AspNetCore.Authentication.AuthenticationHttpContextExtensions.GetTokenAsync(HttpContext, "access_token");

            var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accesToken.Result);

            HttpResponseMessage response = await client.GetAsync(apiUrl);

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                ViewData["json"] = json;
            }
            else
            {
                ViewData["json"] = "Error: " + response.StatusCode;
            }
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {

            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult AccessDenied()
        {
            var env = _webHostEnvironment.EnvironmentName;
            string url = "";
            url = env == "Development" ? ApplicationsLinks.IdentityLocalLogin : ApplicationsLinks.IdentityServerLogin;
            ViewBag.Url = url;
            return View();
        }

        //public IActionResult GetSession() 
        
        //{
        //    var userName = HttpContext.Session.GetString("UserName");
        //    var userId = HttpContext.Session.GetString("UserId");
        //    System.Diagnostics.Debug.WriteLine($"From Session: UserName={userName}, UserId={userId}");
        //    return Content("Check Output Window for Session values");

        //}
    }
}
