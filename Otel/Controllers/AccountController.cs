using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Otel.Data;
using Otel.Data.Entities;
using Otel.Models;
using Otel.Models.ViewModel;

namespace Otel.Controllers
{
    public class AccountController : Controller
    {

        private readonly SignInManager<AppUser> _signInManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly MyContext _myContext;

        public AccountController(SignInManager<AppUser> signInManager, UserManager<AppUser> userManager, RoleManager<AppRole> roleManager, MyContext myContext)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _roleManager = roleManager;
            _myContext = myContext;
        }

        public IActionResult Users()
        {
            var user = _userManager.Users.ToList();
            return View(user);
        }

        public IActionResult UserEdit(int id)
        {
            var user = _userManager.Users.Where(x => x.Id == id).FirstOrDefault();
            return View(user);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UserEdit(AppUser model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }


            var User = _userManager.Users.Where(x => x.Id == model.Id).FirstOrDefault();
            if (User != null)
            {
                User!.TC = model.TC;
                User.Adi = model.Adi;
                User.Soyadi = model.Soyadi;
                User.UserName = model.UserName;
                User.Email = model.Email;


                _myContext.Update(User);
                _myContext.SaveChanges();

            }



            return RedirectToAction("Users");
        }
        public IActionResult UserEditRole(int id)
        {
            AppUser user = _userManager.Users.Where(x => x.Id == id).FirstOrDefault()!;
            var userRoles = _userManager.GetRolesAsync(user).Result.ToList();


            NewUserViewModel newUser = new NewUserViewModel();
            newUser.roller = userRoles;

            newUser.TC = user.TC;
            newUser.Adi = user.Adi;
            newUser.Soyadi = user.Soyadi;
            newUser.Email = user.Email;
            newUser.UserId = user.Id;



            return View(newUser);
        }
        public IActionResult roles()
        {
            var roles = _roleManager!.Roles.ToList();
            return View(roles);
        }
        public IActionResult RoleEdit(int id)
        {
            var role = _roleManager!.Roles.Where(X => X.Id == id).FirstOrDefault();



            return View(role);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByNameAsync(model.UserName);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Kullanıcı bulunamadı.");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                // yönlendir
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError(string.Empty, "Geçersiz kullanıcı adı veya parola.");
            return View(model);
        }


        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }



        public IActionResult NewRoleAdd()
        {
            return View();
        }

        public IActionResult NewUserAdd()
        {
            NewUserViewModel appUser = new NewUserViewModel();
            return View(appUser);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NewUserAdd(NewUserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            AppUser user = new AppUser();
            user.TC = model.TC;
            user.Adi = model.Adi;
            user.Soyadi = model.Soyadi;
            user.Email = model.Email;
            user.UserName = model.UserName;


            var res = await _userManager.CreateAsync(user, model.Sifre!);


            if (!res.Succeeded)
            {
                foreach (var item in res.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                }
                return View(model);
            }
            return RedirectToAction("Users");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var user = _myContext.Users.FirstOrDefault(x => x.Id == id);

            if (user == null)
            {
                return RedirectToAction("Users");
            }


            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
                return NotFound();

            var result = await _userManager.DeleteAsync(user);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

               
                return View(user);
            }

            return RedirectToAction("Users"); 
        }


        public IActionResult NewUserRols(int id)
        {
            AppUser user = _myContext.Users.FirstOrDefault(y => y.Id == id)!;

            var tumRoller = _roleManager.Roles.ToList();
            var userRoles = _userManager.GetRolesAsync(user).Result.ToList();

            var model = tumRoller.Select(role => new RoleAssignViewModel
            {
                RoleId = role.Id.ToString(),
                RoleName = role.Name,
                Exists = userRoles.Contains(role.Name!)
            }).ToList();

            ViewBag.UserId = id;

            return View(model);
        
        
        }
        [HttpPost]
        public async Task<IActionResult> NewUserRols(List<RoleAssignViewModel> model, int id)
        {
            AppUser user = await _userManager.Users.Where(x => x.Id == id).FirstOrDefaultAsync();

            foreach (var item in model)
            {
                if (item.Exists)
                {
                    // checkbox işaretli ise, rol yoksa ekle
                    if (!await _userManager.IsInRoleAsync(user, item.RoleName))
                    {
                        await _userManager.AddToRoleAsync(user, item.RoleName);
                    }
                }
                else
                {
                    // checkbox işaretli değilse, roldeyse çıkar
                    if (await _userManager.IsInRoleAsync(user, item.RoleName))
                    {
                        await _userManager.RemoveFromRoleAsync(user, item.RoleName);
                    }
                }
            }

            return RedirectToAction("Users");
        }


        [HttpGet]
        public async Task<IActionResult> AdminChangePassword(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
                return NotFound();

            var model = new AdminChangePasswordViewModel
            {
                Id = id
            };

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdminChangePassword(AdminChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByIdAsync(model.Id.ToString());
            if (user == null)
                return NotFound();

            if (model.NewPassword != model.ConfirmPassword)
            {
                ModelState.AddModelError("", "Yeni şifre ve tekrarı uyuşmuyor.");
                return View(model);
            }

            // Şifre reset token üret
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            // Eski şifreyi bilmeden yeni şifre ata
            var result = await _userManager.ResetPasswordAsync(user, token, model.NewPassword!);

            if (!result.Succeeded)
            {
                foreach (var err in result.Errors)
                {
                    ModelState.AddModelError("", err.Description);
                }
                return View(model);
            }

            return RedirectToAction("Users");
        }

        [AllowAnonymous]
        public IActionResult Denied(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

    }
}
