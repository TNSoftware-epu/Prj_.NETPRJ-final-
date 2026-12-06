using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace QuanLyStudioCS.Utils;

public static partial class ValidationUtil
{
    [GeneratedRegex(@"^[0-9]{12}$")]
    private static partial Regex CccdRegex();

    [GeneratedRegex(@"^(0|\+84)(3|5|7|8|9)[0-9]{8}$")]
    private static partial Regex VnPhoneRegex();

    [GeneratedRegex(@"^[A-Za-z0-9+_.-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$")]
    private static partial Regex EmailRegex();

    public static bool IsBlank([NotNullWhen(false)] string? value) => string.IsNullOrWhiteSpace(value);

    public static bool IsValidCccd(string? cccd) =>
        !IsBlank(cccd) && CccdRegex().IsMatch(cccd.Trim());

    public static bool IsValidVietnamPhone(string? phone) =>
        !IsBlank(phone) && VnPhoneRegex().IsMatch(phone.Trim());

    public static bool IsValidEmailOrEmpty(string? email) =>
        IsBlank(email) || EmailRegex().IsMatch(email.Trim());
}
