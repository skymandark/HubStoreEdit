using System;
using CoreOne.HubStore.ViewModels;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Repository.IdentityData;
using Microsoft.AspNetCore.Http;

namespace HubStore.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly SignInManager<UserIdentity> _signInManager;
        private readonly UserManager<UserIdentity> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AccountController(IHttpContextAccessor httpContextAccessor,SignInManager<UserIdentity> signInManager, UserManager<UserIdentity> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;

        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LogOut(bool isPopup = false)
        {
            await _signInManager.SignOutAsync();

            if (isPopup)
            {
                return Content($@"
                    <html>
                    <head>
                        <title>تسجيل الخروج</title>
                        <style>
                            body {{
                                font-family: 'Tajawal', 'Segoe UI', Tahoma, sans-serif;
                                background-color: #f1f5f9;
                                margin: 0;
                                padding: 0;
                                height: 100vh;
                                display: flex;
                                align-items: center;
                                justify-content: center;
                                direction: rtl;
                                text-align: center;
                            }}
                            .message {{
                                background-color: white;
                                border-radius: 8px;
                                box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.1);
                                padding: 2rem;
                                max-width: 450px;
                                margin: 0 auto;
                            }}
                            .success-icon {{
                                color: #10b981;
                                font-size: 48px;
                                margin-bottom: 1rem;
                            }}
                            h1 {{
                                color: #1e293b;
                                margin-bottom: 1rem;
                            }}
                            .loading {{
                                display: inline-block;
                                width: 20px;
                                height: 20px;
                                border: 3px solid rgba(0, 0, 0, 0.1);
                                border-radius: 50%;
                                border-top-color: #10b981;
                                animation: spin 1s ease-in-out infinite;
                                margin-top: 10px;
                            }}
                            @keyframes spin {{
                                to {{ transform: rotate(360deg); }}
                            }}
                        </style>
                    </head>
                    <body>
                        <div class='message'>
                            <div class='success-icon'>✓</div>
                            <h1>تم تسجيل الخروج بنجاح</h1>
                            <p>تم تسجيل الخروج بنجاح</p>
                            <div class='loading'></div>
                            <script>
                                // Notify the opener/parent window 
                                function notifyParent() {{
                                    // Try parent iframe first
                                    if (window.parent && window.parent !== window) {{
                                        try {{
                                            window.parent.postMessage('logout-complete', '*');
                                            console.log('Sent message to parent');
                                        }} catch (e) {{ 
                                            console.error('Error messaging parent window', e);
                                        }}
                                    }}
                                    
                                    // Then try opener window
                                    if (window.opener && !window.opener.closed) {{
                                        try {{
                                            window.opener.postMessage('logout-complete', '*');
                                            console.log('Sent message to opener');
                                        }} catch (e) {{ 
                                            console.error('Error messaging opener window', e);
                                        }}
                                    }}
                                }}
                                
                                // Call immediately and also on load to ensure message is sent
                                notifyParent();
                                window.onload = notifyParent;
                                
                                // No redirection happens here
                            </script>
                        </div>
                    </body>
                    </html>", "text/html");
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(LoginViewModel model, string returnUrl, bool isPopup = false)
        {
            System.Diagnostics.Debug.WriteLine("=== Login POST Started ===");
            System.Diagnostics.Debug.WriteLine($"Email: {model?.Email}");
            System.Diagnostics.Debug.WriteLine($"Password Length: {model?.Password?.Length ?? 0}");
            System.Diagnostics.Debug.WriteLine($"ModelState Valid: {ModelState.IsValid}");

            if (!ModelState.IsValid)
            {
                System.Diagnostics.Debug.WriteLine("❌ ModelState Invalid:");
                foreach (var key in ModelState.Keys)
                {
                    var errors = ModelState[key].Errors;
                    foreach (var error in errors)
                    {
                        System.Diagnostics.Debug.WriteLine($"  - {key}: {error.ErrorMessage}");
                    }
                }
                return View(model);
            }

            var user = await _userManager.FindByNameAsync(model.Email);
            if (user is null)
            {
                System.Diagnostics.Debug.WriteLine($"❌ User '{model.Email}' not found in database");
                ModelState.AddModelError("", "اسم المستخدم أو كلمة المرور غير صحيحة");
                return View(model);
            }

            System.Diagnostics.Debug.WriteLine($"✅ User found: {user.UserName} (ID: {user.Id})");

            var result = await _signInManager.PasswordSignInAsync(user, model.Password, true, lockoutOnFailure: false);

            System.Diagnostics.Debug.WriteLine($"Login Result:");
            System.Diagnostics.Debug.WriteLine($"  - Succeeded: {result.Succeeded}");
            System.Diagnostics.Debug.WriteLine($"  - IsLockedOut: {result.IsLockedOut}");
            System.Diagnostics.Debug.WriteLine($"  - RequiresTwoFactor: {result.RequiresTwoFactor}");
            System.Diagnostics.Debug.WriteLine($"  - IsNotAllowed: {result.IsNotAllowed}");

            if (result.Succeeded)
            {
                System.Diagnostics.Debug.WriteLine("✅ Login successful! Setting session...");

                try
                {
                    // ✅ حط البيانات في الـ Session بشكل صريح
                    HttpContext.Session.SetString("UserName", user.UserName);
                    HttpContext.Session.SetString("UserId", user.Id);

                    // ✅ استدعي InitializeSessions لو موجودة
                    // _httpContextAccessor.InitializeSessions();

                    // ✅ احفظ الـ Session فوراً
                    await HttpContext.Session.CommitAsync();

                    // تأكد من الحفظ
                    var sessUserName = HttpContext.Session.GetString("UserName");
                    var sessUserId = HttpContext.Session.GetString("UserId");
                    System.Diagnostics.Debug.WriteLine($"Session verified: UserName={sessUserName}, UserId={sessUserId}");

                    if (string.IsNullOrEmpty(sessUserId))
                    {
                        System.Diagnostics.Debug.WriteLine("❌ WARNING: Session save failed!");
                        ModelState.AddModelError("", "حدث خطأ في حفظ البيانات، حاول مرة أخرى");
                        return View(model);
                    }

                    System.Diagnostics.Debug.WriteLine($"Redirecting to Home/Index");

                    if (isPopup)
                    {
                        return View("LoginSuccess");
                    }
                    else if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }
                    else
                    {
                        return RedirectToAction("Index", "Home");
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"❌ Exception during session save: {ex.Message}");
                    System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                    ModelState.AddModelError("", "حدث خطأ أثناء تسجيل الدخول");
                    return View(model);
                }
            }

            System.Diagnostics.Debug.WriteLine("❌ Login failed - Invalid password");
            ModelState.AddModelError("", "اسم المستخدم أو كلمة المرور غير صحيحة");
            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult LoginSuccess()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PopupLogOut()
        {
            await _signInManager.SignOutAsync();
            return View("LogoutSuccess");
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [Authorize]
        public IActionResult LogoutPage()
        {
            ViewBag.UserName = User.Identity?.Name;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> LogoutAjax()
        {
            try
            {
                await _signInManager.SignOutAsync();
                return Json(new { success = true, message = "Logged out successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public IActionResult ChangePassword() => View();

        [HttpPost]

        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {

            if (!ModelState.IsValid) 
            {

                return View(model);
            }
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login");
            }
            var result = await _userManager.ChangePasswordAsync(
               user,
               model.CurrentPassword,
               model.NewPassword);

            if (result.Succeeded)
            {
                // تسجيل الدخول مرة أخرى للحفاظ على الجلسة
                await _signInManager.RefreshSignInAsync(user);

                TempData["SuccessMessage"] = "تم تغيير كلمة المرور بنجاح";
                return RedirectToAction("Index", "Home");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }
    }
}
