using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Connections;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SAFQA_API.Authorization;
using SAFQA_API.Middleware;
using SAFQA_API.Services;
using SAFQA_BL.enums;
using SAFQA_BL.Interface;
using SAFQA_BL.Interface.Auth;
using SAFQA_BL.Interfaces.Auth;
using SAFQA_BL.Models;
using SAFQA_BL.Service;
using SAFQA_BL.Services;
using SAFQA_BL.Services.Auth;
using SAFQA_BL.Services.Auth.PasswordChange;
using SAFQA_BL.Services.Auth.PasswordRecovery;
using SAFQA_DL.Data;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models;
using SAFQA_DL.Repositories;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options => 
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});
builder.Services.AddScoped<IDbConnectionFactory>(sp =>
{
    IConfiguration Configuraion = sp.GetRequiredService<IConfiguration>();
    string connectionString = Configuraion.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("RecallDb connection string is not configured.");
    return new DbConnectionFactory(connectionString);
});
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IPasswordHasher<UserDataModel>, PasswordHasher<UserDataModel>>();
builder.Services.AddScoped<IPasswordHasher<UserModel>,PasswordHasher<UserModel>>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy
            .WithOrigins("https://localhost:5173 ", 
            "https://safqa-store-five.vercel.app")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key is missing.");
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,

        ValidateAudience = true,
        ValidAudience = jwtAudience,

        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtKey)),

        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };

    options.Events = new JwtBearerEvents
    {
        OnTokenValidated = async context =>
        {
            var subject =
                context.Principal?.FindFirst("sub")?.Value ??
                context.Principal?.FindFirst(
                    System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var tokenStamp =
                context.Principal?.FindFirst("security_stamp")?.Value;

            if (!int.TryParse(subject, out var userId) ||
                string.IsNullOrWhiteSpace(tokenStamp))
            {
                context.Fail("Invalid token.");
                return;
            }

            var repository = context.HttpContext.RequestServices
                .GetRequiredService<IUserRepository>();

            var currentSecurityStamp =
                await repository.GetSecurityStampAsync(userId);

            if (string.IsNullOrWhiteSpace(currentSecurityStamp) ||
                !string.Equals(
                    tokenStamp,
                    currentSecurityStamp,
                    StringComparison.OrdinalIgnoreCase))
            {
                context.Fail("Token has been revoked.");
                return;
            }
        }
    };
});


builder.Services.AddAuthorization();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
builder.Services.AddScoped<IRefreshTokenService, RefreshTokenService>();
// DL repositories
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IPermissionRepository, PermissionRepository>();

// BL services
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IPermissionService, PermissionService>();


builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();

builder.Services.AddScoped<IUnitRepository, UnitRepository>();
builder.Services.AddScoped<IUnitService, UnitService>();

builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();

// Register the concrete storage adapter once implemented:
//builder.Services.AddScoped<IProductImageStorage, YourProductImageStorage>();
  

builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<ICartService, CartService>();

builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();

builder.Services.AddScoped<IDeliveryAddressRepository,DeliveryAddressRepository>();

builder.Services.AddScoped<IDeliveryAddressService,DeliveryAddressService>();

builder.Services.AddScoped<ISupplierRepository, SupplierRepository>();
builder.Services.AddScoped<ISupplierService, SupplierService>();

builder.Services.AddScoped<IFinancialRepository, FinancialRepository>();
builder.Services.AddScoped<IFinancialService, FinancialService>();


builder.Services.AddScoped<IDeliveryRepository, DeliveryRepository>();
builder.Services.AddScoped<IDeliveryService, DeliveryService>();

builder.Services.AddScoped<IReportsRepository, ReportsRepository>();
builder.Services.AddScoped<IReportsService, ReportsService>();

builder.Services.AddSingleton<IAuthorizationHandler, AuthrizeUserPolicyHandler>();


builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Products", policy =>
        policy.Requirements.Add(new AuthrizeUserPolicyRequirement((long)enPermissions.ManageProducts)));
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Categories", policy =>
        policy.Requirements.Add(new AuthrizeUserPolicyRequirement((long)enPermissions.ManageCategories)));
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Orders", policy =>
        policy.Requirements.Add(new AuthrizeUserPolicyRequirement((long)enPermissions.ManageOrders)));
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Payments", policy =>
        policy.Requirements.Add(new AuthrizeUserPolicyRequirement((long)enPermissions.ManagePayments)));
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Purchases", policy =>
        policy.Requirements.Add(new AuthrizeUserPolicyRequirement((long)enPermissions.ManagePurchases)));
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Deliveries", policy =>
        policy.Requirements.Add(new AuthrizeUserPolicyRequirement((long)enPermissions.ManageDeliveries)));
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Suppliers", policy =>
        policy.Requirements.Add(new AuthrizeUserPolicyRequirement((long)enPermissions.ManageSuppliers)));
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Users", policy =>
        policy.Requirements.Add(new AuthrizeUserPolicyRequirement((long)enPermissions.ManageUsers)));
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Roles", policy =>
        policy.Requirements.Add(new AuthrizeUserPolicyRequirement((long)enPermissions.ManageRoles)));
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AuditLogs", policy =>
        policy.Requirements.Add(new AuthrizeUserPolicyRequirement((long)enPermissions.ManageAuditLogs)));
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Reports", policy =>
      policy.Requirements.Add(new AuthrizeUserPolicyRequirement((long)enPermissions.ViewReports)));});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Bidding", policy =>
        policy.Requirements.Add(new AuthrizeUserPolicyRequirement((long)enPermissions.ManageBidding)));
});
builder.Services.AddScoped<IBiddingRepository,BiddingRepository>();

builder.Services.AddScoped<IBiddingService,BiddingService>();

// Password change
builder.Services.AddScoped<IPasswordChangeRepository, PasswordChangeRepository>();
builder.Services.AddScoped<IPasswordChangeService, PasswordChangeService>();

builder.Services.AddSingleton<OtpSecurityService>();

// Password hashing
builder.Services.AddScoped<
    IPasswordHasher<UserDataModel>,
    PasswordHasher<UserDataModel>>();

// Notification providers
builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();

builder.Services.AddHttpClient<ISmsSender, HttpSmsSender>();

builder.Services.AddScoped<IPasswordRecoveryRepository, PasswordRecoveryRepository>();
builder.Services.AddScoped<IRecoveryQueueRepository, PasswordRecoveryRepository>();
builder.Services.AddScoped<IPasswordRecoveryService, PasswordRecoveryService>();
builder.Services.AddScoped<IRecoveryDispatcher, RecoveryDispatcher>();
//builder.Services.AddHttpClient<IPasswordPolicy, PwnedPasswordPolicy>(c =>
//{
//    c.BaseAddress = new Uri("https://api.pwnedpasswords.com/");
//    c.Timeout = TimeSpan.FromSeconds(3);
//    c.DefaultRequestHeaders.UserAgent.ParseAdd("SAFQA");
//});
builder.Services.AddSingleton<IPasswordPolicy, CommonPasswordPolicy>();
builder.Services.AddHostedService<PasswordRecoveryWorker>();

builder.Services.AddScoped<IContactVerificationRepository, ContactVerificationRepository>();
builder.Services.AddScoped<IContactVerificationService, ContactVerificationService>();
builder.Services.AddScoped<IAuthorizationHandler, VerifiedContactHandler>();
builder.Services.AddAuthorization(o =>
    o.AddPolicy("VerifiedContact", p => p.AddRequirements(new VerifiedContactRequirement())));







var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();
// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseCors("FrontendPolicy");

app.MapControllers();

app.Run();
