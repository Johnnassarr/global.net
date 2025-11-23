using GlobalNet2.Repositories;
using GlobalNet2.Services;
using GlobalNet2.Utils;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Controllers e Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Name = ApiKeySettings.DefaultHeaderName,
        Type = SecuritySchemeType.ApiKey,
        Description = "Informe a API Key configurada no appsettings."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "ApiKey"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.Configure<ApiKeySettings>(
    builder.Configuration.GetSection(ApiKeySettings.SectionName));

// Connection string
string connectionString = builder.Configuration.GetConnectionString("OracleDb")
    ?? "User Id=rm556221;Password=120705;Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=oracle.fiap.com.br)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=orcl)));";

// Repositorios
builder.Services.AddScoped<PostRepository>(sp => new PostRepository(connectionString));
builder.Services.AddScoped<ComentarioRepository>(sp => new ComentarioRepository(connectionString));
builder.Services.AddScoped<TarefasRepository>(sp => new TarefasRepository(connectionString));
builder.Services.AddScoped<AvaliacaoSustentavelRepository>(sp => new AvaliacaoSustentavelRepository(connectionString));
builder.Services.AddScoped<UsuarioRepository>(sp => new UsuarioRepository(connectionString));

// Services
builder.Services.AddScoped<PostService>();
builder.Services.AddScoped<ComentarioService>();
builder.Services.AddScoped<TarefasService>();
builder.Services.AddScoped<AvaliacaoSustentavelService>();
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<ApiKeyAuthFilter>();
builder.Services.AddSingleton<SugestoesSustentaveisService>();

var app = builder.Build();

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.UseAuthorization();

app.MapControllers();

app.Run();






