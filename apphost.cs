#:sdk Aspire.AppHost.Sdk@13.1.2
#:package Aspire.Hosting.Python@13.1.2

var builder = DistributedApplication.CreateBuilder(args);

var migrator = builder.AddPythonApp("migrator", "./app", "migrate.py")
    .WithUv();

var app = builder.AddUvicornApp("app", "./app", "main:app")
    .WithUv()
    .WithExternalHttpEndpoints()
    .WaitForCompletion(migrator)
    .WithHttpHealthCheck("/health");

builder.Build().Run();
