var builder = DistributedApplication.CreateBuilder(args);


var usersDb = builder.AddPostgres("postgres")
    .WithLifetime(ContainerLifetime.Persistent)
    .WithHostPort(5432)
    .AddDatabase("users-db");

var apiService = builder.AddProject<Projects.AspDotNetCoreIdentity_ApiService>("apiservice")
    .WithHttpHealthCheck("/health")
    .WaitFor(usersDb);

builder.AddProject<Projects.AspDotNetCoreIdentity_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
