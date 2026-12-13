using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace Airline.Pages.Account;
public class LoginModel(SignInManager<IdentityUser> signIn):PageModel {
 [BindProperty,Required(ErrorMessage="Введіть пошту"),EmailAddress(ErrorMessage="Некоректна пошта")] public string Email {get;set;}="";
 [BindProperty,Required(ErrorMessage="Введіть пароль"),DataType(DataType.Password)] public string Password {get;set;}="";
 [BindProperty(SupportsGet=true)] public string? ReturnUrl {get;set;}
 public async Task<IActionResult> OnPostAsync(){if(!ModelState.IsValid)return Page();var result=await signIn.PasswordSignInAsync(Email.Trim(),Password,false,true);if(result.Succeeded)return LocalRedirect(Url.IsLocalUrl(ReturnUrl)?ReturnUrl!:"/");ModelState.AddModelError("",result.IsLockedOut?"Забагато спроб. Спробуйте пізніше.":"Неправильна пошта або пароль.");return Page();}
}
