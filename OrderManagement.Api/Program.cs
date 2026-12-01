using FinancialModule.Application.Consumers;
using FinancialModule.Infrastructure;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using OrderManagement.Api;
using OrderManagement.Api.Middlewares;
using OrderManagement.Api.Services;
using OrderManagement.FinancialConfig;
using OrderManagement.Shared.Application.Interfaces.Authentication;
using OrderModule.Application.Consumers;
using OrderModule.Application.Order.Commands.AddItem;
using OrderModule.Infrastructure;
using OrderModule.Query;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddOpenApi();


builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
    {
        Title = "Order Management API",
        Version = "v1"
    });

    // اضافه شدن خودکار فیلد هدر به تک‌تک اندپوینت‌ها در محیط Swagger
    c.OperationFilter<UserIdHeaderFilter>();
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("OrderConnection")));

builder.Services.AddDbContext<FinancialDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("FinancialConnection")));

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration =
        builder.Configuration.GetConnectionString("Redis");

    
});


// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

//Order
builder.Services.OrderConfig();
builder.Services.AddInfastructureService(builder.Configuration);
//

//Payment

builder.Services.FinancialConfig();
builder.Services.PaymentAddInfrastructureService();


//

//Consumer


builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<OrderConfirmedConsumer>();
    x.AddConsumer<PaymentCompletedConsumer>();

    x.AddEntityFrameworkOutbox<OrderDbContext>(o =>
    {
        o.QueryDelay = TimeSpan.FromSeconds(10);
        o.UseSqlServer();
        o.UseBusOutbox();
    });
    x.AddEntityFrameworkOutbox<FinancialDbContext>(o =>
    {
        o.QueryDelay = TimeSpan.FromSeconds(10);
        o.UseSqlServer();
        o.UseBusOutbox();
    });

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(builder.Configuration["RabbitMq:Host"], "/", h =>
        {
            h.Username(builder.Configuration["RabbitMq:UserName"]!);
            h.Password(builder.Configuration["RabbitMq:Password"]!);
        });

        cfg.ConfigureEndpoints(context);
    });
});


//

var app = builder.Build();

app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();
app.UseMiddleware<UserContextMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();
