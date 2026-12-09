using System.Reflection;
using Cyfrinair.Core;
using Scalar.AspNetCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        var assembly = typeof(Program).Assembly;
        var version = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        document.Info.Title = "Cyfrinair.Cymru API";
        document.Info.Version = version;
        document.Info.Description =
            "API ar gyfer creu cyfrineiriau, ymadroddion cyfrinachol Cymraeg a rhifau PIN. <br>"
            + "API for generating passwords, Welsh passphrases and PINs";
        
        return Task.CompletedTask;
    });
});

var app = builder.Build();

app.MapOpenApi();

app.MapScalarApiReference("/docs",options =>
{
    options.WithTitle("API Cyfrinair.Cymru")
        .WithTheme(ScalarTheme.Solarized)
        .WithDefaultHttpClient(ScalarTarget.PowerShell, ScalarClient.RestMethod)
        .DisableMcp()
        .WithClassicLayout()
        .ExpandAllModelSections()
        .ExpandAllResponses().ExpandAllTags();
    options.ShowSidebar = false;
});
app.UseHttpsRedirection();

var password = app.MapGroup("/password").WithTags("api.cyfrinair.cymru");
var passphrase = app.MapGroup("/passphrase").WithTags("api.cyfrinair.cymru");
var pin = app.MapGroup("/pin").WithTags("api.cyfrinair.cymru");

app.MapGet("/", () => Results.Redirect("/docs"))
    .ExcludeFromDescription()
    .ExcludeFromApiReference();
password.MapGet("/{quantity:int?}", GetPassword);
passphrase.MapGet("{quantity:int?}", GetPassphrase);
pin.MapGet("{quantity:int?}", GetPin);


app.Run();
return;

static IResult GetPassword(int quantity = 1,
    int? length = 25,
    bool includeDigits = true,
    bool includeSymbols = true,
    bool includeAmbiguousChars = false)
{
    
    if (quantity is < 1 or > 1000)
    {
        return TypedResults.BadRequest("Quantity must be between 5 and 1000.");
    }

    if (length is < 5 or > 1000)
    {
        return TypedResults.BadRequest("Length must be between 5 and 1000 characters.");
    }

    var options = new PasswordOptions()
    {
        Length = length ?? 25,
        IncludeDigits = includeDigits,
        IncludeSymbols = includeSymbols,
        IncludeAmbiguousChars = includeAmbiguousChars,
    };
    
    var passwordGenerator = new Password(options);
    var results = Enumerable.Range(0, quantity)
        .Select(_ => passwordGenerator.Generate())
        .ToArray();

    return TypedResults.Ok(results);
}

static IResult GetPassphrase(int quantity = 1,
    int words = 4,
    string separator = "-",
    DigitPlacementOption digitPlacement = DigitPlacementOption.Once,
    CasingOption casing = CasingOption.Upper)
{
    if (quantity is < 1 or > 1000) return TypedResults.BadRequest("Quantity must be between 1 and 1000.");
    if (words is < 1 or > 1000) return TypedResults.BadRequest("Words must be between 1 and 1000.");
    if (!Enum.IsDefined(digitPlacement)) return TypedResults.BadRequest("Invalid digit placement.");
    if (!Enum.IsDefined(casing)) return TypedResults.BadRequest("Invalid casing.");
    
    var options = new PassphraseOptions()
    {
        Words = words,
        Separator = separator[0],
        DigitPlacement = digitPlacement,
        Casing = casing
    };

    var passphraseGenerator = new Passphrase(options);
    var results = Enumerable.Range(0, quantity)
        .Select(_ => passphraseGenerator.Generate())
        .ToArray();
    return TypedResults.Ok(results);
}

static IResult GetPin(int quantity = 1, int? length = 4)
{
    if (quantity is < 1 or > 1000) return TypedResults.BadRequest("Quantity must be between 1 and 1000");
    if (length is < 1 or > 1000) return TypedResults.BadRequest("Length must be between 1 and 1000");
    
    var pinGenerator = new Pin();
    var results = Enumerable.Range(0, quantity)
        .Select(_ => pinGenerator.Generate(length ?? 4))
        .ToArray();
    return TypedResults.Ok(results);   
}