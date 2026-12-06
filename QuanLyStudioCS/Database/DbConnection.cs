using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace QuanLyStudioCS.Database;

/// <summary>
/// Quản lý kết nối ADO.NET tới Microsoft SQL Server 2022.
/// Đọc cấu hình từ appsettings.json (không hardcode mật khẩu trong mã nguồn).
/// </summary>
public static class DbConnection
{
    public static string Host { get; private set; } = "localhost";
    public static string Port { get; private set; } = "1433";
    public static string DatabaseName { get; private set; } = "QuanLyStudio";
    public static string User { get; private set; } = "sa";
    public static string Password { get; private set; } = string.Empty;
    public static bool IsDemoMode { get; set; }

    static DbConnection()
    {
        LoadFromConfigFile();
    }

    public static void LoadFromConfigFile()
    {
        string[] candidates =
        [
            Path.Combine(AppContext.BaseDirectory, "appsettings.json"),
            Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json")
        ];

        string? filePath = candidates.FirstOrDefault(File.Exists);
        if (filePath is null)
            return;

        try
        {
            using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(filePath));
            if (doc.RootElement.TryGetProperty("Database", out JsonElement db))
            {
                if (db.TryGetProperty("Host", out var h)) Host = h.GetString()?.Trim() ?? Host;
                if (db.TryGetProperty("Port", out var p)) Port = p.GetString()?.Trim() ?? Port;
                if (db.TryGetProperty("Name", out var n)) DatabaseName = n.GetString()?.Trim() ?? DatabaseName;
                if (db.TryGetProperty("User", out var u)) User = u.GetString()?.Trim() ?? User;
                if (db.TryGetProperty("Password", out var pw)) Password = pw.GetString() ?? Password;
            }
        }
        catch
        {
            // Giữ giá trị mặc định nếu appsettings.json không đọc được
        }
    }

    public static void Configure(string host, string port, string databaseName, string user, string password)
    {
        Host = host.Trim();
        Port = port.Trim();
        DatabaseName = databaseName.Trim();
        User = user.Trim();
        Password = password;
    }

    public static string GetConnectionString()
    {
        var builder = new SqlConnectionStringBuilder
        {
            DataSource = string.IsNullOrWhiteSpace(Port) ? Host : $"{Host},{Port}",
            InitialCatalog = DatabaseName,
            UserID = User,
            Password = Password,
            Encrypt = false,
            TrustServerCertificate = true,
            ConnectTimeout = 3
        };
        return builder.ConnectionString;
    }

    public static SqlConnection OpenConnection()
    {
        var conn = new SqlConnection(GetConnectionString());
        conn.Open();
        return conn;
    }

    public static bool TestConnection()
    {
        try
        {
            using var conn = OpenConnection();
            return conn.State == System.Data.ConnectionState.Open;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Chuyển đổi mã lỗi SQL Server sang thông báo nghiệp vụ rõ ràng (tuyệt đối không âm thầm chuyển sang Demo).
    /// </summary>
    public static Exception TranslateSqlException(SqlException ex, string action) =>
        ex.Number switch
        {
            2627 or 2601 => new ArgumentException($"Dữ liệu bị trùng khóa chính hoặc giá trị duy nhất khi {action}."),
            547 => new InvalidOperationException($"Vi phạm ràng buộc khóa ngoại hoặc điều kiện kiểm tra (CHECK) khi {action}."),
            515 => new ArgumentException($"Thiếu dữ liệu bắt buộc (NOT NULL) khi {action}."),
            _ => new InvalidOperationException($"Lỗi SQL Server khi {action}: {ex.Message}", ex)
        };
}
