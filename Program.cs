using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using DotNetEnv;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Task4.Services.FairPlay;
using Task4.Services.Helper;
using Task4.Services.MoveList;
using Task4.Services.Rules;

Env.NoClobber().TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

builder.Services.AddDataProtection().PersistKeysToFileSystem(
    new DirectoryInfo(Path.Combine(builder.Environment.ContentRootPath, ".data-protection-keys")));
builder.Services
    .AddControllersWithViews(options => options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()))
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)));
builder.Services.AddAntiforgery(options => options.HeaderName = "RequestVerificationToken");
builder.Services.AddMemoryCache();
builder.Services.AddSingleton(Random.Shared);
builder.Services.AddSingleton<IGameRulesService, GameRulesService>();
builder.Services.AddSingleton<IMoveTitleGenerator, MoveTitleGenerator>();
builder.Services.AddSingleton<IMoveListValidator, MoveListValidator>();
builder.Services.AddSingleton<IMoveListService, MoveListService>();
builder.Services.AddSingleton<IHmacCommitmentCalculator, HmacCommitmentCalculator>();
builder.Services.AddSingleton<IFairRoundService, FairRoundService>();
builder.Services.AddSingleton<IMoveHelperTools, MoveHelperTools>();
builder.Services.AddSingleton<IHelperRequestLimiter, HelperRequestLimiter>();
builder.Services.AddHttpClient<IGroqChatClient, GroqChatClient>(client =>
    client.Timeout = TimeSpan.FromSeconds(25));
builder.Services.AddSingleton<IMoveHelperPromptBuilder, MoveHelperPromptBuilder>();
builder.Services.AddScoped<IMoveHelperService, MoveHelperService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();
app.Run();

public partial class Program;