using System;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Builder;
namespace PingPong;


public class Program : PingPongHub
{
    public static void Main(string[] args)
    {

        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddSignalR();
        var app = builder.Build();
        app.UseFileServer();
        app.MapHub<PingPongHub>("/pingPongHub");
        //app.MapGet("/", () => "Hello World!");

        app.Run();
    }
   
    




}

