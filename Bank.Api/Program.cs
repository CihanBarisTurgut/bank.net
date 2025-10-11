using Bank.Application.Contracts.Services.Customers;
using Bank.Application.Services.Customers;
using Bank.Domain.Repositories;
using System.Reflection; 
using MediatR;
using Bank.Infrastructure;
using Bank.Infrastructure.Repositories;
using Bank.Domain.Entities.Customers;
using Microsoft.EntityFrameworkCore;
using Bank.Application.Contracts.FluentValidations;
using Bank.Application.Contracts.FluentValidations.Accounts;
using Bank.Application.Contracts.Services.Accounts;
using Bank.Application.Contracts.Services.AuditLogs;
using Bank.Application.Contracts.Services.BankTransactions;
using Bank.Application.Contracts.Services.BankTransactions.Expenses;
using Bank.Application.Contracts.Services.BankTransactions.Payments;
using Bank.Application.Contracts.Services.BankTransactions.Transfers;
using Bank.Application.Contracts.Services.BankTransactions.Withdraws;
using Bank.Application.Contracts.Services.Cards;
using Bank.Application.Contracts.Services.CardTypes;
using Bank.Application.Contracts.Services.OperationTypes;
using Bank.Application.Contracts.Services.Statuses;
using Bank.Application.Contracts.Services.Transactions;
using Bank.Application.Contracts.Services.TransactionTypes;
using Bank.Application.Middlewares;
using Bank.Application.Profiles;
using Bank.Application.Profiles.Accounts;
using Bank.Application.Profiles.AuditLogs;
using Bank.Application.Profiles.BankTransactions.Deposits;
using Bank.Application.Profiles.BankTransactions.Expenses;
using Bank.Application.Profiles.BankTransactions.Payments;
using Bank.Application.Profiles.BankTransactions.Transfers;
using Bank.Application.Profiles.BankTransactions.Wiithdraw;
using Bank.Application.Profiles.Cards;
using Bank.Application.Profiles.CardTypes;
using Bank.Application.Profiles.OperationTypes;
using Bank.Application.Profiles.Statuses;
using Bank.Application.Profiles.Transactions;
using Bank.Application.Profiles.TransactionTypes;
using Bank.Application.Services.Accounts;
using Bank.Application.Services.AuditLogs;
using Bank.Application.Services.BankTransactions;
using Bank.Application.Services.BankTransactions.Expenses;
using Bank.Application.Services.BankTransactions.Payments;
using Bank.Application.Services.BankTransactions.Transfers;
using Bank.Application.Services.BankTransactions.Withdraws;
using Bank.Application.Services.Cards;
using Bank.Application.Services.CardTypes;
using Bank.Application.Services.OperationTypes;
using Bank.Application.Services.Statuses;
using Bank.Application.Services.Transactions;
using Bank.Application.Services.TransactionTypes;
using Bank.Domain.Entities.Accounts;
using Bank.Domain.Entities.AuditLogs;
using Bank.Domain.Entities.Cards;
using Bank.Domain.Entities.CardTypes;
using Bank.Domain.Entities.OperationTypes;
using Bank.Domain.Entities.Statuses;
using Bank.Domain.Entities.Transactions;
using Bank.Domain.Entities.TransactionTypes;
using Bank.Domain.Events.BankTransactions.Transfers;
using Bank.Domain.Managers.Accounts;
using Bank.Domain.Managers.AuditLogs;
using Bank.Domain.Managers.BankTransactions.Deposits;
using Bank.Domain.Managers.BankTransactions.Expenses;
using Bank.Domain.Managers.BankTransactions.Payments;
using Bank.Domain.Managers.BankTransactions.Transfers;
using Bank.Domain.Managers.BankTransactions.Withdraws;
using Bank.Domain.Managers.Customers;
using FluentValidation;
using FluentValidation.AspNetCore;
using Bank.Domain.Managers.Cards;
using Bank.Domain.Managers.CardTypes;
using Bank.Domain.Managers.OperationTypes;
using Bank.Domain.Managers.Statuses;
using Bank.Domain.Managers.Transactions;
using Bank.Domain.Managers.TransactionTypes;
using Bank.Infrastructure.Interceptors;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();  

