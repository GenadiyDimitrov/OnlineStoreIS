using Microsoft.AspNetCore.Identity;

namespace OnlineStoreIS.Helpers;

public static class IdentityRequirements
{
    public static void Configure(this IdentityOptions options)
    {
        options.SignIn.RequireConfirmedAccount = SignIn.RequireConfirmedAccount;
        options.SignIn.RequireConfirmedEmail = SignIn.RequireConfirmedEmail;
        options.SignIn.RequireConfirmedPhoneNumber = SignIn.RequireConfirmedPhoneNumber;

        options.Password.RequireDigit = Password.RequireDigit;
        options.Password.RequireNonAlphanumeric = Password.RequireNonAlphanumeric;
        options.Password.RequireUppercase = Password.RequireUppercase;
        options.Password.RequireLowercase = Password.RequireLowercase;
        options.Password.RequiredLength = Password.RequiredLength;
        options.Password.RequiredUniqueChars = Password.RequiredUniqueChars;

        options.User.RequireUniqueEmail = User.RequireUniqueEmail;
        options.User.AllowedUserNameCharacters = User.AllowedUserNameCharacters;
    }
    public static class Password
    {
        public const bool RequireLowercase = false;
        public const bool RequireUppercase = false;
        public const bool RequireDigit = false;
        public const bool RequireNonAlphanumeric = false;
        public const int RequiredUniqueChars = 0;
        public const int RequiredLength = 3;
        public const int MaximumLength = 100;
    }
    public static class SignIn
    {
        public const bool RequireConfirmedAccount = false;
        public const bool RequireConfirmedEmail = false;
        public const bool RequireConfirmedPhoneNumber = false;
    }
    public static class User
    {
        public const int MinimumLenght = 3;
        public const int MaximumLength = 100;
        public const bool RequireUniqueEmail = false;
        public const string AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@ абвгдеёжзийклмнопрстуфхцчшщъыьэюяАБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";
    }
}
