using Otel.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Security.Claims;



namespace Otel.Service
{
    public sealed class ClaimsPrincipalFactory : UserClaimsPrincipalFactory<AppUser, AppRole>
    {
        public ClaimsPrincipalFactory(
         UserManager<AppUser> userManager,
         RoleManager<AppRole> roleManager,
         IOptions<IdentityOptions> optionsAccessor)
         : base(userManager, roleManager, optionsAccessor)
        {
        }

        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(AppUser user)
        {
            var identity = await base.GenerateClaimsAsync(user);

            // Burada ek claim’ler tanımlanıyor
            identity.AddClaim(new Claim("Adi", user.Adi ?? ""));
            identity.AddClaim(new Claim("Soyadi", user.Soyadi ?? ""));
            identity.AddClaim(new Claim("IsActive", user.IsActive.ToString()));
            identity.AddClaim(new Claim("TC", user.TC ?? ""));

            return identity;
        }

    }
}
