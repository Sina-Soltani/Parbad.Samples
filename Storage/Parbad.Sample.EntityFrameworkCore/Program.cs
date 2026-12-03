using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Parbad.Builder;
using Parbad.Gateway.ParbadVirtual;
using Parbad.Sample.EntityFrameworkCore;
using Parbad.Storage.EntityFrameworkCore.Builder;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// The application's DbContext, which contains Parbad's entities (see ShopDbContext).
// Parbad creates a short-lived context from this factory for each of its operations, so it never saves changes that
// the application has pending on its own context. AddDbContextFactory also registers ShopDbContext itself.
builder.Services.AddDbContextFactory<ShopDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("Shop")));

builder.Services.AddParbad()
       .ConfigureGateways(gateways =>
                          {
                              gateways.AddParbadVirtual()
                                      .WithOptions(options => options.GatewayPath = "/virtual");
                          })
       .ConfigureHttpContext(httpContext => httpContext.UseDefaultAspNetCore())
       .ConfigureStorage(storage => storage.UseEfCore<ShopDbContext>());

// To keep Parbad's tables in a database of their own instead, with Parbad's own ParbadDataContext:
//
// .ConfigureStorage(storage => storage.UseEfCore(options =>
// {
//     options.ConfigureDbContext = db => db.UseSqlServer(connectionString, sql => sql.MigrationsAssembly("Your.Migrations.Assembly"));
// }));

var app = builder.Build();

app.UseRouting();
app.UseStaticFiles();
app.MapDefaultControllerRoute().WithStaticAssets();
app.UseParbadVirtualGateway();

await app.RunAsync();
