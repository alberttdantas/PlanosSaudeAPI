using PlanosSaude.API.Middlewares;
using PlanosSaude.Application.Extensoes;
using PlanosSaude.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "Planos de Saúde API",
        Version = "v1",
        Description = "API REST para gerenciamento de beneficiários e contratações de planos de saúde."
    });
});

builder.Services.AddApplication();
builder.Services.AddInfrastructure();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Planos de Saúde API v1");
    c.RoutePrefix = string.Empty;
});

app.UseMiddleware<ManipuladorDeErrosMiddleware>();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
AppContext.SetSwitch("System.Globalization.UseNls", false);

app.Run();