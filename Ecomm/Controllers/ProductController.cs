using Ecomm.Data;
using Ecomm.Models;
using Ecomm.Models.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;

namespace Ecomm.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ApplicationDbContext context;
        private readonly IWebHostEnvironment env;

        private readonly List<string> ListCategories = new List<string>()
        {
            "Mobile", "Computers", "Accessories", "Printers", "Cameras", "Others"
        };

        public ProductController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            this.context = context;
            this.env = env;
        }

        [HttpGet("categories")]
        public IActionResult GetCategories()
        {
            return Ok(ListCategories);
        }

        [HttpGet]
        public IActionResult GetProducts(string? search, string? category, int? minPrice, int? maxPrice, string? sort, string? order,
            int? page)
        {
            IQueryable<Product> query = context.Products;

            if (search != null)
            {
                query = query.Where(p => p.Name.Contains(search) || p.Description.Contains(search));
            }
            if (category != null)
            {
                query = query.Where(p => p.Category == category);
            }
            if (maxPrice != null)
            {
                query = query.Where(p => p.Price <= maxPrice);
            }
            if (minPrice != null)
            {
                query = query.Where(p => p.Price >= minPrice);
            }
            if (sort == null) sort = "id";
            if (order == null || order != "asc") order = "desc";

            if (sort.ToLower() == "name")
            {
                if (order == "asc")
                {
                    query = query.OrderBy(p => p.Name);
                }
                else
                {
                    query = query.OrderByDescending(p => p.Name);
                }
            }
            else if (sort.ToLower() == "brand")
            {
                if (order == "asc")
                {
                    query = query.OrderBy(p => p.Brand);
                }
                else
                {
                    query = query.OrderByDescending(p => p.Brand);
                }
            }
            else if (sort.ToLower() == "category")
            {
                if (order == "asc")
                {
                    query = query.OrderBy(p => p.Category);
                }
                else
                {
                    query = query.OrderByDescending(p => p.Category);
                }
            }
            else if (sort.ToLower() == "price")
            {
                if (order == "asc")
                {
                    query = query.OrderBy(p => p.Price);
                }
                else
                {
                    query = query.OrderByDescending(p => p.Price);
                }
            }
            else if (sort.ToLower() == "date")
            {
                if (order == "asc")
                {
                    query = query.OrderBy(p => p.CreatedAT);
                }
                else
                {
                    query = query.OrderByDescending(p => p.CreatedAT);
                }
            }
            else 
            {
                if (order == "asc")
                {
                    query = query.OrderBy(p => p.ID);
                }
                else
                {
                    query = query.OrderByDescending(p => p.ID);
                }
            }

            //pagination func
            if (page == null || page < 1) page = 1;
            int pageSize = 5;
            int totalPages =0;

            decimal count = query.Count();
            totalPages = (int)Math.Ceiling(count / pageSize);

            query = query.Skip((int)(page - 1) * pageSize).Take(pageSize);

            var products = query.ToList();
            var response = new
            {
                Products = products,
                TotalPages = totalPages,
                PageSize = pageSize,
                Page = page
            };

            return Ok(response);
        }

        [HttpGet("{id}")]
        public IActionResult GetProduct(int id)
        {
            var product = context.Products.Find(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }

        [Authorize(Roles = "admin")]
        [HttpPost]
        public IActionResult CreateProduct([FromForm] Productdto productdto)
        {
            if (!ListCategories.Contains(productdto.Category))
            {
                ModelState.AddModelError("Category", "Please select a valid category");
                return BadRequest(ModelState);
            }
            if (productdto.ImageFile == null)
            {
                ModelState.AddModelError("ImageFile", "the image is req");
                return BadRequest(ModelState);
            }

            string imageFileName = DateTime.Now.ToString("yyyymmddHHmmssfff");
            imageFileName += Path.GetExtension(productdto.ImageFile.FileName);

            string imageFolder = env.WebRootPath + "/images/products/";

            using (var stream = System.IO.File.Create(imageFolder + imageFileName))
            {
                productdto.ImageFile.CopyTo(stream);
            }

            Product product = new Product()
            {
                Name = productdto.Name,
                Brand = productdto.Brand,
                Category = productdto.Category,
                Price = productdto.Price,
                Description = productdto.Description ?? "",
                ImageFileName = imageFileName,
                CreatedAT = DateTime.Now
            };
            context.Products.Add(product);
            context.SaveChanges();

            return Ok(product);
        }
        [Authorize(Roles = "admin")]
        [HttpPut("{id}")]
        public IActionResult UpdateProduct(int id, [FromForm] Productdto productdto)
        {
            if (!ListCategories.Contains(productdto.Category))
            {
                ModelState.AddModelError("Category", "Please select a valid category");
                return BadRequest(ModelState);
            }

            var product = context.Products.Find(id);
            if (product == null)
            {
                return NotFound();
            }

            string imageFileName = product.ImageFileName;
            if (productdto.ImageFile != null)
            {
                imageFileName = DateTime.Now.ToString("yyyymmddHHmmssfff");
                imageFileName += Path.GetExtension(productdto.ImageFile.FileName);

                string imageFolder = env.WebRootPath + "/images/products/";

                using (var stream = System.IO.File.Create(imageFolder + imageFileName))
                {
                    productdto.ImageFile.CopyTo(stream);
                }

                System.IO.File.Delete(imageFolder + product.ImageFileName);
            }

            product.Name = productdto.Name;
            product.Brand = productdto.Brand;
            product.Category = productdto.Category;
            product.Price = productdto.Price;
            product.Description = productdto.Description ?? "";
            product.ImageFileName = imageFileName;

            context.SaveChanges();

            return Ok(product);
        }
        [Authorize(Roles = "admin")]
        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var product = context.Products.Find(id);
            if (product == null)
            {
                return NotFound();
            }

            string imageFolder = env.WebRootPath + "/images/products/";
            System.IO.File.Delete(imageFolder + product.ImageFileName);

            context.Products.Remove(product);
            context.SaveChanges();

            return Ok();
        }
    }
}
