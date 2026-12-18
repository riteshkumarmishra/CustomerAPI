var builder = WebApplication.CreateBuilder(args);

// Register Controllers
builder.Services.AddControllers();

// Configure Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Enable Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

//now i an doing the changes in the Dev branch
//this is the second time push code in dev branch
//this is third time push the code in dev

// Redirect root URL to Swagger
//app.MapGet("/", () => Results.Redirect("/swagger"));

app.Run();