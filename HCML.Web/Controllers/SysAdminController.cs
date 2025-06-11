using Aims.Application.Repositories;
using AutoMapper;
using HCML.Data.Models;
using HCML.Data.ViewModels;
using HCML.Web.Models;
using HCML.Web.Providers;
using HCML.Web.Providers.QuartzJobs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MimeKit;
using Quartz;
using Serilog;
using ILogger = Serilog.ILogger;

namespace HCML.Web.Controllers;

public class SysAdminController : AdminController
{
    private readonly AnomaliesRegisterNotification _anomaliesRegisterNotification;
    private readonly IEmailService _emailService;
    private readonly ILogger _logger;
    private readonly ISchedulerFactory _schedulerFactory;
    private readonly IConfiguration Configuration;

    public SysAdminController(
        IEmailService emailService,
        AnomaliesRegisterNotification anomaliesRegisterNotification,
        ISchedulerFactory schedulerFactory,
        IConfiguration configuration,
        IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpAccessor) : base(unitOfWork, mapper,
        httpAccessor)
    {
        _emailService = emailService;
        _anomaliesRegisterNotification = anomaliesRegisterNotification;
        _schedulerFactory = schedulerFactory;
        Configuration = configuration;
        _logger = Log.ForContext<SysAdminController>();
    }

    public IActionResult Index()
    {
        var users = _unitofwork.UserRepository.Get().Select(x => new UserDto
        {
            CreatedOn = (x.CreatedOn ?? DateTime.Now).ToString("yyyy-MM-dd"),
            Email = x.Email,
            FirstName = x.FirstName,
            LastName = x.LastName,
            IsActive = x.IsActive,
            UserId = x.ID,
            Username = x.UserName
        }).ToList();
        var roles = _unitofwork.UserMod.AllUser();
        users.ForEach(d =>
            d.RoleNames = roles.Where(dr => dr.User.ID == d.UserId).Select(dr => dr.Role.Role).ToArray());
        return View(users);
    }

    public IActionResult AddUser()
    {
        return View();
    }

    [HttpPost]
    public IActionResult AddUser(
        [Bind("FirstName,LastName,Email,ConfirmPassword,Password,Username,IsActive")] UserDto user)
    {
        if (ModelState.IsValid)
            try
            {
                var urs = _unitofwork.UserMod.GetUser(user.Username, false);
                if (urs == null)
                {
                    var usr = new AimsUser();
                    _mapper.Map(user, usr);
                    usr.CreatedBy = _accessor.HttpContext?.User.Identity?.Name;
                    usr.CreatedOn = DateTime.Now;
                    //usr.Password = EncodeDecode.Encrypt(user.Password);
                    _unitofwork.UserMod.AddUser(usr);
                    return RedirectToAction("Index");
                }

                ModelState.AddModelError("Error",
                    "The username " + user.Username + " is already exist. Please change it.");
            }
            catch (Exception e)
            {
                var msg = e.Message;
                if (e.InnerException != null)
                    msg += $" {e.InnerException.Message}";
                ModelState.AddModelError("Error", msg);
            }

        return View(user);
    }

    public IActionResult EditUser(int id)
    {
        var usr = _unitofwork.UserRepository.GetById(id);
        var user = new UserDto();
        _mapper.Map(usr, user);


        var roles = _unitofwork.UserMod.GetRolesForUser(user.Username);
        if (roles != null)
            user.Roles = roles.Select(d => d.ID).ToArray();

        SetViewBags();
        return View(user);
    }

    public void SetViewBags()
    {
        var rr = _unitofwork.RoleRepository.Get().OrderBy(d => d.Role).ToList();

        ViewBag.Roles = new SelectList(rr, "ID", "Role");
    }

    [HttpPost]
    public IActionResult EditUser(
        [Bind("FirstName,LastName,Email,ConfirmPassword,Password,Username,UserId,Roles,IsActive")] UserDto user)
    {
        if (ModelState.IsValid)
        {
            var usr = _unitofwork.UserRepository.GetById(user.UserId);

            usr.FirstName = user.FirstName;
            usr.LastName = user.LastName;
            usr.Email = user.Email;
            //usr.Password = EncodeDecode.Encrypt( user.Password);
            usr.UserName = user.Username;
            usr.IsActive = user.IsActive;
            usr.ID = user.UserId;
            usr.ModifiedBy = _accessor.HttpContext?.User.Identity?.Name;
            usr.ModifiedOn = DateTime.Now;
            _unitofwork.UserRepository.Update(usr);
            _unitofwork.UserMod.DeleteRolesForUser(usr);
            if (user.Roles != null)
                foreach (var item in user.Roles)
                    _unitofwork.UserMod.AddRolesForUser(usr, item);

            var res = _unitofwork.Save();
            if (res > 0)
                return RedirectToAction("Index");
        }

        SetViewBags();
        return View(user);
    }

