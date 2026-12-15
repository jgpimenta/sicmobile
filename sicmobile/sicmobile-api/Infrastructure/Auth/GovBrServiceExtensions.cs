using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using SicMobile.Api.Infrastructure.Auth;
using System.Net.Security;
using System.Security.Authentication;

namespace SicMobile.Api.Infrastructure.Auth;

public static class GovBrServiceExtensions
{
    public static IServiceCollection AddGovBrIntegration(this IServiceCollection services, IConfiguration config)
    {
        services.AddOptions<GovBrOptions>()
            .Bind(config.GetSection(GovBrOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Chaves públicas e issuer do IDP.SP, com cache e renovação automática.
        services.AddSingleton(sp =>
        {
            var opts = sp.GetRequiredService<IOptions<GovBrOptions>>().Value;
            return new ConfigurationManager<OpenIdConnectConfiguration>(
                opts.MetadataAddress,
                new OpenIdConnectConfigurationRetriever(),
                new HttpDocumentRetriever { RequireHttps = true });
        });

        // Manual, seção 1.1.7: exigir TLS 1.2 ou superior nas chamadas ao IDP.SP.
        services.AddHttpClient<GovBrAutenticacaoService>()
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
            {
                SslOptions = new SslClientAuthenticationOptions
                {
                    EnabledSslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13
                }
            });

        return services;
    }
}
