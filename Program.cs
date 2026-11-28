using ConcurrencyLab.Sessions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();


//app.MapSession3();
//app.MapSession4();

// app.MapSession5();

// app.MapSession6();
// app.MapSession6b();

//app.MapSession7();

app.AddPostgresTesterApi();

// test fd

app.Run();
