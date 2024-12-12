using System.DirectoryServices.AccountManagement;
using System.Security.Claims;
using Aims.Application.Repositories;
using AutoMapper;
using HCML.Data.Models;
using HCML.Utility;
using HCML.Web.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using ILogger = Serilog.ILogger;

namespace HCML.Web.Controllers;

public class AccountController : BaseController
{
    private readonly ILogger logger;

    public AccountController(IUnitOfWork ofWork, IMapper mapper) : base(ofWork, mapper)
    {
        logger = Log.ForContext<AccountController>();
    }

    public IActionResult AccessDenied()
    {
        return View();
    }

    [AllowAnonymous]
    public IActionResult Login(string returnUrl = "")
    {
        var platform = _unitofwork.PlatformRepository.Get();
        var data = new LoginViewModel { ReturnUrl = returnUrl };
        return View(data);
    }

    [AllowAnonymous]
    public IActionResult ForgotPassword()
    {
        return View();
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public IActionResult ForgotPassword(ForgotPasswordViewModel model)
    {
        if (ModelState.IsValid) return RedirectToAction(nameof(Login));
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [AllowAnonymous]
    public IActionResult Login(LoginViewModel model)
    {
        if (ModelState.IsValid)
        {
            var valid = ValidateUser(model);
            if (valid.Item2)
            {
                GrantAccess(model, new AimsUser { ID = 1, CreatedOn = DateTime.Now });

                logger.Information("return to :" + model.ReturnUrl);

                if (string.IsNullOrEmpty(model.ReturnUrl))
                    return RedirectToAction("RiskSummary", "Home");
                return Redirect(model.ReturnUrl);
            }

            ModelState.AddModelError("Login ", valid.Item1);
        }

        return View(model);
    }

    public IActionResult Logout()
    {
        var owin = ControllerContext.HttpContext.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    private Tuple<string, bool> ValidateUser(LoginViewModel model)
    {
        var valid = false;
        var message = string.Empty;

        try
        {
            var encryptedPassword = EncodeDecode.Encrypt(model.Password);

            valid = _unitofwork.UserMod.ValidateUser(model.UserName, encryptedPassword);
            if (!AIMSConfig.Domain.Equals("none", StringComparison.OrdinalIgnoreCase))
            {
                logger.Debug($"=== Validating Active Directory domain : {AIMSConfig.Domain} ===");
                var principalContext = new PrincipalContext(ContextType.Domain, AIMSConfig.Domain);
                valid = principalContext.ValidateCredentials(model.UserName, model.Password);
            }
            else
            {
                logger.Debug("=== Skip Validating Active Directory ===");
            }


            if (!valid)
                message = "Wrong username or password.";
        }
        catch (PrincipalServerDownException pex)
        {
            logger.Error(pex, pex.Message);
            valid = false;
            message = string.Format("{1} : {0}", pex.Message, "PrincipalServerDownException");
        }
        catch (Exception ex)
        {
            logger.Error(ex, ex.Message);
            valid = false;
            message = string.Format("{1} : {0}", ex.Message, ex.GetType().Name);
        }

        //principalContext.
        // var valid = users.Where(d=> d.UserName==model.UserName && d.Password==model.Password).Any();
        return Tuple.Create(message, valid);
    }

    private void GrantAccess(LoginViewModel loginView, AimsUser user)
    {
        try
        {
            var identity = new ClaimsIdentity("Cookies");
            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, loginView.UserName),
                new(ClaimTypes.NameIdentifier, loginView.UserName),
                new("CreatedOn", (user.CreatedOn ?? DateTime.Now).ToString())
            };

            //var roles = new[] { "admin", "viewer",RoleStatic.Admin, RoleStatic.SuperAdmin,RoleStatic.User ,RoleStatic.AdminSuperAdmin};
            var roles = _unitofwork.UserMod.GetRolesForUser(loginView.UserName);
            foreach (var item in roles) claims.Add(new Claim(ClaimTypes.Role, item.Role));

            identity.AddClaims(claims);

            var owin = ControllerContext.HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));
        }
        catch (Exception e)
        {
            logger.Error(e, "Error : ");
        }
    }
}