using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace api.Extensions
{
    public static class ClaimsExtensions
    {
        public static string GetUsername(this ClaimsPrincipal user)
        {
            var claim = user.FindFirst(ClaimTypes.GivenName);

            if (claim == null)
            {
                claim = user.FindFirst("given_name") ??
                        user.FindFirst(ClaimTypes.Name) ??
                        user.FindFirst("name") ??
                        user.FindFirst("preferred_username");
            }

            return claim?.Value ?? string.Empty;
        }
    }
}