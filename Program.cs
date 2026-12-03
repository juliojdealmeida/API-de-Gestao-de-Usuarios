using System.Text.Json;
using System.Text.Json.Serialization;
using API_de_Gestão_de_Usuários.DTOs;
using API_de_Gestão_de_Usuários.Endpoints;
using API_de_Gestão_de_Usuários.Filters;
using API_de_Gestão_de_Usuários.Middlewares;
using API_de_Gestão_de_Usuários.Models;
using API_de_Gestão_de_Usuários.Responses;
using API_de_Gestão_de_Usuários.Serialization;
using API_de_Gestão_de_Usuários.Services;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateSlimBuilder(args);

builder.Services.AddSingleton<IUsuarioService, UsuarioService>();
builder.Services.AddSingleton<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

var origensPermitidas = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins(origensPermitidas)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
    options.SerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.SnakeCaseLower;
    options.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    options.SerializerOptions.Converters.Add(new UtcDateTimeJsonConverter());
    options.SerializerOptions.Converters.Add(new NullableUtcDateTimeJsonConverter());
    options.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonSerializerContext.Default);
});

builder.Services.AddOpenApi();

var app = builder.Build();

app.UseCors("Frontend");
app.UseMiddleware<ResponseTimingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapUsuariosEndpoints()
    .AddEndpointFilter<UsuarioValidationFilter>();

app.Logger.LogInformation("API de Gestão de Usuários iniciada");

app.Run();

[JsonSourceGenerationOptions(GenerationMode = JsonSourceGenerationMode.Metadata)]
[JsonSerializable(typeof(CriarUsuarioDto))]
[JsonSerializable(typeof(AtualizarUsuarioDto))]
[JsonSerializable(typeof(ApiResponse<UsuarioResponseDto>))]
[JsonSerializable(typeof(ApiResponse<List<UsuarioResponseDto>>))]
[JsonSerializable(typeof(ApiResponse<ApiError>))]
internal partial class AppJsonSerializerContext : JsonSerializerContext
{
}