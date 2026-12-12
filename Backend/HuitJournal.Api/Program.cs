using System.Text;
using System.Security.Cryptography;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Data.SqlClient;
using HuitJournal.Api.Configuration;
using HuitJournal.Api.Data;
using HuitJournal.Api.Services;
using HuitJournal.Api.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
if (!builder.Environment.IsProduction())
    builder.Configuration.AddUserSecrets(System.Reflection.Assembly.GetExecutingAssembly(), optional: true);
// Local secrets supply defaults; environment and command-line overrides retain precedence.
builder.Configuration.AddEnvironmentVariables();
builder.Configuration.AddCommandLine(args);

// Development credentials are loaded through .NET User Secrets; production uses environment variables / secret store.

if (!builder.Environment.IsProduction())
{
    var localSecrets = new Dictionary<string, string?>();
    if (string.IsNullOrWhiteSpace(builder.Configuration["Jwt:Key"]))
        localSecrets["Jwt:Key"] = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
    if (string.IsNullOrWhiteSpace(builder.Configuration["EmailVerification:HmacSecretKey"]))
        localSecrets["EmailVerification:HmacSecretKey"] = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
    if (builder.Environment.IsEnvironment("Testing"))
    {
        localSecrets["EmailVerification:SimulateDeliveryInDev"] = "true";
        localSecrets["EmailVerification:EnableBackgroundDispatcher"] = "false";
    }
    builder.Configuration.AddInMemoryCollection(localSecrets);
}

if (builder.Environment.IsProduction())
{
    if (builder.Configuration.GetSection("EmailVerification:DeliveryRecipientAllowList").Get<string[]>() is { Length: > 0 })
        throw new InvalidOperationException("Production không được sử dụng danh sách giới hạn người nhận của bản demo.");
    var otpKey = builder.Configuration["EmailVerification:HmacSecretKey"];
        if (string.IsNullOrWhiteSpace(otpKey) || Encoding.UTF8.GetByteCount(otpKey) < 32)
        throw new InvalidOperationException("Production yêu cầu EmailVerification:HmacSecretKey riêng (ít nhất 32 byte).");
    if (builder.Configuration.GetValue<bool>("EmailVerification:SimulateDeliveryInDev"))
        throw new InvalidOperationException("Production không được phép giả lập gửi thư xác nhận.");
    if (string.IsNullOrWhiteSpace(builder.Configuration["EmailVerification:SmtpUsername"]) ||
        string.IsNullOrWhiteSpace(builder.Configuration["EmailVerification:SmtpPassword"]))
        throw new InvalidOperationException("Production yêu cầu cấu hình SMTP thật để gửi mã xác nhận.");
    if (!Uri.TryCreate(builder.Configuration["EmailVerification:PublicWebBaseUrl"], UriKind.Absolute, out var publicWebUrl) ||
        publicWebUrl.Scheme != Uri.UriSchemeHttps)
        throw new InvalidOperationException("Production yêu cầu EmailVerification:PublicWebBaseUrl là URL HTTPS của Web.");
}

// 1. Cấu hình DbContext kết nối SQL Server
var configuredConnectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (builder.Environment.IsProduction())
{
    var configuredDatabase = string.IsNullOrWhiteSpace(configuredConnectionString)
        ? null
        : new SqlConnectionStringBuilder(configuredConnectionString);
    if (configuredDatabase is null ||
        string.IsNullOrWhiteSpace(configuredDatabase.InitialCatalog) ||
        configuredDatabase.DataSource is "." or ".\\CSSQL22" or ".\\SQLEXPRESS" or "(localdb)\\MSSQLLocalDB")
        throw new InvalidOperationException("Production yêu cầu ConnectionStrings:DefaultConnection trỏ tới SQL Server công khai đã cấu hình.");
}

var connectionString = configuredConnectionString
    ?? "Server=.\\CSSQL22;Database=QL_TapChiKhoaHoc;Integrated Security=True;TrustServerCertificate=True;";

