using BlazorApp._state;
using BlazorApp.Components;
using BlazorApp.Controllers;
using BlazorApp.Core.Model;
using BlazorApp.Core.Service;
using BlazorApp.EntityFramework.Context;
using BlazorApp.Service;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddCircuitOptions(options =>
    {
        options.DetailedErrors = true;
    });

builder.Services.AddScoped<DialogService>();
builder.Services.AddTransient<InteractionState>();
builder.Services.AddTransient<UndoManager>();
builder.Services.AddTransient<DragService>();
builder.Services.AddTransient<ResizeService>();
builder.Services.AddTransient<SelectionService>();
builder.Services.AddTransient<EffectService>();
builder.Services.AddHttpClient();
builder.Services.AddSingleton<VoiceCommandService>();
builder.Services.AddScoped<RecorderService>();
builder.Services.AddHttpClient<SpeechToTextService>();
builder.Services.AddScoped<IntentService>();
builder.Services.AddScoped<OperationContext>();

var cs = builder.Configuration.GetConnectionString("Default");

builder.Services.AddDbContextFactory<LayoutDbContext>(options =>
    options.UseSqlite(cs));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LayoutDbContext>();
    db.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
