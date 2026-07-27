using KBPDirectory.Helpers;
using KBPDirectory.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.AddScoped<IDataRetrievalService, DataRetrievalService>();
builder.Services.AddScoped<INetworkHelper, NetworkHelper>();
builder.Services.AddScoped<IStationHelper, StationHelper>();
builder.Services.AddScoped<IAnnouncerHelper, AnnouncerHelper>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();
app.MapControllers();
app.Run();