if (builder.Environment.IsEnvironment("Testing"))
{
    // Recovery/lifecycle acceptance can use an explicitly named local clone without
    // sharing its outbox with a development server serving the original demo DB.
    var testingDatabase = builder.Configuration["Testing:DatabaseName"] ?? "QL_TapChiKhoaHoc_Test";
    var sqlTarget = new SqlConnectionStringBuilder(connectionString);
    var validName = testingDatabase == "QL_TapChiKhoaHoc_Test" ||
        System.Text.RegularExpressions.Regex.IsMatch(testingDatabase, @"^QL_TapChiKhoaHoc_Test_[A-Za-z0-9_]{1,70}$");
    var localServer = sqlTarget.DataSource is "." or "(local)" or "localhost" or ".\\CSSQL22" or ".\\SQLEXPRESS";
    if (!validName || !localServer || !string.Equals(sqlTarget.InitialCatalog, testingDatabase, StringComparison.OrdinalIgnoreCase))
        throw new InvalidOperationException("Testing phải kết nối database local được khai báo tường minh, thuộc nhóm QL_TapChiKhoaHoc_Test.");
}

builder.Services.AddDbContext<QLTapChiKhoaHocContext>(options =>
    options.UseSqlServer(connectionString));

// 2. Đăng ký Services & Cấu hình Email Verification
builder.Services.Configure<EmailVerificationSettings>(builder.Configuration.GetSection("EmailVerification"));
builder.Services.Configure<OrcidSettings>(builder.Configuration.GetSection("Orcid"));
builder.Services.AddHttpClient("OrcidOAuth", client => client.Timeout = TimeSpan.FromSeconds(20));
builder.Services.AddHttpClient("DoiVerification", client => client.Timeout = TimeSpan.FromSeconds(15))
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
builder.Services.AddScoped<OrcidOAuthService>();
builder.Services.AddScoped<IEmailVerificationService, EmailVerificationService>();
builder.Services.AddScoped<IEmailSenderService, EmailSenderService>();
builder.Services.AddHostedService<EmailOutboxDispatcherService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<JournalWorkflowService>();
builder.Services.AddHostedService<IssueReleaseSchemaUpgrade>();
builder.Services.AddScoped<WorkflowMaintenanceService>();
builder.Services.AddScoped<IssuePublicationService>();
builder.Services.AddScoped<DatabaseBackupService>();
builder.Services.AddSingleton<NativeRecoveryGate>();
builder.Services.AddSingleton<NativeBackupService>();
builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(o => o.MultipartBodyLengthLimit = 125L * 1024 * 1024);
builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestBodySize = 125L * 1024 * 1024);
builder.Services.AddScoped<IBaiBaoService, BaiBaoService>();
builder.Services.AddScoped<ISoTapChiService, SoTapChiService>();
builder.Services.AddScoped<IPhanBienService, PhanBienService>();
builder.Services.AddScoped<INotificationService, NotificationService>();

// 3. Cấu hình JWT Authentication
var jwtKey = builder.Configuration["Jwt:Key"] ?? "";
if (builder.Environment.IsProduction() &&
    (string.IsNullOrWhiteSpace(jwtKey) || Encoding.UTF8.GetByteCount(jwtKey) < 32))
    throw new InvalidOperationException("Production yêu cầu Jwt:Key riêng (ít nhất 32 byte), đặt qua biến môi trường hoặc secret store.");