    public IActionResult DetailUser(int id)
    {
        var us = _unitofwork.UserRepository.GetById(id);
        var user = new UserDto();
        _mapper.Map(us, user);
        var r = _unitofwork.UserMod.GetRolesForUser(user.Username);
        ViewBag.Roles = string.Join(",", r.Select(d => d.Role).ToArray());
        return View(user);
    }

    public IActionResult DeleteUser(int id)
    {
        var us = _unitofwork.UserRepository.GetById(id);
        var user = new UserDto();
        _mapper.Map(us, user);
        var r = _unitofwork.UserMod.GetRolesForUser(user.Username);
        ViewBag.Roles = string.Join(",", r.Select(d => d.Role).ToArray());
        return View(user);
    }


    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteUserConfirmed(int UserId)
    {
        var u = _unitofwork.UserRepository.GetById(UserId);
        var ur = _unitofwork.UserMod.DeleteRolesForUser(u);
        _unitofwork.UserRepository.Delete(u);
        var res = _unitofwork.Save();
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Test()
    {
        var triggerMetaData = await GetQuartzTriggerState();

        return View(triggerMetaData);
    }

    private async Task<TriggerMetaData> GetQuartzTriggerState()
    {
        var sch = await _schedulerFactory.GetScheduler();

        var status = await sch.GetTriggerState(new TriggerKey(nameof(ExportWorkPack)));
        var statusSapNotif = await sch.GetTriggerState(new TriggerKey(nameof(ImportSapNotification)));
        var statusAnomalies = await sch.GetTriggerState(new TriggerKey(nameof(AnomaliesRegisterNotification)));

        var tWorkPack = await sch.GetTrigger(new TriggerKey(nameof(ExportWorkPack)));
        var tAnomalies = await sch.GetTrigger(new TriggerKey(nameof(AnomaliesRegisterNotification)));

        var tImportSap = await sch.GetTrigger(new TriggerKey(nameof(ImportSapNotification)));


        var triggerMetaData = new TriggerMetaData();
        if (tWorkPack != null)
            triggerMetaData.States.Add(nameof(ExportWorkPack),
                new TriggerStatus(status, tWorkPack.GetNextFireTimeUtc()!.Value.AddHours(7)));
        if (tImportSap != null)
            triggerMetaData.States.Add(nameof(ImportSapNotification),
                new TriggerStatus(statusSapNotif, tImportSap.GetNextFireTimeUtc()!.Value.AddHours(7)));
        if (tAnomalies != null)
            triggerMetaData.States.Add(nameof(AnomaliesRegisterNotification),
                new TriggerStatus(statusAnomalies, tAnomalies.GetNextFireTimeUtc()!.Value.AddHours(7)));
        return triggerMetaData;
    }

    [HttpPost]
    public async Task<IActionResult> AnomaliesTest()
    {
        try
        {
            await _anomaliesRegisterNotification.Run();
            return Ok();
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex);
        }
    }

    [HttpPost]
    public IActionResult MailTest(string emailaddress)
    {
        try
        {
            var message = new MimeMessage();

            var mimeMessage = new MimeMessage();
            mimeMessage.From.Add(MailboxAddress.Parse(AIMSConfig.MailDoNotReply));

            foreach (var item in emailaddress.Split(',')) mimeMessage.To.Add(MailboxAddress.Parse(item));
            mimeMessage.Subject = "AIMS Email Test.";
            mimeMessage.Priority = MessagePriority.Normal;
            mimeMessage.Body = new TextPart("html")
            {
                Text = @"This is a test email to send out notification.<br/>

<p>
<small>
<b>
This is an automated notification sent from AIMS Software, no need to reply this message.
</b>
</small>
</p>"
            };
            _emailService.SendMail(mimeMessage);
            return Ok();
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex);
        }
    }

    [HttpPost]
    public async Task<IActionResult> StartQuartz()
    {
        _logger.Information("Starting Quartz Scheduler");
        await CustomerQuartzScheduleManager.StartScheduler(Configuration, _schedulerFactory);

        _logger.Information("Started Quartz Scheduler");

        return Ok();
    }


    [HttpPost]
    public async Task<IActionResult> StopQuartz()
    {
        _logger.Information("Pausing Quartz Scheduler");

        var sch = await _schedulerFactory.GetScheduler();
        await sch.PauseAll(CancellationToken.None);

        _logger.Information("Paused Quartz Scheduler");

        return Ok();
    }

    [HttpGet]
    public async Task<IActionResult> QuartzStatus()
    {
        var st = await GetQuartzTriggerState();


        return PartialView("_QuartzStatus", st);
    }
}