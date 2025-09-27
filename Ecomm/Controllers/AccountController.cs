using Ecomm.Data;
using Ecomm.Models;
using Ecomm.Models.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace Ecomm.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IConfiguration configuration;
        private readonly ApplicationDbContext context;

        public AccountController(IConfiguration configuration, ApplicationDbContext context)
        {
            this.configuration = configuration;
            this.context = context;
        }

        [HttpPost("Register")]
        public IActionResult Register(Userdto userdto)
        {
            var emailCount = context.Users.Count(u => u.Email == userdto.Email);
            if (emailCount > 0)
            {
                ModelState.AddModelError("Email", "This email address is already used");
                return BadRequest(ModelState);
            }

            var passwordHasher = new PasswordHasher<User>();
            var encryptedPassword = passwordHasher.HashPassword(new User(), userdto.Password);

            User user = new User()
            {
                FirstName = userdto.FirstName,
                LastName = userdto.LastName,
                Email = userdto.Email,
                Phone = userdto.Phone ?? "",
                Address = userdto.Address,
                Password = encryptedPassword,
                Role = "client",
                CreatedAt = DateTime.Now
            };

            context.Users.Add(user);
            context.SaveChanges();

            var jwt = CreateJwtoken(user);

            UserProfiledto userProfiledto = new UserProfiledto()
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Phone = user.Phone ?? "",
                Address = user.Address,
                Role = user.Role,
                CreatedAt = DateTime.Now
            };

            var response = new
            {
                JWToken = jwt,
                User = userProfiledto
            };

            return Ok(response);
        }

        [HttpPost("Login")]
        public IActionResult Login(string email, string password)
        {
            var user = context.Users.FirstOrDefault(u => u.Email == email);
            if (user == null)
            {
                ModelState.AddModelError("Error", "Email or password not valid");
                return BadRequest(ModelState);
            }

            var passwordHasher = new PasswordHasher<User>();
            var result = passwordHasher.VerifyHashedPassword(new User(), user.Password, password);
            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("Password", "Wrong password");
                return BadRequest(ModelState);
            }

            var jwt = CreateJwtoken(user);

            UserProfiledto userProfiledto = new UserProfiledto()
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Phone = user.Phone ?? "",
                Address = user.Address,
                Role = user.Role,
                CreatedAt = DateTime.Now
            };

            var response = new
            {
                JWToken = jwt,
                User = userProfiledto
            };

            return Ok(response);
        }
        /*
         [Authorize]
         [HttpGet("AuthorizeAuthenticatedUsers")]
         public IActionResult AuthorizeAuthenticatedUsers()
         {
             return Ok("You are authorized.");
         }
        
 [Authorize(Roles ="admin")]
 [HttpGet("AuthorizeAdmin")]
 public IActionResult AuthorizeAdmin()
 {
     return Ok("You are authorized.");
 }
 [Authorize(Roles ="admin,seller")]
 [HttpGet("AuthorizeAdminAndSeller")]
 public IActionResult AuthorizeAdminAndSeller ()
 {
     return Ok("You are authorized.");
 }

 claims getter

 [Authorize]
 [HttpGet("GetTokenClaims")]
 public IActionResult GetTokenClaims()
 {
     var identity = User.Identity as ClaimsIdentity;
     if (identity != null)
     {
         Dictionary<string, string> claims = new Dictionary<string, string>();
         foreach (Claim claim in identity.Claims)
         {
             if (!claims.ContainsKey(claim.Type))
             {
                 claims.Add(claim.Type, claim.Value);
             }
         }
         return Ok(claims);
     }
     return Ok();
 }*/
        //[HttpPost("ForgetPassword")]
        //public IActionResult ForgetPassword(string email)
        //{
        //    var user = context.Users.FirstOrDefault(u => u.Email == email);
        //    if (user == null)
        //    {
        //        return NotFound();
        //    }
        //    //delete any old password reset rqst
        //    var oldPswdReset = context.PasswordResets.FirstOrDefault(r => r.Email == email);
        //    if (oldPswdReset != null)
        //    {
        //        context.Remove(oldPswdReset);
        //    }
        //    // create pswrd Reset token
        //    string token = Guid.NewGuid().ToString() + "-" + Guid.NewGuid().ToString();

        //    var pwdReset = new PasswordReset()
        //    {
        //        Email = email,
        //        Token = token,
        //        CreatedAt = DateTime.Now
        //    };
        //    context.PasswordResets.Add(pwdReset);
        //    context.SaveChanges();

        //    // send the pwsd reset token by email to the user
        //    string emailsubject = "Password Reset";
        //    string username = user.FirstName + " " + user.LastName;
        //    string emailMessage = "Dear " + username + "\n" +
        //        "We received your password reset rqst.\n" +
        //        "Please copy the following token and paste it in the password reset form:\n" +
        //        token + "]n]n" +
        //        "Best regards \n";
        //    return Ok();

        //}
        //[HttpPost("ResetPassword")]
        //public IActionResult ResetPassword(string token, string password)
        //{
        //    var pswdReset = context.PasswordResets.FirstOrDefault(r => r.Token == token);
        //    if(pswdReset ==null)
        //    {
        //        ModelState.AddModelError("Token", "wrong/expired token");
        //        return BadRequest(ModelState);
        //    }
        //    var user = context.Users.FirstOrDefault(u => u.Email == pswdReset.Email);
        //    if(user ==null)
        //    {
        //        ModelState.AddModelError("Token", "wrong/expired token");
        //        return BadRequest(ModelState);
        //    }
        //    //encrypt pswrd
        //    var passwordHasher = new PasswordHasher<User>();
        //    string encryptedpswd = passwordHasher.HashPassword(new User(), password);

        //    //save necytped pswrd
        //    user.Password = encryptedpswd;
        //    //delte token
        //    context.PasswordResets.Remove(pswdReset);
        //    context.SaveChanges();

        //    return Ok();
        //} vid 13 and 14


        //Read userprofie
        [Authorize]
        [HttpGet("Profile")]
        public IActionResult GetProfile()
        {
            var identity = User.Identity as ClaimsIdentity;
            if (identity == null)
                return Unauthorized();

            // Look for the "id" claim that exists in your token
            var claim = identity.Claims.FirstOrDefault(c => c.Type == "id");
            if (claim == null)
            {
                // For debugging: see all available claims
                var allClaims = identity.Claims.Select(c => new { c.Type, c.Value }).ToList();
                return Unauthorized($"Claim 'id' not found. Available claims: {JsonSerializer.Serialize(allClaims)}");
            }

            if (!int.TryParse(claim.Value, out int id))
                return Unauthorized("Invalid user ID format");

            var user = context.Users.Find(id);
            if (user == null)
                return Unauthorized("User not found");

            var userProfileDto = new UserProfiledto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Phone = user.Phone,
                Address = user.Address,
                Role = user.Role,
                CreatedAt = user.CreatedAt
            };

            return Ok(userProfileDto);
        }
        [Authorize]
        [HttpPut("UpdateProfile")]
        public IActionResult UpdateProfile([FromBody] UserProfileUpdateDto profileDto)
        {
            var userId = int.Parse(User.FindFirst("id")?.Value);
            var user = context.Users.Find(userId);

            if (user == null) return NotFound();

            // Check if email exists (only if changing email)
            if (user.Email != profileDto.Email && context.Users.Any(u => u.Email == profileDto.Email))
                return BadRequest("Email already in use");

            // Update profile
            user.FirstName = profileDto.FirstName;
            user.LastName = profileDto.LastName;
            user.Email = profileDto.Email;
            user.Phone = profileDto.Phone ?? user.Phone;  // Keep existing if null
            user.Address = profileDto.Address;

            context.SaveChanges();

            return Ok("Profile updated");
        }

        [Authorize]
        [HttpPut("UpdatePassword")]
        public IActionResult UpdatePassword([FromBody] PasswordUpdateDto passwordDto)
        {
            var userId = int.Parse(User.FindFirst("id")?.Value);
            var user = context.Users.Find(userId);

            if (user == null) return NotFound();

            // Verify current password
            var hasher = new PasswordHasher<User>();
            if (hasher.VerifyHashedPassword(user, user.Password, passwordDto.CurrentPassword) == PasswordVerificationResult.Failed)
                return BadRequest("Current password is incorrect");

            // Update password
            user.Password = hasher.HashPassword(user, passwordDto.NewPassword);
            context.SaveChanges();

            return Ok("Password updated");
        }

        private string CreateJwtoken(User user)
        {
            List<Claim> claims = new List<Claim>()
            {
                new Claim("id", user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("role", user.Role)
            };

            string strkey = configuration["JwtSettings:Key"]!;
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(strkey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

            var token = new JwtSecurityToken(
                issuer: configuration["JwtSettings:Issuer"],
                audience: configuration["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: creds
            );

            var jwt = new JwtSecurityTokenHandler().WriteToken(token);
            return jwt;
        }
    }
}
