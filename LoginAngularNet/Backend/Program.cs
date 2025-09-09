using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Configure CORS to allow Angular dev server (http://localhost:4200) and Visual Studio ports if needed
var allowedOrigin = builder.Configuration["AllowedOrigin"] ?? "http://localhost:4200";
builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend", p =>
    {
        p.WithOrigins(allowedOrigin)
         .AllowAnyHeader()
         .AllowAnyMethod()
         .AllowCredentials();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "auth_cookie";
        options.Cookie.SameSite = SameSiteMode.None;        // cross-site with Angular during dev on different port
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // dev: if testing on http, set to None
        options.LoginPath = "/api/unauthorized";
        options.AccessDeniedPath = "/api/forbidden";
        options.SlidingExpiration = true;
        options.ExpireTimeSpan = TimeSpan.FromHours(4);
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("frontend");
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

// Simple record for login payload
record LoginDto(string Username, string Password);

// Health check
app.MapGet("/", () => Results.Ok(new { ok = true, name = "AuthApi" }));

// Login endpoint: validates and issues cookie
app.MapPost("/api/login", async (HttpContext http, LoginDto dto) =>
{
    // DEMO validation: accept any non-empty username/password; you can plug a DB here.
    if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
        return Results.BadRequest(new { message = "Usuario y contraseña son requeridos." });

    // Create claims
    var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, dto.Username),
        new Claim("username", dto.Username)
    };

    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    var principal = new ClaimsPrincipal(claimsIdentity);

    var authProps = new AuthenticationProperties
    {
        IsPersistent = true,
        ExpiresUtc = DateTimeOffset.UtcNow.AddHours(4),
        AllowRefresh = true
    };

    await http.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProps);

    // OPTIONAL: also set a readable cookie with the username (for UI convenience only; not used for auth)
    http.Response.Cookies.Append(
        "username",
        dto.Username,
        new CookieOptions
        {
            SameSite = SameSiteMode.None,
            Secure = true,
            HttpOnly = false,
            Expires = DateTimeOffset.UtcNow.AddHours(4)
        });

    return Results.Ok(new { message = "Autenticado", username = dto.Username });
})
.WithName("Login")
.AllowAnonymous();

// Current user endpoint (requires auth)
app.MapGet("/api/me", (ClaimsPrincipal user) =>
{
    if (!user.Identity?.IsAuthenticated ?? true)
        return Results.Unauthorized();

    var name = user.Identity?.Name ?? user.FindFirst("username")?.Value ?? "desconocido";
    return Results.Ok(new { authenticated = true, username = name });
})
.RequireAuthorization();

// Logout endpoint
app.MapPost("/api/logout", async (HttpContext http) =>
{
    await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

    http.Response.Cookies.Delete("username", new CookieOptions
    {
        SameSite = SameSiteMode.None,
        Secure = true
    });

    return Results.Ok(new { message = "Sesión cerrada" });
})
.RequireAuthorization();

// Helper endpoints for redirects
app.MapGet("/api/unauthorized", () => Results.Unauthorized());
app.MapGet("/api/forbidden", () => Results.StatusCode(StatusCodes.Status403Forbidden));

app.Run();
