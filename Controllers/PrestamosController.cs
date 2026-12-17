using Biblioteca.Models;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Controllers;

public class PrestamosController : Controller
{
    // Almacenamiento en memoria (se califica la interfaz, no el almacenamiento)
    private static readonly List<Prestamo> prestamos = new()
    {
        new Prestamo { CodigoLector="123456", NombreLector="Ana Rojas", TipoLector="Estudiante",
            TituloLibro="Cálculo I", CodigoEjemplar="LIB-0042",
            FechaPrestamo=DateTime.Today.AddDays(-10), FechaDevolucion=DateTime.Today.AddDays(-3) },
        new Prestamo { CodigoLector="654321", NombreLector="Luis Pérez", TipoLector="Docente",
            TituloLibro="Ingeniería de Software", CodigoEjemplar="ING-0007",
            FechaPrestamo=DateTime.Today, FechaDevolucion=DateTime.Today.AddDays(15) }
    };

    public IActionResult Index(string? buscar)
    {
        var lista = prestamos.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(buscar))
            lista = lista.Where(p => p.TituloLibro.Contains(buscar.Trim(), StringComparison.OrdinalIgnoreCase));

        var resultado = lista.OrderBy(p => p.FechaDevolucion).ToList();
        ViewBag.Buscar = buscar;
        ViewBag.Vencidos = resultado.Count(p => p.Vencido);
        return View(resultado);
    }

    [HttpGet]
    public IActionResult Crear()
    {
        return View(new Prestamo());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Crear(Prestamo p)
    {
        if (!ModelState.IsValid)
            return View(p); // vuelve al formulario sin perder lo escrito

        prestamos.Add(p);
        TempData["Mensaje"] = $"Préstamo registrado: {p.TituloLibro} para {p.NombreLector}.";
        return RedirectToAction(nameof(Index));
    }
}
