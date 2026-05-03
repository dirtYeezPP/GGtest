using GGtest;
using GGtest.Models;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build(); //u have app ready to köra

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) {
    app.MapOpenApi();
}
app.UseHttpsRedirection();


app.MapPost("/gossip/", ([FromBody] CatThing body) => $"isac b was found gaming some {body} porno game");

app.MapPost("/dog/{name}/{age}", (string name, int age) => $"{name} is dog name and {age} is dog age");



app.Run(); //always at end

