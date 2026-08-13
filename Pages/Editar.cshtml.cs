using ManueloApp.Data;
using ManueloApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;

namespace ManueloApp.Pages;
public class EditarModel : PageModel
{
    private readonly AppDbContext _context;

    public EditarModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Contacto EditarContacto{ get; set; } = null!;

    public IActionResult OnGet(string id)
    {
        var contacto= _context.Contactos.Find(id);
        if (contacto == null)
        {
            return NotFound();
        }

        EditarContacto= contacto;
        return Page();
    }

    public IActionResult OnPost()
    {
        _context.Contactos.Update(EditarContacto);
        _context.SaveChanges();
        return RedirectToPage("Index");
    }
}