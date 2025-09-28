using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using IaHelp.Web.ViewModels;
using Microsoft.AspNetCore.Identity;
using IaHelp.Core.Entities;
using IaHelp.Infrastructure;
using Microsoft.AspNetCore.DataProtection;
using System.Text.Json;

namespace IaHelp.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userMgr;
        private readonly SignInManager<ApplicationUser> _signInMgr;
        private readonly IaHelpDbContext _db;
        private readonly IDataProtector _protector;

        public AccountController(UserManager<ApplicationUser> userMgr, SignInManager<ApplicationUser> signInMgr, IaHelpDbContext db, IDataProtectionProvider dp)
        {
            _userMgr = userMgr; _signInMgr = signInMgr; _db = db;
            _protector = dp.CreateProtector("IaHelp.PII");
        }

        // LOGIN GET
        [HttpGet]
        public IActionResult Login() => View(new LoginViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            var user = await _userMgr.FindByEmailAsync(vm.Email);
            if (user == null) { ModelState.AddModelError("", "Credenciais inválidas"); return View(vm); }
            var result = await _signInMgr.PasswordSignInAsync(user.UserName, vm.Password, vm.RememberMe, lockoutOnFailure: true);
            if (result.Succeeded) return RedirectToAction("Index", "Tickets");
            ModelState.AddModelError("", "Credenciais inválidas");
            return View(vm);
        }

        // LOGOUT
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInMgr.SignOutAsync();
            return RedirectToAction("Login");
        }

        // REGISTER STEP1 GET
        [HttpGet]
        public IActionResult RegisterStep1() => View(new RegisterStep1ViewModel() { });

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RegisterStep1(RegisterStep1ViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            // save draft to TempData (serialize)
            TempData["RegDraft"] = JsonSerializer.Serialize(vm);
            return RedirectToAction("RegisterStep2");
        }

        [HttpGet]
        public IActionResult RegisterStep2()
        {
            if (!TempData.ContainsKey("RegDraft")) return RedirectToAction("RegisterStep1");
            // keep it for next request
            var draft = JsonSerializer.Deserialize<RegisterStep1ViewModel>(TempData.Peek("RegDraft").ToString());
            TempData["RegDraft"] = JsonSerializer.Serialize(draft);
            return View(new RegisterStep2ViewModel() { });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RegisterStep2(RegisterStep2ViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                TempData["RegDraft"] = TempData["RegDraft"]; // preserve
                return View(vm);
            }
            // append step2 to draft in TempData
            var step1 = JsonSerializer.Deserialize<RegisterStep1ViewModel>(TempData.Peek("RegDraft").ToString());
            var combined = new
            {
                FullName = step1.FullName,
                Cpf = step1.Cpf,
                Email = step1.Email,
                Role = vm.Role,
                Department = vm.Department
            };
            TempData["RegDraft"] = JsonSerializer.Serialize(combined);
            return RedirectToAction("RegisterStep3");
        }

        [HttpGet]
        public IActionResult RegisterStep3()
        {
            if (!TempData.ContainsKey("RegDraft")) return RedirectToAction("RegisterStep1");
            var draftJson = TempData.Peek("RegDraft").ToString();
            TempData["RegDraft"] = draftJson; // preserve
            return View(new RegisterStep3ViewModel() { });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterStep3(RegisterStep3ViewModel vm)
        {
            if (!ModelState.IsValid) { TempData["RegDraft"] = TempData["RegDraft"]; return View(vm); }
            // read draft
            var draftJson = TempData.Peek("RegDraft").ToString();
            var draft = JsonSerializer.Deserialize<JsonElement>(draftJson);

            string fullName = draft.GetProperty("FullName").GetString();
            string cpf = draft.GetProperty("Cpf").GetString();
            string email = draft.GetProperty("Email").GetString();
            string role = draft.GetProperty("Role").GetString();
            string department = draft.GetProperty("Department").GetString();

            // Ensure consent accepted
            if (!vm.AcceptPrivacy) { ModelState.AddModelError("AcceptPrivacy", "É obrigatório aceitar a política de privacidade."); return View(vm); }

            // Create user
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = fullName,
                Department = department,
                CreatedAt = DateTime.UtcNow
            };

            // encrypt CPF
            var enc = _protector.Protect(cpf ?? "");
            user.CpfEncrypted = System.Text.Encoding.UTF8.GetBytes(enc);

            var res = await _userMgr.CreateAsync(user, vm.Password);
            if (!res.Succeeded)
            {
                foreach (var e in res.Errors) ModelState.AddModelError("", e.Description);
                return View(vm);
            }

            await _userMgr.AddToRoleAsync(user, "Requester");

            // store consent record
            var consent = new Core.Entities.ConsentRecord
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                ConsentJson = JsonDocument.Parse("{\"accepted\":true,\"policyVersion\":\"1.0\"}"),
                ConsentedAt = DateTime.UtcNow
            };
            _db.ConsentRecords.Add(consent);
            await _db.SaveChangesAsync();

            await _signInMgr.SignInAsync(user, isPersistent: false);
            return RedirectToAction("Index", "Tickets");
        }
    }
}
