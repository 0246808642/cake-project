using System.Security.Claims;
using System.Text;
using LojaBolo.API.Middleware;
using LojaBolo.Application.Interfaces;
using LojaBolo.Application.Mappings;
using LojaBolo.Application.Services;
using LojaBolo.Domain.Entities;
using LojaBolo.Domain.Interfaces;
using LojaBolo.Domain.ValueObjects;
using LojaBolo.Infrastructure.Auth;
using LojaBolo.Infrastructure.Data;
using LojaBolo.Infrastructure.Identity;
using LojaBolo.Infrastructure.Services;
using LojaBolo.Infrastructure.UnitOfWork;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ─── Database ───────────────────────────────────────────────────────────────
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;
builder.Services.AddDbContext<LojaBoloDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// ─── Identity ────────────────────────────────────────────────────────────────
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 8;
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedEmail = false;
})
.AddEntityFrameworkStores<LojaBoloDbContext>()
.AddDefaultTokenProviders();

// ─── JWT Authentication ───────────────────────────────────────────────────────
var jwtKey = builder.Configuration["Jwt:Key"]!;
var jsonSerializerOptions = new System.Text.Json.JsonSerializerOptions { PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase };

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
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ClockSkew = TimeSpan.Zero,
        RoleClaimType = ClaimTypes.Role,
        NameClaimType = ClaimTypes.NameIdentifier
    };

    options.Events = new JwtBearerEvents
    {
        OnChallenge = async context =>
        {
            context.HandleResponse(); // Interrompe o response padrão vazio
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";

            var response = new LojaBolo.Application.DTOs.ApiResponse<object>(false, "Token inválido ou não fornecido.", null);
            var json = System.Text.Json.JsonSerializer.Serialize(response, jsonSerializerOptions);
            await context.Response.WriteAsync(json);
        },
        OnForbidden = async context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            context.Response.ContentType = "application/json";

            var response = new LojaBolo.Application.DTOs.ApiResponse<object>(false, "Você não tem permissão para acessar este recurso.", null);
            var json = System.Text.Json.JsonSerializer.Serialize(response, jsonSerializerOptions);
            await context.Response.WriteAsync(json);
        }
    };
});

builder.Services.AddAuthorization();

// ─── CORS ──────────────────────────────────────────────────────────────────
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(opts =>
    opts.AddPolicy("AllowFrontend", policy =>
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials()));

// ─── Application Services ─────────────────────────────────────────────────
builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<JwtTokenService>();

// ─── Controllers ──────────────────────────────────────────────────────────
builder.Services.AddControllers(opts =>
    {
        // Require authentication by default on all controllers
        var policy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .Build();
        opts.Filters.Add(new Microsoft.AspNetCore.Mvc.Authorization.AuthorizeFilter(policy));
    })
    .AddJsonOptions(opts =>
    {
        opts.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        opts.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

// ─── Swagger ─────────────────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Loja de Bolo API",
        Version = "v1",
        Description = "API robusta para gestão de loja de bolos. Inclui autenticação JWT, catálogo de produtos, pedidos e clientes.",
        Contact = new OpenApiContact { Name = "Loja de Bolo", Email = "contato@lojabolo.com" }
    });

    // JWT Auth in Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Cole apenas o token JWT aqui (sem a palavra Bearer). Exemplo: eyJhbGciOiJIUzI1Ni... "
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });

    // Comments from XML
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath)) c.IncludeXmlComments(xmlPath);
});

// ─── Build ────────────────────────────────────────────────────────────────
var app = builder.Build();

// ─── Middlewares ──────────────────────────────────────────────────────────
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Loja de Bolo API v1");
        c.RoutePrefix = "swagger";
        c.DisplayRequestDuration();
        c.InjectStylesheet("/swagger-dark.css"); // Inject custom CSS
    });
}

app.UseStaticFiles(); // Required to serve wwwroot/swagger-dark.css
app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// ─── Seed Roles & Admin User ──────────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var db = services.GetRequiredService<LojaBoloDbContext>();
        await db.Database.MigrateAsync(); // apply pending migrations automatically

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { "Admin", "Customer" })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var adminEmail = builder.Configuration["SeedAdminUser:Email"]!;
        if (await userManager.FindByEmailAsync(adminEmail) is null)
        {
            var admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = builder.Configuration["SeedAdminUser:FullName"] ?? "Administrador",
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(admin, builder.Configuration["SeedAdminUser:Password"]!);
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, "Admin");
        }

        // --- Seed Categories and Products ---
        if (!await db.Categories.AnyAsync())
        {
            var catCasamento = new Category("Bolos de Casamento", "Bolos decorados para casamentos.");
            var catAniversario = new Category("Bolos de Aniversário", "Bolos festivos, coloridos e temáticos.");
            var catTradicionais = new Category("Bolos Tradicionais", "Bolos caseiros para o café da tarde.");

            db.Categories.AddRange(catCasamento, catAniversario, catTradicionais);
            await db.SaveChangesAsync();

            if (!await db.Products.AnyAsync())
            {
                var products = new List<LojaBolo.Domain.Entities.Product>
                {
                    new("Bolo de Noiva Clássico", "Bolo de 3 andares com rosas de açúcar e recheio de nozes com doce de leite.", new LojaBolo.Domain.ValueObjects.Money(850.00m, "BRL"), catCasamento.Id, 5),
                    new("Bolo Red Velvet Casamento", "Bolo de massa vermelha com creme de queijo.", new LojaBolo.Domain.ValueObjects.Money(720.00m, "BRL"), catCasamento.Id, 2),
                    new("Bolo Brigadeiro Vulcão", "Bolo de chocolate com muita cobertura de brigadeiro belga.", new LojaBolo.Domain.ValueObjects.Money(120.00m, "BRL"), catAniversario.Id, 10),
                    new("Bolo Fubá com Goiabada", "O clássico bolo da vovó, perfeito com um café quentinho.", new LojaBolo.Domain.ValueObjects.Money(35.00m, "BRL"), catTradicionais.Id, 20),
                    new("Bolo de Cenoura com Chocolate", "Massa fofinha de cenoura com cobertura durinha de chocolate.", new LojaBolo.Domain.ValueObjects.Money(40.00m, "BRL"), catTradicionais.Id, 15)
                };

                db.Products.AddRange(products);
                await db.SaveChangesAsync();

                // Seed Customer and Order
                if (!await db.Customers.AnyAsync())
                {
                    // Reusing the userManager declared earlier in the scope
                    var adminUser = await userManager.FindByEmailAsync(builder.Configuration["SeedAdminUser:Email"]!);

                    if (adminUser != null)
                    {
                        var customer = new Customer(adminUser.Id, "Administrador Sistema", "11999999999");
                        db.Customers.Add(customer);
                        await db.SaveChangesAsync();

                        if (!await db.Orders.AnyAsync())
                        {
                            var order = new Order(adminUser.Id, "Pedido de teste automático");

                            // Add some items to the order
                            var product1 = products.First(); // Bolo clássico
                            var product2 = products.Last(); // Cenoura com Chocolate

                            order.AddItem(product1, 1);
                            order.AddItem(product2, 2);

                            order.SetShippingAddress(new Address("Rua das Flores", "123", "Apt 4", "Centro", "São Paulo", "SP", "01000-000"));

                            // Move to a later status so it's visible as confirmed
                            order.Confirm();

                            db.Orders.Add(order);
                            await db.SaveChangesAsync();
                        }
                    }
                }
            }
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Error during database seeding.");
    }
}

app.Run();
