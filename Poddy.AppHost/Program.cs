var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.Poddy>("poddy");

builder.Build().Run();
