using Repositories.Abstract;
using Repositories.Concrete;
using Services.Abstract;
using Services.Concrete;
using WebApi.ServiceExtensions;
using WebApi.AutoMapper;
using Microsoft.AspNetCore.Authorization;
using WebApi.Middlewares;
using WebApi.HealthChecks;
using Presentation.Infrastructure;
using FluentValidation.AspNetCore;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Services.JwtService;
using Microsoft.AspNetCore.Identity;
using Hangfire;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddControllers(config =>
{
    config.RespectBrowserAcceptHeader = true;
    config.ReturnHttpNotAcceptable = true;
    config.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
})
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = null;
})
.AddCsvFormatter()
.AddXmlSerializerFormatters()
.AddApplicationPart(typeof(AssemblyReference).Assembly);

builder.Services.AddAutoMapper(typeof(MapperProfile).Assembly);

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<AssemblyReference>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IJobService, JobService>();
builder.Services.AddScoped<IJobRepository, JobRepository>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();
builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
builder.Services.AddScoped<IBackgroundJobService, BackgroundJobService>();
builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
builder.Services.AddSingleton<IJwtHandlerService, JwtHandlerService>();
builder.Services.AddSingleton<IAuthorizationMiddlewareResultHandler, CustomAuthorizationMiddlewareResultHandler>();

builder.Services.ConfigureCors();
builder.Services.ConfigureSwagger(); 
builder.Services.ConfigureIdentity();
builder.Services.ConfigureDataShaper();
builder.Services.ConfigureHealthChecks();
builder.Services.ConfigureExportServices();
builder.Services.ConfigureIpRateLimiting();
builder.Services.ConfigureResponseCompression(); 
builder.Services.ConfigureJWT(builder.Configuration);
builder.Services.ConfigureHangfire(builder.Configuration);
builder.Services.ConfigureMySqlContext(builder.Configuration);
builder.Services.ConfigureEmailService(builder.Configuration);
builder.Services.ConfigureInfrastructureContext(builder.Configuration);

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});

builder.Services.Configure<DataProtectionTokenProviderOptions>(options =>
{
    options.TokenLifespan = TimeSpan.FromHours(1); 
});

var app = builder.Build();

app.ConfigureExceptionHandler();

app.UseHttpsRedirection();

app.UseRateLimiter();

app.UseCors("CorsPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<NotAcceptableMiddleware>();
app.UseMiddleware<JsonContentTypeMiddleware>();

app.UseResponseCompression();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapHealthChecksOptions();

app.UseHangfireDashboard("/hangfire");
app.RegisterRecurringJobs();

app.MapControllers();

app.Run();