
using Google.Authenticator;
using Google2FADemo.Data;
using Google2FADemo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Client;
using Microsoft.Practices.EnterpriseLibrary.Data;
using SimpleBase;
using System.Buffers.Text;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Text;


namespace Google2FADemo.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IConfiguration _config;
        private readonly GoogleDbContext _dbContext;

        public HomeController(ILogger<HomeController> logger, IConfiguration config, GoogleDbContext context)
        {
            _logger = logger;
            _config = config;
            _dbContext = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public ActionResult Login()
        {
            HttpContext.Session.Clear();
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpPost]
        public ActionResult Login(LoginModel login)
        { 
            bool isSetupCodeGenerated = false;
            bool status = false;

            if (HttpContext.Session.GetString("UserName") == null 
                || HttpContext.Session.GetString("IsValidTwoFactorAuthentication") == null
                || !bool.Parse(HttpContext.Session.GetString("IsValidTwoFactorAuthentication")))
            {
                string googleAuthKey = _config["GoogleAuthKey"];
                string UserUniqueKey = (login.UserName + "U1d2A3y4");

                byte[] rawBytes = System.Text.Encoding.UTF8.GetBytes(UserUniqueKey);

                string UserUniqueKeyB32 = Base32.Crockford.Encode(rawBytes, padding: true);

                //Database db = new Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase(_config.GetConnectionString("default"));

                //DbCommand cmd = db.GetSqlStringCommand(
                //    "SELECT * FROM tblUser WHERE Username = @Username AND Password = @Password");
                //db.AddInParameter(cmd, "Username", DbType.String, login.UserName);
                //db.AddInParameter(cmd, "Password", DbType.String, login.Password);
                //DataSet result = db.ExecuteDataSet(cmd);

                var user = _dbContext.Users.FirstOrDefault(u => u.UserName == login.UserName);

                if (user != null) 
                {
                    HttpContext.Session.SetString("UserName", login.UserName);
                    HttpContext.Session.SetString("UserUniqueKey", UserUniqueKey);

                    status = true;

                    isSetupCodeGenerated = user.isSetupCode;


                    if (!isSetupCodeGenerated)
                    {
                        TwoFactorAuthenticator TwoFacAutn = new TwoFactorAuthenticator();
                        var setupInfo = TwoFacAutn.GenerateSetupCode("Demo Login", login.UserName,
                               UserUniqueKey, false, 300);

                        ViewBag.BarcodeImageUrl = setupInfo.QrCodeSetupImageUrl;
                        ViewBag.SetupCode = setupInfo.ManualEntryKey;

                        user.isSetupCode = true;
                        _dbContext.SaveChanges();
                    }
                }

                
            }
            else
            {
                return RedirectToAction("Index");
            }
            ViewBag.isSetupCodeGenerated = isSetupCodeGenerated;
            ViewBag.Status = status;
            return View();
        }
        public ActionResult TwoFactorAuthenticate()
        {
            var token = HttpContext.Request.Form["CodeDigit"];
            TwoFactorAuthenticator TwoFacAuth = new TwoFactorAuthenticator();
            string UserUniqueKey = HttpContext.Session.GetString("UserUniqueKey");

            bool isValid = TwoFacAuth.ValidateTwoFactorPIN(UserUniqueKey, token, false);
            if (!isValid) 
            {
                HttpContext.Session.SetString("IsValidTwoFactorAuthentication", "true");
                return RedirectToAction("Index");
            }

            ViewBag.Message = "Google Two Factor PIN is expired or wrong";
            return RedirectToAction("Login");

        }

        public ActionResult LogOff() 
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
