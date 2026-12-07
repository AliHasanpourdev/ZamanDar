using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZamanDar.Infrastructure.Identity;

namespace ZamanDar.Web.Pages;

[AllowAnonymous]
public sealed class RegisterModel(UserManager<ApplicationUser> users) : PageModel
{
    [BindProperty]
    public Registration Input { get; set; } = new();

    public IActionResult OnGet() => User.Identity?.IsAuthenticated == true ? RedirectToPage("/Index") : Page();

    public async Task<IActionResult> OnPostAsync()
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToPage("/Index");
        if (!ModelState.IsValid) return Page();

        var email = Input.Email.Trim();
        var result = await users.CreateAsync(new ApplicationUser { UserName = email, Email = email }, Input.Password);
        if (result.Succeeded) return RedirectToPage("/Login", new { registered = 1 });

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return Page();
    }

    public sealed class Registration : LoginModel.Credentials
    {
        [Required, Compare(nameof(Password)), DataType(DataType.Password), Display(Name = "Confirm password")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
