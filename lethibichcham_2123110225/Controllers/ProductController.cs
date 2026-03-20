using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;           // <<< THIẾU DÒNG NÀY!
using lethibichcham_2123110225.Data;
using lethibichcham_2123110225.Models;

namespace lethibichcham_2123110225.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly AppDBContext _context;

    public ProductsController(AppDBContext context)
    {
        _context = context;
    }

    // GET: api/products
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
    {
        return await _context.Products.ToListAsync();  // Cần using Microsoft.EntityFrameworkCore
    }

    // GET: api/products/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if (product == null)
        {
            return NotFound();
        }

        return product;
    }

    // POST: api/products
    [HttpPost]
    public async Task<ActionResult<Product>> PostProduct(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();  // Cần using Microsoft.EntityFrameworkCore

        return CreatedAtAction(nameof(GetProduct), new { id = product.ProductId }, product);
    }
}