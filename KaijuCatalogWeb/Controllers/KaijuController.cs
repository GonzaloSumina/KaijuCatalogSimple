using KaijuCatalogWeb.Domain;
using KaijuCatalogWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace KaijuCatalogWeb.Controllers;

public class KaijuController : Controller
{
    private readonly KaijuService _kaijuService;

    public KaijuController(KaijuService kaijuService)
    {
        _kaijuService = kaijuService;
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Kaiju(1, "Nuevo Kaiju", 1, 1, "Bajo"));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(
        int id,
        string name,
        double height,
        double weight,
        string threatLevel)
    {
        try
        {
            var kaiju = new Kaiju(
                id, name, height, weight, threatLevel);

            _kaijuService.Register(kaiju);

            return RedirectToAction("Index", "Home");
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }

        return View(new Kaiju(1, "Nuevo Kaiju", 1, 1, "Bajo"));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var kaiju = _kaijuService.FindById(id);

        if (kaiju is null)
            return NotFound();

        return View(kaiju);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(
        int id,
        string name,
        double height,
        double weight,
        string threatLevel)
    {
        try
        {
            _kaijuService.Update(
                id, name, height, weight, threatLevel);

            return RedirectToAction("Index", "Home");
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }

        var kaiju = new Kaiju(
            id,
            string.IsNullOrWhiteSpace(name) ? "Inválido" : name,
            height > 0 ? height : 1,
            weight > 0 ? weight : 1,
            string.IsNullOrWhiteSpace(threatLevel) ? "Bajo" : threatLevel);

        return View(kaiju);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        try
        {
            _kaijuService.Delete(id);
            return RedirectToAction("Index", "Home");
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }
}