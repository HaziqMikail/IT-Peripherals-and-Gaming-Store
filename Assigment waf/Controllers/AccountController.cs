using System.Security.Cryptography;
using System.Text;
using Assigment_waf.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Assigment_waf.Controllers;

// Handles user registration, login, and logout
public class AccountController : Controller
{
    private readonly string _connStr;

    public AccountController(IConfiguration config)
    {
        _connStr = config.GetConnectionString("Gearhub")!;
    }

    [HttpGet]
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost]
    public IActionResult Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        using var conn = new SqlConnection(_connStr);
        conn.Open();

        // Check if email already exists
        using (var checkCmd = new SqlCommand("SELECT COUNT(1) FROM dbo.AppUser WHERE Email = @Email", conn))
        {
            checkCmd.Parameters.AddWithValue("@Email", model.Email.Trim());
            if ((int)checkCmd.ExecuteScalar() > 0)
            {
                ModelState.AddModelError(nameof(model.Email), "Email is already registered.");
                return View(model);
            }
        }

        string passwordHash = HashPassword(model.Password);
        int newUserId;

        using (var insertCmd = new SqlCommand(@"INSERT INTO dbo.AppUser (FullName, Email, PasswordHash, Role)
                                                VALUES (@FullName, @Email, @PasswordHash, 'Customer');
                                                SELECT CAST(SCOPE_IDENTITY() AS INT);", conn))
        {
            insertCmd.Parameters.AddWithValue("@FullName", model.FullName.Trim());
            insertCmd.Parameters.AddWithValue("@Email", model.Email.Trim());
            insertCmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
            newUserId = (int)insertCmd.ExecuteScalar();
        }

        HttpContext.Session.SetInt32("UserId", newUserId);
        HttpContext.Session.SetString("UserName", model.FullName.Trim());
        HttpContext.Session.SetString("UserRole", "Customer");

        TempData["Success"] = "Registration successful!";
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Login() => View(new LoginViewModel());

    [HttpPost]
    public IActionResult Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        using var conn = new SqlConnection(_connStr);
        conn.Open();

        AppUser? user = null;
        using (var cmd = new SqlCommand("SELECT * FROM dbo.AppUser WHERE Email = @Email", conn))
        {
            cmd.Parameters.AddWithValue("@Email", model.Email.Trim());
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                user = new AppUser
                {
                    UserId = (int)reader["UserId"],
                    FullName = reader["FullName"].ToString()!,
                    Email = reader["Email"].ToString()!,
                    PasswordHash = reader["PasswordHash"].ToString()!,
                    Role = reader["Role"].ToString()!
                };
            }
        }

        string inputHash = HashPassword(model.Password);
        bool isValid = user != null && (user.PasswordHash == inputHash || user.PasswordHash == model.Password);

        if (!isValid || user == null)
        {
            ModelState.AddModelError("", "Invalid email or password.");
            return View(model);
        }

        // Upgrade seeded plain-text password to SHA-256 hash on first login
        if (user.PasswordHash == model.Password)
        {
            using var upgradeCmd = new SqlCommand("UPDATE dbo.AppUser SET PasswordHash = @Hash WHERE UserId = @Id", conn);
            upgradeCmd.Parameters.AddWithValue("@Hash", inputHash);
            upgradeCmd.Parameters.AddWithValue("@Id", user.UserId);
            upgradeCmd.ExecuteNonQuery();
        }

        HttpContext.Session.SetInt32("UserId", user.UserId);
        HttpContext.Session.SetString("UserName", user.FullName);
        HttpContext.Session.SetString("UserRole", user.Role);

        TempData["Success"] = $"Welcome back, {user.FullName}!";
        return user.Role == "Admin"
            ? RedirectToAction("Dashboard", "Admin")
            : RedirectToAction("Index", "Home");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        TempData["Success"] = "You have been logged out.";
        return RedirectToAction("Index", "Home");
    }

    // Hash password with SHA-256 before storing or comparing
    private static string HashPassword(string password)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }
}