// Add services to the container.
builder.Services.AddOpenApi();


// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Bank API", Version = "v1" });

    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
});

// Interceptor
builder.Services.AddSingleton<Interceptor>();

// DbContext'ler
builder.Services.AddDbContext<TestBankDbContext>((sp,options) =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("TestDB"))
        .AddInterceptors(sp.GetRequiredService<Interceptor>());
});

builder.Services.AddDbContext<StageBankDbContext>((sp,options)  =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("StageDB")).AddInterceptors(sp.GetRequiredService<Interceptor>());;
});

// Generic repository
builder.Services.AddScoped<IRepository<Customer>>(sp =>
    new EfRepository<Customer, TestBankDbContext>(sp.GetRequiredService<TestBankDbContext>()));

builder.Services.AddScoped<IRepository<Account>>(sp =>
    new EfRepository<Account, TestBankDbContext>(sp.GetRequiredService<TestBankDbContext>()));

builder.Services.AddScoped<IRepository<AuditLog>>(sp =>
    new EfRepository<AuditLog, TestBankDbContext>(sp.GetRequiredService<TestBankDbContext>()));


builder.Services.AddScoped<IRepository<Card>>(sp =>
    new EfRepository<Card, TestBankDbContext>(sp.GetRequiredService<TestBankDbContext>()));

builder.Services.AddScoped<IRepository<CardType>>(sp =>
    new EfRepository<CardType, TestBankDbContext>(sp.GetRequiredService<TestBankDbContext>()));


builder.Services.AddScoped<IRepository<OperationType>>(sp =>
    new EfRepository<OperationType, TestBankDbContext>(sp.GetRequiredService<TestBankDbContext>()));

builder.Services.AddScoped<IRepository<Status>>(sp =>
    new EfRepository<Status, TestBankDbContext>(sp.GetRequiredService<TestBankDbContext>()));

builder.Services.AddScoped<IRepository<Transaction>>(sp =>
    new EfRepository<Transaction, TestBankDbContext>(sp.GetRequiredService<TestBankDbContext>()));

builder.Services.AddScoped<IRepository<TransactionType>>(sp =>
    new EfRepository<TransactionType, TestBankDbContext>(sp.GetRequiredService<TestBankDbContext>()));

// Specific repository
/*
builder.Services
    .AddTransient<IRepository<AuditedEntity<int>>, EfRepository<AuditedEntity<int>, TestBankDbContext>>();*/

builder.Services.AddScoped<ICustomerRepository>(sp =>
    new CustomerRepository<TestBankDbContext>(sp.GetRequiredService<TestBankDbContext>()));

builder.Services.AddScoped<IAccountRepository>(sp =>
    new AccountRepository<TestBankDbContext>(sp.GetRequiredService<TestBankDbContext>()));

builder.Services.AddScoped<IAuditLogRepository>(sp =>
    new AuditLogRepository<TestBankDbContext>(sp.GetRequiredService<TestBankDbContext>()));

builder.Services.AddScoped<ICardRepository>(sp =>
    new CardRepository<TestBankDbContext>(sp.GetRequiredService<TestBankDbContext>()));

builder.Services.AddScoped<ICardTypeRepository>(sp =>
    new CardTypeRepository<TestBankDbContext>(sp.GetRequiredService<TestBankDbContext>()));

builder.Services.AddScoped<IOperationTypeRepository>(sp =>
    new OperationTypeRepository<TestBankDbContext>(sp.GetRequiredService<TestBankDbContext>()));

