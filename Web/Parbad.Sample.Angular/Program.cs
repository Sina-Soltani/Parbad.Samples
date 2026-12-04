using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Parbad.Builder;
using Parbad.Gateway.Mellat;
using Parbad.Gateway.ParbadVirtual;
using Parbad.Sample.Angular.Repositories;

var builder = WebApplication.CreateBuilder(args);

// The Angular, React and Vue apps run on their own addresses (see ClientApps in appsettings.json),
// so they need permission to call this API.
var clientApps = builder.Configuration.GetSection("ClientApps").Get<string[]>() ?? [];

builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy.WithOrigins(clientApps)
                                                                             .AllowAnyHeader()
                                                                             .AllowAnyMethod()));

builder.Services.AddControllers()
       .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddParbad()
       .ConfigureGateways(gateways =>
                          {
                              gateways
                                 .AddMellat()
                                 .WithAccounts(accounts =>
                                               {
                                                   accounts.AddInMemory(account =>
                                                                        {
                                                                            account.Name = "Mellat"; // optional if there is only 1 account for this gateway
                                                                            account.TerminalId = 123;
                                                                            account.UserName = "MyId";
                                                                            account.UserPassword = "MyPassword";
                                                                        });
                                               });

                              gateways
                                 .AddParbadVirtual()
                                 .WithOptions(options => options.GatewayPath = "/MyVirtualGateway");
                          })
       .ConfigureHttpContext(httpContext => httpContext.UseDefaultAspNetCore())
       .ConfigureStorage(storage => storage.UseMemoryCache());

builder.Services.AddSingleton<IOrderRepository, OrderRepository>();

var app = builder.Build();

app.UseCors();
app.MapControllers();
app.UseParbadVirtualGateway();

await app.RunAsync();
