using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class BookController : ControllerBase
{
    private readonly AppDbContext _context;

    public BookController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(await _context.Books.ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Post(Book b)
    {
        _context.Books.Add(b);
        await _context.SaveChangesAsync();
        return Ok(b);
    }
}