builder.Services.AddScoped<IStatusRepository>(sp =>
    new StatusRepository<TestBankDbContext>(sp.GetRequiredService<TestBankDbContext>()));

builder.Services.AddScoped<ITransactionRepository>(sp =>
    new TransactionRepository<TestBankDbContext>(sp.GetRequiredService<TestBankDbContext>()));

builder.Services.AddScoped<ITransactionTypeRepository>(sp =>
    new TransactionTypeRepository<TestBankDbContext>(sp.GetRequiredService<TestBankDbContext>()));



builder.Services.AddScoped<CustomerManager>();
builder.Services.AddScoped<ICustomerService, CustomerService>();

builder.Services.AddScoped<AccountManager>();
builder.Services.AddScoped<IAccountService, AccountService>();

builder.Services.AddScoped<AuditLogManager>();
builder.Services.AddScoped<IAuditLogService, AuditLogService>();

builder.Services.AddScoped<CardManager>();
builder.Services.AddScoped<ICardService, CardService>();

builder.Services.AddScoped<CardTypeManager>();
builder.Services.AddScoped<ICardTypeService, CardTypeService>();

builder.Services.AddScoped<OperationTypeManager>();
builder.Services.AddScoped<IOperationTypeService, OperationTypeService>();

builder.Services.AddScoped<StatusManager>();
builder.Services.AddScoped<IStatusService, StatusService>();

builder.Services.AddScoped<TransactionManager>();
builder.Services.AddScoped<ITransactionService, TransactionService>();

builder.Services.AddScoped<TransactionTypeManager>();
builder.Services.AddScoped<ITransactionTypeService, TransactionTypeService>();

builder.Services.AddScoped<DepositManager>();
builder.Services.AddScoped<IDepositService, DepositService>();

builder.Services.AddScoped<WithdrawManager>();
builder.Services.AddScoped<IWithdrawService, WithdrawService>();

builder.Services.AddScoped<ExpenseManager>();
builder.Services.AddScoped<IExpenseService, ExpenseService>();

builder.Services.AddScoped<TransferManager>();
builder.Services.AddScoped<ITransferService, TransferService>();

builder.Services.AddScoped<PaymentManager>();
builder.Services.AddScoped<IPaymentService, PaymentService>();

// AutoMapper
builder.Services.AddAutoMapper(typeof(CustomerProfile).Assembly);
builder.Services.AddAutoMapper(typeof(AccountProfile).Assembly);
builder.Services.AddAutoMapper(typeof(AuditLogProfile).Assembly);
builder.Services.AddAutoMapper(typeof(CardProfile).Assembly);
builder.Services.AddAutoMapper(typeof(CardTypeProfile).Assembly);
builder.Services.AddAutoMapper(typeof(OperationTypeProfile).Assembly);
builder.Services.AddAutoMapper(typeof(StatusProfile).Assembly);
builder.Services.AddAutoMapper(typeof(TransactionProfile).Assembly);
builder.Services.AddAutoMapper(typeof(TransactionTypeProfile).Assembly);
builder.Services.AddAutoMapper(typeof(DepositProfile).Assembly);
builder.Services.AddAutoMapper(typeof(WithdrawProfile).Assembly);
builder.Services.AddAutoMapper(typeof(ExpenseProfile).Assembly);
builder.Services.AddAutoMapper(typeof(TransferProfile).Assembly);
builder.Services.AddAutoMapper(typeof(PaymentProfile).Assembly);


// FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();
builder.Services.AddValidatorsFromAssemblyContaining<CustomerCreateDtoValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<AccountCreateDtoValidator>();

builder.Services.AddMediatR(
    Assembly.GetExecutingAssembly(),   
    typeof(TransferCompletedEventHandler).Assembly // Domaini tarar tüm eventler için
);

var app = builder.Build();



// HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Bank API v1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();
app.UseMiddleware<PrettyMessageMiddleware>();
app.MapControllers();


app.Run();