var issuer = builder.Configuration["Jwt:Issuer"] ?? "HuitJournal";
var audience = builder.Configuration["Jwt:Audience"] ?? "HuitJournalUsers";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.Events = new JwtBearerEvents
    {
        OnTokenValidated = async ctx =>
        {
            var recoveryGate = ctx.HttpContext.RequestServices.GetRequiredService<NativeRecoveryGate>();
            if (!recoveryGate.SessionIsCurrent(ctx.Principal))
            { ctx.Fail("Database đã được khôi phục. Vui lòng đăng nhập lại."); return; }
            var db = ctx.HttpContext.RequestServices.GetRequiredService<QLTapChiKhoaHocContext>();
            if (!int.TryParse(ctx.Principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var id) ||
                !await db.NguoiDungs.AnyAsync(u => u.MaNguoiDung == id && u.TrangThai)) { ctx.Fail("Tài khoản không còn hoạt động."); return; }
            var version = await db.WorkflowRecords.AsNoTracking().Where(r => r.UserId == id && r.Kind == "AuthVersion" && r.State == "Active")
                .OrderByDescending(r => r.UpdatedUtc).Select(r => r.Id.ToString()).FirstOrDefaultAsync();
            // SQL CONVERT(varchar, uniqueidentifier) and Guid.ToString() can differ in casing.
            // Compare the GUID identity so the first login after creating a version remains valid.
            if (!Guid.TryParse(ctx.Principal?.FindFirst("session_version")?.Value, out var tokenVersion) ||
                !Guid.TryParse(version, out var currentVersion) || tokenVersion != currentVersion)
                ctx.Fail("Phiên đăng nhập đã hết hiệu lực.");
        }
    };

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ValidateIssuer = true,
        ValidIssuer = issuer,
        ValidateAudience = true,
        ValidAudience = audience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// 4. Chỉ cho phép origin đã cấu hình khi triển khai; môi trường phát triển giữ cổng Web riêng.
builder.Services.AddCors(options =>
{
    options.AddPolicy("WebClient", policy =>
    {
        if (!builder.Environment.IsProduction())
            policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
        else
        {
            var origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
            if (origins.Length > 0) policy.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod();
        }
    });
});

// 5. Cấu hình Controllers & OpenAPI
builder.Services.AddControllers(options => options.Filters.Add<DesktopDeltaFilter>())
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(e => e.Value?.Errors.Count > 0)
                .ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value!.Errors.Select(err => err.ErrorMessage).ToArray()
                );

            var firstError = errors.Values.SelectMany(v => v).FirstOrDefault() 
                ?? "Dữ liệu nhập vào chưa hợp lệ. Vui lòng kiểm tra lại các trường được đánh dấu đỏ.";

            return new Microsoft.AspNetCore.Mvc.BadRequestObjectResult(new
            {
                success = false,
                requiresVerification = false,
                message = firstError,
                errors = errors
            });
        };
    });
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();
// Compress only editorial/workflow JSON reads. This preserves the JSON/delta
// contract while avoiding large cold snapshots timing out on desktop clients.
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
    options.MimeTypes = ["application/json"];
});
builder.Services.Configure<BrotliCompressionProviderOptions>(options => options.Level = System.IO.Compression.CompressionLevel.Optimal);
builder.Services.Configure<GzipCompressionProviderOptions>(options => options.Level = System.IO.Compression.CompressionLevel.Optimal);
// Public read pages (home, archives, issue detail) are the same for every visitor: keep each answer
// for 60 seconds so a burst of visitors costs one database query. Signed-in requests are never cached.
builder.Services.AddOutputCache(options => options.AddPolicy("public", policy => policy.Expire(TimeSpan.FromSeconds(60))));
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddFixedWindowLimiter("native-recovery", opt =>
    {
        opt.PermitLimit = 90;
        opt.Window = TimeSpan.FromMinutes(1);
        opt.QueueLimit = 0;
    });
    options.AddFixedWindowLimiter("auth", opt =>
    {
        opt.PermitLimit = 30;
        opt.Window = TimeSpan.FromMinutes(1);
        opt.QueueLimit = 0;
    });
    // Login: each client IP may try 30 times per minute (computer labs share one IP).
    options.AddPolicy("login", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 30, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.ContentType = "application/json; charset=utf-8";
        await context.HttpContext.Response.WriteAsync(
            "{\"message\":\"Bạn thao tác quá nhiều lần. Vui lòng đợi 1 phút rồi thử lại.\"}", token);
    };
    options.AddFixedWindowLimiter("general", opt =>
    {
        opt.PermitLimit = 150;
        opt.Window = TimeSpan.FromMinutes(1);
        opt.QueueLimit = 0;
    });
});

var app = builder.Build();

