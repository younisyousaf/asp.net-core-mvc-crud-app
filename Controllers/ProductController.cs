using first_mvc_web_app.Data;
using first_mvc_web_app.DTOs.Product;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace first_mvc_web_app.Controllers
{
    [Authorize]
    public class ProductController(AppDbContext _context) : Controller
    {
        public IActionResult Index()
        {
            var productsList = _context.Products.Select(
                prod => new ProductDto
                {
                    ProductId = prod.Id,
                    ProductName = prod.ProductName,
                    ProductDescription = prod.ProductDescription,
                    ProductPrice = prod.ProductPrice,
                    ProductColor = prod.ProductColor
                }
                ).ToList();
            return View(productsList);
        }

        public IActionResult AddProduct()
        {
            return View();
        }

        public async Task<IActionResult> CreateProduct(ProductDto dto)
        {
            if (dto == null || dto.ProductName == null || dto.ProductDescription == null || dto.ProductPrice == null || dto.ProductColor == null)
            {
                ViewBag.ErrorMessage = "Please fill in all the fields.";
                return View("AddProduct");
            }

            _context.Products.Add(new Models.ProductModel
            {
                ProductName = dto.ProductName,
                ProductDescription = dto.ProductDescription,
                ProductPrice = dto.ProductPrice,
                ProductColor = dto.ProductColor
            });

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Product added successfully!";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> EditProduct(int id)
        {
            var product = await _context.Products.Select(
                prod => new ProductDto
                {
                    ProductId = prod.Id,
                    ProductName = prod.ProductName,
                    ProductDescription = prod.ProductDescription,
                    ProductPrice = prod.ProductPrice,
                    ProductColor = prod.ProductColor
                })
                    .FirstOrDefaultAsync(prod => prod.ProductId == id);
            return View(product);
        }

        public async Task<IActionResult> UpdateProduct(ProductDto dto)
        {
            if (dto == null || dto.ProductName == null || dto.ProductDescription == null || dto.ProductPrice == null || dto.ProductColor == null)
            {
                ViewBag.ErrorMessage = "Please fill in all the fields.";
                return View("EditProduct");
            }

            var updateProd = _context.Products.FirstOrDefault(
                prod => prod.Id == dto.ProductId
             );

            updateProd.ProductName = dto.ProductName;
            updateProd.ProductPrice = dto.ProductPrice;
            updateProd.ProductDescription = dto.ProductDescription;
            updateProd.ProductColor = dto.ProductColor;

            _context.Products.Update(updateProd);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Product updated successfully!";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FirstOrDefaultAsync(prod => prod.Id == id);
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Product deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}
