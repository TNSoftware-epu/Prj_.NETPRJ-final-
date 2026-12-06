namespace QuanLyStudioCS.Models;

/// <summary>
/// Kiểu liệt kê vòng đời trạng thái Đơn hàng dịch vụ.
/// </summary>
public enum TrangThaiDonHang
{
    ChoChup,
    DaDatCoc,
    DangChup,
    DaHoanTat,
    DaHuy
}

public static class TrangThaiDonHangExtensions
{
    private static readonly (TrangThaiDonHang Value, string Label)[] Map =
    [
        (TrangThaiDonHang.ChoChup, "Chờ chụp"),
        (TrangThaiDonHang.DaDatCoc, "Đã đặt cọc"),
        (TrangThaiDonHang.DangChup, "Đang chụp"),
        (TrangThaiDonHang.DaHoanTat, "Đã hoàn tất"),
        (TrangThaiDonHang.DaHuy, "Đã hủy")
    ];

    public static string ToLabel(this TrangThaiDonHang status) =>
        Map.First(m => m.Value == status).Label;

    public static TrangThaiDonHang FromLabel(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return TrangThaiDonHang.ChoChup;

        string normalized = value.Trim();
        foreach (var item in Map)
        {
            if (string.Equals(item.Label, normalized, StringComparison.OrdinalIgnoreCase)
                || string.Equals(item.Value.ToString(), normalized, StringComparison.OrdinalIgnoreCase))
            {
                return item.Value;
            }
        }
        throw new ArgumentException($"Trạng thái đơn hàng không hợp lệ: {value}");
    }

    public static string[] AllLabels() => Map.Select(m => m.Label).ToArray();
}
