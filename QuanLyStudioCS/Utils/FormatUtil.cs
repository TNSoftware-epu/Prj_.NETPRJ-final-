using System.Globalization;

namespace QuanLyStudioCS.Utils;

public static class FormatUtil
{
    private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");

    public static string FormatVnd(long amount) =>
        string.Format(ViCulture, "{0:N0} đ", amount);

    public static string FormatDate(DateOnly date) =>
        date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

    public static string FormatDateTime(DateTime dt) =>
        dt.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
}
