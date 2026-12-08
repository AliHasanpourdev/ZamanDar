using System.Globalization;

namespace ZamanDar.Web.Pages;

public static class Ui
{
    public static bool Persian => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "fa";

    public static string Text(string persian, string english) => Persian ? persian : english;

    public static string EmailRequired => Text("ایمیل را وارد کن.", "Enter your email address.");
    public static string EmailInvalid => Text("آدرس ایمیل معتبر نیست.", "Enter a valid email address.");
    public static string PasswordRequired => Text("رمز عبور را وارد کن.", "Enter your password.");
    public static string ConfirmationRequired => Text("رمز عبور را دوباره وارد کن.", "Enter your password again.");
    public static string PasswordMismatch => Text("رمز عبور و تکرار آن یکسان نیستند.", "The passwords do not match.");

    public static string Date(DateTimeOffset? value, bool includeTime = true) => value is { } date
        ? date.UtcDateTime.ToString("d", CultureInfo.CurrentUICulture) +
            (includeTime ? date.UtcDateTime.ToString(" HH:mm 'UTC'", CultureInfo.InvariantCulture) : string.Empty)
        : "—";
}
