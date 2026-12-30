using EmployeeApi.Api.Middleware;
using EmployeeApi.Application;
using EmployeeApi.Application.Behaviors;
using EmployeeApi.Application.Commands;
using EmployeeApi.Application.Validators;
using EmployeeApi.Infrastructure;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddCors(options => options.AddPolicy("AngularLocal", policy => policy
    .WithOrigins("http://localhost:4200")
    .WithMethods("GET", "POST", "PUT", "DELETE")
    .WithHeaders("Content-Type")));

var connectionString = builder.Configuration.GetConnectionString("EmployeeDb");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException("ConnectionStrings:EmployeeDb is required.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddScoped<IEmployeeStore>(sp => sp.GetRequiredService<AppDbContext>());

builder.Services.AddScoped<IValidator<CreateEmployee>, CreateEmployeeValidator>();
builder.Services.AddScoped<IValidator<UpdateEmployee>, UpdateEmployeeValidator>();
builder.Services.AddMediatR(options =>
{
    options.RegisterServicesFromAssemblyContaining<CreateEmployee>();
    options.AddOpenBehavior(typeof(ValidationBehavior<,>));
});

var app = builder.Build();

app.UseExceptionHandler();
app.UseRouting();
app.UseCors("AngularLocal");
app.UseMiddleware<ValidationExceptionMiddleware>();
app.MapControllers();
app.Run();
