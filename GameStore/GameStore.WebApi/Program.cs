using GameStore.WebApi.Startup;

DependenciesConfig.AddLogging();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMemoryCache();

builder.ConfigureBlobStorage();
builder.ConfigureEmailNotificationService();
builder.AddDependencies();
builder.AddCorsService();

builder.AddDataBase();
builder.AddMongoDb();
builder.AddIdentityDb();

builder.ConfigureAndUseAuthentication();

builder.UseFileLogging();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseOpenApi();
app.UseExceptionHandling();
app.UseTotalGamesCountHeader();
app.UseCorsService();
app.UseRequestLogging();

app.UseHttpsRedirection();

app.AddBearerToAuthenticationString();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
