using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace Airline.Pages.Account;
public class RegisterModel(UserManager<IdentityUser> users,SignInManager<IdentityUser> signIn):PageModel {
 [BindProperty,Required(ErrorMessage="Введіть пошту"),EmailAddress(ErrorMessage="Некоректна пошта")] public string Email {get;set;}="";
 [BindProperty,Required(ErrorMessage="Введіть пароль"),MinLength(8,ErrorMessage="Мінімум 8 символів"),DataType(DataType.Password)] public string Password {get;set;}="";
 [BindProperty,Required(ErrorMessage="Повторіть пароль"),Compare(nameof(Password),ErrorMessage="Паролі не збігаються"),DataType(DataType.Password)] public string ConfirmPassword {get;set;}="";
 public async Task<IActionResult> OnPostAsync(){if(!ModelState.IsValid)return Page();var email=Email.Trim();var user=new IdentityUser{UserName=email,Email=email};var result=await users.CreateAsync(user,Password);if(!result.Succeeded){foreach(var error in result.Errors)ModelState.AddModelError("",error.Code.StartsWith("Password")?"Пароль не відповідає вимогам.":"Не вдалося створити обліковий запис. Перевірте пошту.");return Page();}var role=await users.AddToRoleAsync(user,"User");if(!role.Succeeded){await users.DeleteAsync(user);ModelState.AddModelError("","Не вдалося завершити реєстрацію.");return Page();}await signIn.SignInAsync(user,false);return RedirectToPage("/Index");}
}
