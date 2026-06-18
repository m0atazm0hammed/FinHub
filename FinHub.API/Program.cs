using FinHub.API.Middleware;
using FinHub.API.Services;
using Scalar.AspNetCore;
using FinHub.Application.Accounts.Services;
using FinHub.Application.Auth.Interfaces;
using FinHub.Application.Auth.Services;
using FinHub.Application.Budgets.Services;
using FinHub.Application.Categories.Services;
using FinHub.Application.Common.Interfaces;
using FinHub.Application.Dashboard.Services;
using FinHub.Application.Interfaces;
using FinHub.Application.Transactions.Dtos;
using FinHub.Application.Transactions.Services;
using FinHub.Persistence;
using FinHub.Persistence.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using FinHub.Application.Interfaces.Repositories;
using FinHub.Persistence.Repositories;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["Secret"];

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
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!)),
        ClockSkew = TimeSpan.Zero
    };
});
builder.Services.AddOpenApi();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAccountRepository, AccountRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
builder.Services.AddScoped<IBudgetRepository, BudgetRepository>();

builder.Services.AddScoped<ITransactionService, TransactionService>();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddValidatorsFromAssemblyContaining<CreateTransactionRequest>();
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<IJwtProvider, JwtProvider>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IBudgetService, BudgetService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.UseExceptionHandler();


using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

    if (!context.Accounts.Any())
    {
        var defaultUser = new FinHub.Domain.Entities.User
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Email = "test@finhub.com",
            PasswordHash = passwordHasher.Hash("hashed_password")
        };

        var defaultAccount = new FinHub.Domain.Entities.Account
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            UserId = defaultUser.Id,
            Name = "Main Bank Account",
            Type = FinHub.Domain.Enums.AccountType.Bank,
            Balance = 10000.00m
        };

        var secondAccount = new FinHub.Domain.Entities.Account
        {
            Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
            UserId = defaultUser.Id,
            Name = "Emergency Savings Fund",
            Type = FinHub.Domain.Enums.AccountType.Bank,
            Balance = 1000.00m
        };


        var defaultCategory = new FinHub.Domain.Entities.Category
        {
            Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
            UserId = defaultUser.Id,
            Name = "Groceries",
            Type = FinHub.Domain.Enums.TransactionType.Expense,
            IsDeleted = false
        };

        var defaultBudget = new FinHub.Domain.Entities.Budget
        {
            Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
            UserId = defaultUser.Id,
            CategoryId = defaultCategory.Id,
            AmountLimit = 100.00m,
            Month = 6,
            Year = 2026
        };

        context.Users.Add(defaultUser);
        context.Accounts.Add(defaultAccount);
        context.Accounts.Add(secondAccount);
        context.Categories.Add(defaultCategory);
        context.Budgets.Add(defaultBudget);
        context.SaveChanges();
    }
}

app.Run();
