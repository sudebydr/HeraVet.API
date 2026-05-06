using HeraVet.API.Core.Identity;
using HeraVet.API.Middlewares;
using HeraVet.API.DataAccess.Context;
using HeraVet.API.DataAccess.SeedData;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using FluentValidation;
using HeraVet.API.Business.Abstract;
using HeraVet.API.Business.Concrete;
using HeraVet.API.Business.Validators;
using HeraVet.API.Core.DTOs.Appointment;
using HeraVet.API.Core.DTOs.Auth;
using HeraVet.API.Core.DTOs.Blog;
using HeraVet.API.Core.DTOs.BlogCategory;
using HeraVet.API.Core.DTOs.Contact;
using HeraVet.API.Core.DTOs.Doctor;
using HeraVet.API.Core.DTOs.Pet;
using HeraVet.API.Core.Interfaces;
using HeraVet.API.DataAccess.Repositories.Concrete;
using HeraVet.API.Business.Mapping;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Veritabani
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DbConn")));

// 2. Identity
builder.Services.AddIdentity<AppUser, IdentityRole<Guid>>(opt =>
{
    opt.Password.RequireDigit           = true;
    opt.Password.RequiredLength         = 6;
    opt.Password.RequireUppercase       = false;
    opt.Password.RequireNonAlphanumeric = false;
    opt.User.RequireUniqueEmail         = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// 3. JWT
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Jwt:Key is not defined in appsettings.");

builder.Services.AddAuthentication(opt =>
{
    opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    opt.DefaultChallengeScheme    = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(opt =>
{
    opt.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer           = true,
        ValidateAudience         = true,
        ValidateLifetime         = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer              = builder.Configuration["Jwt:Issuer"],
        ValidAudience            = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey         = new SymmetricSecurityKey(
                                       Encoding.UTF8.GetBytes(jwtKey))
    };
});

builder.Services.AddAuthorization();

// 4. Repository ve UnitOfWork
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();
builder.Services.AddScoped<IBlogRepository,        BlogRepository>();
builder.Services.AddScoped<IPetRepository,         PetRepository>();
builder.Services.AddScoped<IDoctorRepository,      DoctorRepository>();
builder.Services.AddScoped<IUnitOfWork,            UnitOfWork>();
builder.Services.AddScoped<IMedicalRecordRepository, MedicalRecordRepository>();


// 5. Business Services
builder.Services.AddScoped<IAuthService,         AuthManager>();
builder.Services.AddScoped<IPetService,          PetManager>();
builder.Services.AddScoped<IAppointmentService,  AppointmentManager>();
builder.Services.AddScoped<IDoctorService,       DoctorManager>();
builder.Services.AddScoped<IBlogService,         BlogManager>();
builder.Services.AddScoped<IBlogCategoryService, BlogCategoryManager>();
builder.Services.AddScoped<IContactService,      ContactManager>();
builder.Services.AddScoped<IAdminService,        AdminManager>();
builder.Services.AddScoped<IServiceItemService,    ServiceItemManager>();
builder.Services.AddScoped<IMedicalRecordService,  MedicalRecordManager>();

// 6. AutoMapper
builder.Services.AddAutoMapper(typeof(AutoMapperProfile));

// 7. FluentValidation
builder.Services.AddScoped<IValidator<RegisterDto>,           RegisterValidator>();
builder.Services.AddScoped<IValidator<LoginDto>,              LoginValidator>();
builder.Services.AddScoped<IValidator<PetCreateDto>,          PetCreateValidator>();
builder.Services.AddScoped<IValidator<PetUpdateDto>,          PetUpdateValidator>();
builder.Services.AddScoped<IValidator<AppointmentCreateDto>,  AppointmentValidator>();
builder.Services.AddScoped<IValidator<DoctorCreateDto>,       DoctorValidator>();
builder.Services.AddScoped<IValidator<BlogCreateDto>,         BlogValidator>();
builder.Services.AddScoped<IValidator<BlogCategoryCreateDto>, BlogCategoryValidator>();
builder.Services.AddScoped<IValidator<ContactCreateDto>,      ContactValidator>();

// 8. Controllers ve OpenAPI (Scalar)
builder.Services.AddControllers()
  .AddJsonOptions(opts =>
  {
    opts.JsonSerializerOptions.Converters.Add(
      new System.Text.Json.Serialization.JsonStringEnumConverter());
  });
builder.Services.AddOpenApi();

// 9. CORS
builder.Services.AddCors(opt =>
{
    opt.AddPolicy("AllowUI", policy =>
        policy.WithOrigins(
                "https://localhost:5001",
                "http://localhost:5000"
              )
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials());
});

var app = builder.Build();

// 10. Seed
using (var scope = app.Services.CreateScope())
{
    var db          = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
    var config      = scope.ServiceProvider.GetRequiredService<IConfiguration>();
    await DbSeeder.SeedAsync(db, userManager, roleManager, config);
}

// 11. Pipeline
if (app.Environment.IsDevelopment())
{
    // OpenAPI JSON schema: /openapi/v1.json
    app.MapOpenApi();

    // Scalar UI: /scalar/v1
    app.MapScalarApiReference(options =>
    {
        options.Title = "HeraVet API";
        options.Theme = ScalarTheme.DeepSpace;
        options.WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });
    
    app.MapGet("/", () => Results.Redirect("/scalar/v1"))
       .ExcludeFromDescription();
}

app.UseHttpsRedirection();
app.UseMiddleware<ExceptionMiddleware>();
app.UseStaticFiles();
app.UseCors("AllowUI");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
