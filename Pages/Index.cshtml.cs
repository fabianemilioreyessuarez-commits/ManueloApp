using ManueloApp.Data;
using ManueloApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;

namespace ManueloApp.Pages;

[Authorize]
public class IndexModel : PageModel
{

    private readonly AppDbContext _context;

    public IndexModel (AppDbContext context)
    {
        _context = context;
    }

    public List<Contacto> Contactos { get; set; } = new();
    public void OnGet()
    {
        Contactos = _context.Contactos.ToList();
    }
}
