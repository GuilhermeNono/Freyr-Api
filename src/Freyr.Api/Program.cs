using Freyr.Api.Extensions;
using Freyr.Api.Middlewares;
using Freyr.Identity.Feature;
using Freyr.Shared.Infrastructure.Dbup;
using Freyr.Stock.Feature;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

#region Serilog

builder.ConfigureSerilog();

#endregion

#region Controllers

builder.ConfigureControllers();

#endregion

#region Configuration

builder.Services.RegisterConfiguration(builder.Configuration);

#endregion

builder.Services.AddOpenApi();

#region ForwardedHeaders

builder.ConfigureForwardedHeaders();

#endregion

#region Service

builder.Services.ConfigureServices();

#endregion

#region | Authentication |

builder.Services.ConfigureAuthentication()
    .ConfigureAuthorization();

#endregion

#region | Modules |

builder.Services.AddIdentityModule(builder.Configuration);
builder.Services.AddStockModule(builder.Configuration);

#endregion

#region | ExceptionHandler |

builder.Services.AddExceptionHandler<ExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddCors();
builder.Services.AddHttpContextAccessor();

#endregion

var app = builder.Build();

app.UseExceptionHandler();

#region | Modules |

app.MapIdentityEndpoints();

#endregion

app.UseHttpsRedirection();
app.UseSerilogRequestLogging();

#region ForwardedHeaders

app.UseForwardedHeaders();

#endregion

#region Scalar

// if (app.Environment.IsDevelopment())
// {
app.MapOpenApi();
app.MapScalarApiReference(conf => { conf.HideClientButton = true; });
// }

#endregion

#region Dbup

app.AddMigrationService(app.Configuration);

#endregion

app.UseAuthentication();
app.UseAuthorization();

Log.Information("Aplicação Freyr.Api iniciada com sucesso");

app.Run();