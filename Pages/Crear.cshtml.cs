using ManueloApp.Data;
using ManueloApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;

namespace ManueloApp.Pages;
public class CrearModel : PageModel
{
    private readonly AppDbContext _context;

    public CrearModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Contacto NuevoContacto { get; set; } = null!;

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        _context.Contactos.Add(NuevoContacto);
        _context.SaveChanges();
        return RedirectToPage("Index");
    }
}