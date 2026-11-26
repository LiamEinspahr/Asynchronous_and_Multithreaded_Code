// (new) using lines for your own folders go here

var builder = WebApplication.CreateBuilder(args);   // KEEP

// (new) register services here: SignalR, and your TickService

var app = builder.Build();                           // KEEP

app.UseHttpsRedirection();                           // KEEP

// (new) the pipeline goes here: default files, static files, map the hub

app.Run();                                           // KEEP