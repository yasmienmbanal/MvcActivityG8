using AspNetCoreGeneratedDocument;
using Microsoft.AspNetCore.Mvc;
using MvcMovie.Models;

namespace MvcMovie.Controllers;

public class AccountController : Controller
{
    private static List<Account> Accounts = new()
    {
        new Account { Id = 1, Username = "Joan", Email = "joan@gmail.com", Password = "123", CreatedAt = DateTime.Now },
        new Account { Id = 2, Username = "Carlo", Email = "carlo@gmail.com", Password = "456", CreatedAt = DateTime.Now },
    };

    public IActionResult Index()
    {
        return View(Accounts);
    }

    public IActionResult Create()
        {
            return View();
        }

    [HttpPost]
    public IActionResult Create(Account account)
    {
        
        account.Id = Accounts.Count > 0 ? Accounts.Max(a => a.Id) + 1 : 1;
        Accounts.Add(account);
        return RedirectToAction("Index");
    }

    public IActionResult Edit(int id)
    {
        var account = Accounts.FirstOrDefault(a => a.Id == id);
        return View(account);
    }


    [HttpPost]
    public IActionResult Edit(Account updatedAccount)
    {
        var existingAccount = Accounts.FirstOrDefault(a => a.Id == updatedAccount.Id);
        if (existingAccount != null)
        {
            existingAccount.Username = updatedAccount.Username;
            existingAccount.Email = updatedAccount.Email;
            existingAccount.Password = updatedAccount.Password;
        }
        return RedirectToAction("Index");
    }

    public IActionResult Delete(int id)
    {
        var account = Accounts.FirstOrDefault(a => a.Id == id);
        return View(account);
    }

    [HttpPost, ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        var account = Accounts.FirstOrDefault(a => a.Id == id);
        if (account != null)
        {
            Accounts.Remove(account);
        }
        return RedirectToAction("Index");
    }

    public IActionResult Login()
    {
        // Points to Views/Home/Login.cshtml
        return View("~/Views/Home/Login.cshtml");
    }

    [HttpPost]
    public IActionResult Login(string usernameEmail, string password)
    {
        var user = Accounts.FirstOrDefault(a => 
            (a.Username == usernameEmail || a.Email == usernameEmail) && a.Password == password);

        if (user != null)
        {
            return RedirectToAction("Index"); 
        }

        ViewBag.Error = "Invalid credentials";
        return View("~/Views/Home/Login.cshtml");
    }

   
    public IActionResult Register()
    {
        // Points to Views/Home/Register.cshtml
        return View("~/Views/Home/Register.cshtml");
    }

    [HttpPost]
    public IActionResult Register(Account account, string confirmPassword)
    {
        if (account.Password != confirmPassword)
        {
            ViewBag.Error = "Passwords do not match";
            return View("~/Views/Home/Register.cshtml", account);
        }

        account.Id = Accounts.Count > 0 ? Accounts.Max(a => a.Id) + 1 : 1;
        account.CreatedAt = DateTime.Now;
        Accounts.Add(account);
        
        return RedirectToAction("Login");
    }
}
