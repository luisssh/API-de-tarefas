using ApiTarefas.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

var frontEndPath = Path.Combine(Directory.GetCurrentDirectory(), "Front-end");
if (Directory.Exists(frontEndPath))
{
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(frontEndPath),
        RequestPath = ""
    });
}
else
{
    Console.WriteLine("Atenção: pasta Front-end não encontrada!");
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapFallback(async context =>
{
    await context.Response.SendFileAsync(Path.Combine(frontEndPath, "index.html"));
});

app.MapControllers();

app.Run();
