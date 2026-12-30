using ChatWithPDF.Application;
using ChatWithPDF.Infrastructure;
var builder=WebApplication.CreateBuilder(args);
string Config(string key)=>builder.Configuration[key]??throw new InvalidOperationException($"Missing {key}");
builder.Services.AddHttpClient(); builder.Services.AddScoped<IPdfReader,PdfReader>(); builder.Services.AddScoped<Rag>();
builder.Services.AddScoped<IAi>(s=>new AzureAi(s.GetRequiredService<IHttpClientFactory>().CreateClient(),Config("AzureOpenAI:Endpoint"),Config("AzureOpenAI:Key"),Config("AzureOpenAI:Embedding"),Config("AzureOpenAI:Chat")));
builder.Services.AddScoped<IIndex>(s=>new AzureIndex(s.GetRequiredService<IHttpClientFactory>().CreateClient(),Config("Search:Endpoint"),Config("Search:Key"),Config("Search:Index")));
builder.Services.AddControllers(); builder.Services.AddProblemDetails(); var app=builder.Build(); app.UseExceptionHandler(); app.MapControllers(); app.Run();
