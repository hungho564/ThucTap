using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

[Route("api/[controller]")]
[ApiController]
public class ProductController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var data = _context.Products.ToList();
        return Ok(data);
    }


    [HttpPost]
    public IActionResult Create(Product p)
    {
        _context.Products.Add(p);
        _context.SaveChanges();
        return Ok(p);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var p = _context.Products.Find(id);
        if (p == null) return NotFound();
        return Ok(p);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Product p)
    {
        var existing = _context.Products.Find(id);
        if (existing == null) return NotFound();

        existing.Name = p.Name;
        existing.Price = p.Price;

        _context.SaveChanges();
        return Ok(existing);
    }


    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var p = _context.Products.Find(id);
        if (p == null) return NotFound();

        _context.Products.Remove(p);
        _context.SaveChanges();

        return Ok();
    }
}