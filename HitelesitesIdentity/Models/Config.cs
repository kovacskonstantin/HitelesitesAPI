using Duende.IdentityServer.Models;

namespace HitelesitesIdentity.Models
{
    public class Config
    {
        // 1. Milyen jogosultság (scope) létezik
        public static IEnumerable<ApiScope> ApiScopes =>
        [
            new ApiScope("HitelesitesAPI", "Saját Web API elérése")
        ];

        // 2. Ez teszi bele az "aud": "HitelesitesAPI" (Audience) mezőt a tokenbe
        // és átemeli a CustomProfileService-ből érkező 'role' és 'name' claim-eket
        public static IEnumerable<ApiResource> ApiResources =>
        [
            new ApiResource("HitelesitesAPI", "Hitelesítés példa web API")
        {
            Scopes = { "HitelesitesAPI" },
            UserClaims = { "role", "name" }
        }
        ];

        // 3. A WPF kliens alkalmazás
        public static IEnumerable<Client> Clients =>
        [
            new Client
        {
            ClientId = "kliens_megnevezese",
            AllowedGrantTypes = GrantTypes.ResourceOwnerPassword,
            ClientSecrets = { new Secret("Hitelesites_Kliens_Titkos_Kulcs_2026_abcdefgh".Sha256()) },
            AllowedScopes = { "HitelesitesAPI" },
            
            // Engedélyezi az 'offline_access' scope kérését (Refresh Tokenhez)
            AllowOfflineAccess = true
        }
        ];

    }

}
