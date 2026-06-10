using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;

namespace Infrastructure.Identity.Services
{
    public class TokenClaimsTransformer : IClaimsTransformation
    {
        public Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
        {
            var identity = (ClaimsIdentity)principal.Identity!;
            
            if (principal.HasClaim(c => c.Type == "client_scope") && !principal.HasClaim(c => c.Type == "gateway_clearance"))
            {
                identity.AddClaim(new Claim("gateway_clearance", "HighThroughputPartition"));
            }

            return Task.FromResult(principal);
        }
    }
}