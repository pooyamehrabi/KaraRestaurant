using Application.Common.Services;
using Application.Inventory.MappingProfiles;
using Application.Inventory.Validators;
using Application.Menu.MappingProfiles;
using Application.Organizations.MappingProfiles;
using Application.Organizations.Validators;
using Application.Security.MappingProfiles;
using Application.Security.Services;
using Application.Security.Settings;
using Application.Security.Validators;
using Application.Services;
using AutoMapper;
using FluentValidation;
using FluentValidation.AspNetCore;
using KaraRestaurant.Filters;          
using KaraRestaurant.JsonConverters;
using KaraRestaurant.Middlewares;
using KaraRestaurant.ModelBinders;
using KaraRestaurant.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Restaurant.Infrastructure;
using Restaurant.Infrastructure.Persistence;
using Restaurant.Infrastructure.Persistence.Repositories;
using System;
using System.Linq;
using System.Text;
using System.Text.Json;
using Web.Security;

namespace KaraRestaurant
{
	public class Program
	{
		public static void Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);

			// configure logging
			builder.Logging.ClearProviders();
			builder.Logging.AddConsole();
			builder.Logging.AddDebug();

			// configure AutoMapper
			var mapperConfig = new MapperConfiguration(cfg =>
			{
				cfg.AddProfile<MenuMappingProfile>();
				cfg.AddProfile<OrganizationsMappingProfile>();
				cfg.AddProfile<SecurityMappingProfile>();
				cfg.AddProfile<InventoryMappingProfile>();
			});
			builder.Services.AddSingleton(mapperConfig.CreateMapper());

			// add controllers with Persian date binder and automatic ModelState validation
			builder.Services.AddControllers(options =>
			{
				options.ModelBinderProviders.Insert(0, new PersianDateModelBinderProvider());
				options.Filters.Add<ValidateModelAttribute>();
				options.Filters.Add<InvalidModelStateFilter>();
				options.Filters.Add<JsonExceptionFilter>();
			})
			.AddJsonOptions(opts =>
			{
				opts.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
				opts.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
				// convert Persian dates in JSON body
				opts.JsonSerializerOptions.Converters.Add(new PersianDateJsonConverter());
			});

			// FluentValidation setup
			builder.Services.AddFluentValidationAutoValidation(cfg => cfg.DisableDataAnnotationsValidation = true); 
			builder.Services.AddFluentValidationClientsideAdapters();                                             
			builder.Services.AddValidatorsFromAssemblyContaining<PersonDtoValidator>();
			builder.Services.AddValidatorsFromAssemblyContaining<OrganizationDtoValidator>();
			builder.Services.AddValidatorsFromAssemblyContaining<RestaurantDtoValidator>();
			builder.Services.AddValidatorsFromAssemblyContaining<FunctionDtoValidator>();
			builder.Services.AddValidatorsFromAssemblyContaining<RoleDtoValidator>();
			builder.Services.AddValidatorsFromAssemblyContaining<UserDtoValidator>();
			builder.Services.AddValidatorsFromAssemblyContaining<InventoryDtoValidator>();
			builder.Services.AddValidatorsFromAssemblyContaining<ItemDtoValidator>();
			builder.Services.AddValidatorsFromAssemblyContaining<SupplierDtoValidator>();

			// MVC views, Razor Pages, Swagger
			builder.Services.AddRazorPages();
			builder.Services.AddEndpointsApiExplorer();
			builder.Services.AddSwaggerGen();

			// Entity Framework DbContext
			var connStr =
    Environment.GetEnvironmentVariable("KaraRestaurantConnectionString")
    ?? builder.Configuration.GetConnectionString("KaraRestaurantConnectionString");

if (string.IsNullOrWhiteSpace(connStr))
{
    throw new InvalidOperationException(
        "KaraRestaurantConnectionString is not configured.");
}

builder.Services.AddDbContext<ApplicationDbContext>(opts =>
    opts.UseSqlServer(connStr), ServiceLifetime.Scoped);

			// application services & repositories
			builder.Services.AddInfrastructure();
			builder.Services.AddHttpContextAccessor();
			builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
			builder.Services.AddScoped(typeof(GenericRepository<>));
			builder.Services.AddScoped<ICaptchaService, CaptchaService>();

			// JWT settings & service
			builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
			var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>();
			var key = Encoding.UTF8.GetBytes(jwtSettings.SecretKey);
			builder.Services.AddScoped<IJwtService, JwtService>();

			// combined Cookie + JWT authentication
			builder.Services.AddAuthentication(options =>
			{
				options.DefaultScheme = "SmartScheme";
				options.DefaultChallengeScheme = "SmartScheme";
			})
			.AddPolicyScheme("SmartScheme", "Cookie or JWT", options =>
			{
				options.ForwardDefaultSelector = context =>
				{
					var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
					if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
						return JwtBearerDefaults.AuthenticationScheme;
					return CookieAuthenticationDefaults.AuthenticationScheme;
				};
			})
			.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, opts =>
			{
				opts.LoginPath = "/Identity/Login";
				opts.LogoutPath = "/Identity/Logout";
				opts.Cookie.Name = "KaraAuth";
				opts.Cookie.HttpOnly = true;
				opts.Cookie.SameSite = SameSiteMode.None;
				opts.Cookie.SecurePolicy = CookieSecurePolicy.Always;
				opts.ExpireTimeSpan = TimeSpan.FromHours(1);
				opts.SlidingExpiration = true;
			})
			.AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, opts =>
			{
				opts.RequireHttpsMetadata = false;
				opts.SaveToken = true;
				opts.TokenValidationParameters = new TokenValidationParameters
				{
					ValidateIssuer = true,
					ValidateAudience = true,
					ValidateLifetime = true,
					ValidateIssuerSigningKey = true,
					ValidIssuer = jwtSettings.Issuer,
					ValidAudience = jwtSettings.Audience,
					IssuerSigningKey = new SymmetricSecurityKey(key)
				};
			});

			// authorization & claims factory
			builder.Services.AddAuthorization();
			builder.Services.AddScoped<IClaimsFactory, ClaimsFactory>();

			var app = builder.Build();

			app.UseJsonExceptionHandler();

			if (app.Environment.IsDevelopment())
			{
				app.UseDeveloperExceptionPage();
			}
			else
			{
				app.UseExceptionHandler("/Error");
				app.UseHsts();
			}

			app.UseHttpsRedirection();
			app.UseStaticFiles();
			app.UseRouting();

			app.UseAuthentication();
			app.UseMiddleware<AuthorizationMiddleware>();
			app.UseAuthorization();

			app.UseSwagger();
			app.UseSwaggerUI(c =>
				c.SwaggerEndpoint("/swagger/v1/swagger.json", "KaraRestaurant API V1"));

			app.MapGet("/", () => Results.Redirect("/Identity/Login"));
			app.MapRazorPages();
			app.MapControllers();

			app.Run();
		}
	}
}