// 6. Pipeline cấu hình
if (app.Environment.IsProduction()) app.UseHttpsRedirection();
app.UseWhen(context => (HttpMethods.IsGet(context.Request.Method)
        || HttpMethods.IsPost(context.Request.Method) && context.Request.Path == "/api/workflows/read-batch")
    && (context.Request.Path.StartsWithSegments("/api/desktop-editorial")
        || context.Request.Path.StartsWithSegments("/api/workflows")
        || IsPublicRead(context)),
    branch => branch.UseResponseCompression());

// Let browsers (and the Vercel proxy) reuse public read answers for a minute.
app.Use(async (context, next) =>
{
    if (IsPublicRead(context) && !context.Request.Headers.ContainsKey("Authorization"))
        context.Response.OnStarting(() =>
        {
            if (context.Response.StatusCode == StatusCodes.Status200OK && !context.Response.Headers.ContainsKey("Cache-Control"))
                context.Response.Headers.CacheControl = "public, max-age=60, s-maxage=60";
            return Task.CompletedTask;
        });
    await next();
});
static bool IsPublicRead(HttpContext context) => HttpMethods.IsGet(context.Request.Method)
    && (context.Request.Path.StartsWithSegments("/api/baibao/public")
        || context.Request.Path.StartsWithSegments("/api/sotapchi")
        || context.Request.Path.StartsWithSegments("/api/chuyennganh"));

// Security Headers (A01)
app.Use(async (context, next) =>
{
    context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Append("Referrer-Policy", "strict-origin-when-cross-origin");
    context.Response.Headers.Append("X-Frame-Options", "SAMEORIGIN");
    await next();
});

app.UseCors("WebClient");
app.UseRateLimiter();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// 7. Phục vụ thư mục Web/ tĩnh trực tiếp từ Backend
var webFolder = Path.GetFullPath(Path.Combine(app.Environment.ContentRootPath, "..", "..", "..", "Web"));
if (Directory.Exists(webFolder))
{
    var fileProvider = new PhysicalFileProvider(webFolder);
    app.UseDefaultFiles(new DefaultFilesOptions
    {
        FileProvider = fileProvider,
        DefaultFileNames = new List<string> { "index.html", "UI_Mockup_He_Thong_Tap_Chi_Khoa_Hoc.html" }
    });
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = fileProvider,
        RequestPath = ""
    });
}

// 8. Bảo vệ tài liệu bản thảo: Tuyệt đối không phục vụ static route mở cho thư mục Uploads/
// Bản thảo khoa học bắt buộc tải qua các API endpoint có xác thực JWT (PhanBienController/BaiBaoController).
// Chỉ mở static route cho thư mục ảnh đại diện công khai /uploads/avatars.
var avatarsFolder = Path.Combine(UploadStoragePaths.GetRoot(app.Environment.ContentRootPath), "avatars");
if (!Directory.Exists(avatarsFolder))
{
    Directory.CreateDirectory(avatarsFolder);
}
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(avatarsFolder),
    RequestPath = "/uploads/avatars"
});

app.UseNativeRecoveryGate();
app.UseAuthentication();
app.UseAuthorization();
app.UseOutputCache();

if (app.Environment.IsEnvironment("Testing"))
{
    // Chỉ có trong môi trường Testing; bài kiểm thử phải xác minh endpoint này trước khi ghi dữ liệu.
    app.MapGet("/api/testing/environment", async (QLTapChiKhoaHocContext db, Microsoft.Extensions.Options.IOptions<EmailVerificationSettings> emailSettings) =>
    {
        await db.Database.OpenConnectionAsync();
        try
        {
            var connection = db.Database.GetDbConnection();
            return Results.Ok(new
            {
                environment = app.Environment.EnvironmentName,
                database = connection.Database,
                dataSource = connection.DataSource,
                simulatedEmail = emailSettings.Value.SimulateDeliveryInDev,
                backgroundDispatcher = emailSettings.Value.EnableBackgroundDispatcher
            });
        }
        finally
        {
            await db.Database.CloseConnectionAsync();
        }
    }).ExcludeFromDescription();
}

app.MapHealthChecks("/health");
app.MapHealthChecks("/api/health");
app.MapControllers();
app.MapNativeBackups();

app.Run();
