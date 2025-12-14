using Microsoft.AspNetCore.Mvc;

namespace CorrectionTodo.Controllers
{
    public class AccountController : Controller
    {
        
    
    
        public IActionResult Login()
        {
            return View();
        }

      
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            
            if (!string.IsNullOrEmpty(username))
            {
               
                HttpContext.Session.SetString("Username", username);
                return RedirectToAction("Index", "Todos");
            }

            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("Username");
            return RedirectToAction("Login");
        }
    }
}
    



