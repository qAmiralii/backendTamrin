using Tamrin.Entities;
using Scalar.AspNetCore;
using Tamrin.Contexts;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<TourinoDB>();

builder.Services.AddAuthorization();

builder.Services.AddIdentityApiEndpoints<User>()
    .AddEntityFrameworkStores<TourinoDB>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();

    // Automatically redirect to Scalar documentation
    app.MapGet("/", () => Results.Redirect("/scalar"));
}

app.UseHttpsRedirection();


app.MapPost("/v1/register", async Task<Results<Ok, ValidationProblem>>
            ([FromBody] RegistrationRequest registration, HttpContext context, [FromServices] IServiceProvider sp) =>
        {
            var userManager = sp.GetRequiredService<UserManager<User>>();

            if (!userManager.SupportsUserPhoneNumber)
            {
                throw new NotSupportedException($"requires a user store with phone number support.");
            }

            var userStore = sp.GetRequiredService<IUserStore<User>>();
            var phoneNumberStore = (IUserPhoneNumberStore<User>)userStore;
            var phoneNumber = registration.PhoneNumber;

            if (string.IsNullOrEmpty(phoneNumber))
            {
                return CreateValidationProblem("phoneNumber","You must have a number");
            }

            var user = new User();
            await userStore.SetUserNameAsync(user, phoneNumber, CancellationToken.None);
            await phoneNumberStore.SetPhoneNumberAsync(user, phoneNumber, CancellationToken.None);
            user.UserName = phoneNumber;
            user.PhoneNumber = phoneNumber;

            if (user.UserName == "" || user.PhoneNumber == "")
            {
                return CreateValidationProblem("ساخت حساب کاربری به مشکل خورد");
            }

            await SendConfirmationPhoneNumberAsync(user.OTP);
            return TypedResults.Ok();
        });

async Task SendConfirmationPhoneNumberAsync(string number)
{
    ///...
}

static ValidationProblem CreateValidationProblem(
string errorCode,
params string[] errorDescriptions)
{
    return TypedResults.ValidationProblem(
        new Dictionary<string, string[]>
        {
            [errorCode] = errorDescriptions
        });
}


// object MapIdentityApi()
// {
//     throw new NotImplementedException();
// }


// app.MapIdentityApi<User>();

app.Run();

