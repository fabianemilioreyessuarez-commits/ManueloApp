using ManueloApp.Data;
using ManueloApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;

namespace ManueloApp.Pages;

public class EliminarModel : PageModel
{
    private readonly AppDbContext _context;

    public EliminarModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Contacto ContactoAEliminar { get; set; } = null!;

    public IActionResult OnGet(string id)
    {
        var contacto = _context.Contactos.Find(id);

        if (contacto == null)
        {
            return NotFound();
        }

        ContactoAEliminar = contacto;
        return Page();
    }

    public IActionResult OnPost()
    {
        _context.Contactos.Remove(ContactoAEliminar);
        _context.SaveChanges();
        return RedirectToPage("Index");
    }
}