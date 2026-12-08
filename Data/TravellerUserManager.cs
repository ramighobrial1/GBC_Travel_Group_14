using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace GBC_Travel_Group_48.Data;

// Every newly created user becomes a Traveller
public class TravellerUserManager(IUserStore<IdentityUser> store, IOptions<IdentityOptions> options,
    IPasswordHasher<IdentityUser> hasher, IEnumerable<IUserValidator<IdentityUser>> userValidators,
    IEnumerable<IPasswordValidator<IdentityUser>> passwordValidators, ILookupNormalizer normalizer,
    IdentityErrorDescriber errors, IServiceProvider services, ILogger<UserManager<IdentityUser>> logger)
    : UserManager<IdentityUser>(store, options, hasher, userValidators, passwordValidators, normalizer, errors, services, logger)
{
    public override async Task<IdentityResult> CreateAsync(IdentityUser user)
    {
        var result = await base.CreateAsync(user);
        return result.Succeeded ? await AddToRoleAsync(user, "Traveller") : result;
    }
}
