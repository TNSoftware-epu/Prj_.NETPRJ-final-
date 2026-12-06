using System.Security;
using QuanLyStudioCS.Models;

namespace QuanLyStudioCS.Utils;

/// <summary>
/// Quản lý phiên đăng nhập và kiểm soát phân quyền RBAC ở tầng nghiệp vụ/Repository.
/// </summary>
public static class SessionManager
{
    public static TaiKhoan? CurrentUser { get; private set; }

    public static bool IsLoggedIn => CurrentUser is not null;

    public static string CurrentUsername => CurrentUser?.TenDangNhap ?? "system";

    public static string CurrentRole => CurrentUser?.VaiTro ?? string.Empty;

    public static void Login(TaiKhoan user) => CurrentUser = user;

    public static void Logout() => CurrentUser = null;

    public static void RequireRole(params string[] allowedRoles)
    {
        if (CurrentUser is null)
            throw new SecurityException("Bạn chưa đăng nhập hệ thống.");

        string role = CurrentUser.VaiTro;
        if (allowedRoles.Any(r => string.Equals(r, role, StringComparison.OrdinalIgnoreCase)))
            return;

        throw new SecurityException($"Tài khoản vai trò '{role}' không có quyền thực hiện thao tác này.");
    }

    public static bool VerifyCurrentPassword(string? rawPassword) =>
        CurrentUser is not null && rawPassword is not null
        && PasswordUtil.Matches(rawPassword, CurrentUser.MatKhauHash);
}
