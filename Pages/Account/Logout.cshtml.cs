using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace Airline.Pages.Account;
public class LogoutModel(SignInManager<IdentityUser> signIn):PageModel {public async Task<IActionResult> OnPostAsync(){await signIn.SignOutAsync();return RedirectToPage("/Index");}}
