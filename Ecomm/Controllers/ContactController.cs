using Ecomm.Data;
using Ecomm.Models;
using Ecomm.Models.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Numerics;

namespace Ecomm.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactController : ControllerBase
    {
        private readonly ApplicationDbContext context;
        //private readonly List<string> ListSubjects = new List<string>()
        //{
        //    "order status", "Refund Request","Job Application", "Other"
        //}; 

        public ContactController(ApplicationDbContext context)
        {
            this.context = context;
        }

        [HttpGet("subjects")] // here we added subjects route bcus in below there is same method
        public IActionResult GetSubjects()
        {
            var ListSubjects = context.Subjects.ToList();
            return Ok(ListSubjects);
        }

        [Authorize(Roles ="admin")]
        [HttpGet]
        public IActionResult GetContacts(int? page)
        {
            if (page == null || page < 1)
            {
                page = 1;
            }

            int pageSize = 5;
            int totalPages;

            int count = context.Contacts.Count();
            totalPages = (int)Math.Ceiling((double)count / pageSize);

            var contacts = context.Contacts
                .Include(c => c.Subject)
                .OrderByDescending(c => c.ID)
                .Skip((page.Value - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var response = new
            {
                Contacts = contacts,
                TotalPages = totalPages,
                PageSize = pageSize,
                Page = page
            };

            return Ok(response);
        }

        [Authorize(Roles = "admin")]
        [HttpGet("{id}")]
        public IActionResult GetContact(int id)
        {
            var contact = context.Contacts.Include(c => c.Subject).FirstOrDefault(c=>c.ID ==id);
            if(context == null)
            {
                return NotFound();
            }
            return Ok(contact);
        }
        [HttpPost]
        public IActionResult CreateContact(ContactDto contactDto)
        {
            var subject = context.Subjects.Find(contactDto.SubjectId);
            if (subject == null)
            {
                ModelState.AddModelError("Subject", "Please select a valid subjects");
                return BadRequest(ModelState);
            }
            Contact contact = new Contact()
            {
                FirstName = contactDto.FirstName,
                LastName =contactDto.LastName,
                Phone = contactDto.Phone ??"",
                Email = contactDto.Email,
                Subject = subject,
                Message = contactDto.Message,
                CreatedAd= DateTime.Now
            };
            context.Contacts.Add(contact);
            context.SaveChanges();
            return Ok(contact);
        }
        /*
        [HttpPut("{id}")]
        public IActionResult UpdateContact(int id, ContactDto contactDto)
        {
            var subject = context.Subjects.Find(contactDto.SubjectId);
            if (subject == null)
            {
                ModelState.AddModelError("Subject", "Please select a valid subjects");
                return BadRequest(ModelState);
            }
            var contact = context.Contacts.Find(id);
            if( contact ==null)
            {
                return NotFound();
            }

// look and find difference between two of them

            contact.FirstName = contactDto.FirstName;
            contact.LastName = contactDto.LastName;
            contact.Phone = contactDto.Phone ?? "";
            contact.Email = contactDto.Email;
            contact.Subject = subject;
            contact.Message = contactDto.Message;
            context.SaveChanges();
            return Ok();
        }
        */
        [Authorize(Roles = "admin")]
        [HttpDelete("{id}")]
        public IActionResult DeleteContact(int id)
        {
            /* First method
            var contact = context.Contacts.Find(id);
            if (contact == null)
            {
                return NotFound();
            }
            context.Contacts.Remove(contact);
            context.SaveChanges();
            return Ok();
            */
            // method Second
            try
            {
                var contact = new Contact()
                {
                    ID = id,
                    Subject = new Subject()
                };
                context.Contacts.Remove(contact);
                context.SaveChanges();
            }
            catch(Exception ex)
            {
                return NotFound();

            }
            return Ok();


        }
    }
}
