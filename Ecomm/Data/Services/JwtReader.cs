using Ecomm.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Security.Claims;

namespace Ecomm.Data.Services
{
    public class JwtReader
    {
        public static int GetUsersId(ClaimsPrincipal user)
        {
            var identity = user.Identity as ClaimsIdentity;
            if (identity == null)
            {
                return 0;
            }
            var claim = identity.Claims.FirstOrDefault(c => c.Type.ToLower() == "id");
            if (claim == null)
            {
                return 0;
            }
            int id;
            try
            {
                id = int.Parse(claim.Value);
            }
            catch (Exception)
            {
                return 0;
            }
            return id;           
        }
        public static string GetUserRole(ClaimsPrincipal user)
        {
            var identity = user.Identity as ClaimsIdentity;
            if (identity == null)
            {
                return "";
            }
            var claim = identity.Claims.FirstOrDefault(c => c.Type.ToLower().Contains("role"));
            if (claim == null)
            {
                return "";
            }
            return claim.Value;
        }
        public static Dictionary<string,string> GetUserClaims (ClaimsPrincipal user)
        {
            Dictionary<string, string> claims = new Dictionary<string, string>();
            var identity = user.Identity as ClaimsIdentity;
            if (identity != null)
            {
                foreach(Claim claim in identity.Claims)
                {
                    claims.Add(claim.Type, claim.Value);
                }
            }
            return claims;
        }
    }
}
