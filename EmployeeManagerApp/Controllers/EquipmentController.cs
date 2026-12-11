using EmployeeManagerApp.Data;
using EmployeeManagerApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagerApp.Controllers;

public class EquipmentController(ApplicationDBContext context) : Controller
{
    private readonly ApplicationDBContext _context = context;

    // GET: Equipment
    public async Task<IActionResult> Index()
    {
        var items = await _context.Equipments
            .AsNoTracking()
            .OrderBy(e => e.ItemName)
            .ToListAsync();

        return View(items);
    }

    // GET: Equipment/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Equipment/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ItemName,Category,Price")] Equipment equipment)
    {
        if (!ModelState.IsValid)
        {
            return View(equipment);
        }

        _context.Equipments.Add(equipment);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"\"{equipment.ItemName}\" was added.";
        return RedirectToAction(nameof(Index));
    }

    // GET: Equipment/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var equipment = await _context.Equipments.FindAsync(id.Value);
        if (equipment is null)
        {
            return NotFound();
        }

        return View(equipment);
    }

    // POST: Equipment/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,ItemName,Category,Price")] Equipment equipment)
    {
        if (id != equipment.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(equipment);
        }

        try
        {
            _context.Equipments.Update(equipment);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await EquipmentExistsAsync(equipment.Id))
            {
                return NotFound();
            }

            throw;
        }

        TempData["SuccessMessage"] = $"\"{equipment.ItemName}\" was updated.";
        return RedirectToAction(nameof(Index));
    }

    // GET: Equipment/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var equipment = await _context.Equipments
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id.Value);

        if (equipment is null)
        {
            return NotFound();
        }

        return View(equipment);
    }

    // POST: Equipment/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var equipment = await _context.Equipments.FindAsync(id);
        if (equipment is null)
        {
            return NotFound();
        }

        _context.Equipments.Remove(equipment);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"\"{equipment.ItemName}\" was deleted.";
        return RedirectToAction(nameof(Index));
    }

    private Task<bool> EquipmentExistsAsync(int id) =>
        _context.Equipments.AnyAsync(e => e.Id == id);
}