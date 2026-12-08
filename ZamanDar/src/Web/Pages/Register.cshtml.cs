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
            ModelState.AddModelError(string.Empty, error.Code.StartsWith("Password", StringComparison.Ordinal)
                ? Ui.Text("رمز عبور شرایط نوشته‌شده در فرم را ندارد.", "The password does not meet the requirements shown above.")
                : Ui.Text("ساخت حساب با این ایمیل ممکن نشد.", "Could not create an account with this email address."));
        }

        return Page();
    }

    public sealed class Registration : LoginModel.Credentials
    {
        [Required(ErrorMessageResourceType = typeof(Ui), ErrorMessageResourceName = nameof(Ui.ConfirmationRequired))]
        [Compare(nameof(Password), ErrorMessageResourceType = typeof(Ui), ErrorMessageResourceName = nameof(Ui.PasswordMismatch))]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
