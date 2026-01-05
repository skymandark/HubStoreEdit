using System;
using System.Collections.Generic;
using System.Linq;
using CoreOne.HubStore.Dtos.UserDetail;
using HubStore.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Newtonsoft.Json;

namespace HubStore
{
    public class AuthorizedAction : ActionFilterAttribute
    {
        public override void OnResultExecuting(ResultExecutingContext filterContext)
        {
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);

            // ✅ لو الصفحة عليها [AllowAnonymous] متكملش باقي الكود
            var allowAnonymous = filterContext.ActionDescriptor.EndpointMetadata
                .Any(em => em.GetType() == typeof(AllowAnonymousAttribute));

            if (allowAnonymous)
            {
                return; // سيب الصفحة تشتغل عادي
            }

            // ✅ استخدم HttpContext مباشرة من filterContext
            var httpContext = filterContext.HttpContext;

            // جرب تجيب UserId من الـ Session
            var userId = httpContext.Session.GetString("UserId");
            var userName = httpContext.Session.GetString("UserName");

            // ✅ لو مفيش UserId خالص، يعني مش مسجل دخول
            if (string.IsNullOrEmpty(userId))
            {
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary { { "controller", "Account" }, { "action", "Login" } });
                return;
            }

            // ✅ لو اليوزر عامل Logout
            if (userName == "LoggedOut")
            {
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary { { "controller", "Home" }, { "action", "LoggedOut" } });
                return;
            }

            // ✅ تحقق من الـ UserName لو موجود فقط
            if (!string.IsNullOrEmpty(userName) && !Helpers.Helpers.UserValid(userName))
            {
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary { { "controller", "Home" }, { "action", "UserLocked" } });
                return;
            }

            // ✅ Check menus - لكن لازم نعمل HttpContextAccessor بطريقة صحيحة
            var httpContextAccessor = new HttpContextAccessor
            {
                HttpContext = httpContext // ✅ مهم جداً!
            };

            var menus = httpContextAccessor.GetUserMenus();
            var controllerName = filterContext.RouteData.Values["controller"];
            var actionName = filterContext.RouteData.Values["action"];
            string url = "/" + controllerName + "/" + actionName;

            if (menus.All(s => s.MenuUrl != url) && url != "/Home/Index")
            {
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary { { "controller", "Home" }, { "action", "AccessDenied" } });
                return;
            }
        }
    }
}