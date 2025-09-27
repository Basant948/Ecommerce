using Azure;
using Ecomm.Data;
using Ecomm.Models.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Ecomm.Controllers
{
    [Authorize(Roles = "admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext context;

        public UsersController(ApplicationDbContext context)
        {
            this.context = context;
        }
        [HttpGet]
        public IActionResult GetUsers(int? page)
        {
            if (page == null || page < 1)
            {
                page = 1;
            }

            int pageSize = 5;
            int totalPages= 0;

            decimal count = context.Contacts.Count();
            totalPages = (int)Math.Ceiling((double)count / pageSize);

            var users = context.Users
                .OrderByDescending(u => u.Id)
                .Skip((int)(page -1) * pageSize)
                .ToList();

            List<UserProfiledto> userProfiles = new List<UserProfiledto>();
            foreach(var user in users)
            {
                var userprofileDto = new UserProfiledto()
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
                userProfiles.Add(userprofileDto);
            }
            var response = new
            {
               users= userProfiles,
               TotalPages =totalPages,
               Pagesize =pageSize,
               Page = page

            };
            return Ok(response);
        }
        [HttpGet("{id}")]
        public IActionResult GetUsers(int id)
        {
            var user = context.Users.Find(id);
            if (user == null)
            {
                return NotFound();
            }
            var userprofileDto = new UserProfiledto()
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
            return Ok(userprofileDto);
        }
    }
}
