using ENEM.Database;
using Microsoft.EntityFrameworkCore;

var build = WebApplication.CreateBuilder(args);

    build.Services.AddControllers();
    build.Services.AddEndpointsApiExplorer();
    build.Services.AddSwaggerGen();

var connectionString = build.Configuration.GetConnectionString("DefaultConnection");

//var connectionString = "server=localhost;database=Universities;user=root;password=MyChemicalRomanceÇç**!;";

Console.WriteLine(connectionString);
build.Services.AddDbContext<EnemDbContext> ( options => options.UseMySql (connectionString, ServerVersion.AutoDetect (connectionString) ) );

var app = build.Build();

    app.UseSwagger();
    app.UseSwaggerUI();
    
    app.MapGet("/", () => Results.Redirect("/swagger"));

    app.MapControllers();

app.Run();