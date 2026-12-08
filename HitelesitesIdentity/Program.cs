using Duende.IdentityServer.Models;
using HitelesitesIdentity.Models;

namespace HitelesitesIdentity
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<HitelesitContext>();

            builder.Services.AddIdentityServer(options =>
            {
                options.IssuerUri = "https://localhost:5000";
            })
            .AddInMemoryApiScopes(Config.ApiScopes)
            .AddInMemoryApiResources(Config.ApiResources)
            .AddInMemoryClients(Config.Clients)
            .AddResourceOwnerValidator<HitelesitesPasswordValidator>()
            .AddProfileService<HitelesitesProfileService>()
            .AddDeveloperSigningCredential();

            var app = builder.Build();

            app.UseIdentityServer();
            app.Run();
        }
    }
}