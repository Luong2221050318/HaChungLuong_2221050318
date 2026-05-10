using InventoryManagement.Data;
using InventoryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Controllers
{
    public class ImportSlipsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ImportSlipsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: ImportSlips
        public async Task<IActionResult> Index()
        {
            var importSlips = _context.PhiếuNhập.Include(i => i.NhàCungCấp);
            return View(await importSlips.ToListAsync());
        }

        // GET: ImportSlips/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var importSlip = await _context.PhiếuNhập
                .Include(i => i.NhàCungCấp)
                .Include(i => i.ChiTiếtPhiếuNhập)
                .ThenInclude(d => d.ThiếtBị)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (importSlip == null)
            {
                return NotFound();
            }

            return View(importSlip);
        }

        // GET: ImportSlips/Create
        public IActionResult Create()
        {
            ViewData["NhàCungCấpId"] = new SelectList(_context.NhàCungCấp, "Id", "Tên");
            return View();
        }

        // POST: ImportSlips/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,NgàyNhập,NhàCungCấpId,GhiChú")] ImportSlip importSlip)
        {
            if (ModelState.IsValid)
            {
                _context.Add(importSlip);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["SupplierId"] = new SelectList(_context.NhàCungCấp, "Id", "Tên", importSlip.NhàCungCấpId);
            return View(importSlip);
        }

        // GET: ImportSlips/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var importSlip = await _context.PhiếuNhập.FindAsync(id);
            if (importSlip == null)
            {
                return NotFound();
            }
            ViewData["NhàCungCấpId"] = new SelectList(_context.NhàCungCấp, "Id", "Tên", importSlip.NhàCungCấpId);
            return View(importSlip);
        }

        // POST: ImportSlips/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,NgàyNhập,NhàCungCấpId,GhiChú")] ImportSlip importSlip)
        {
            if (id != importSlip.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(importSlip);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ImportSlipExists(importSlip.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["SupplierId"] = new SelectList(_context.NhàCungCấp, "Id", "Tên", importSlip.NhàCungCấpId);
            return View(importSlip);
        }

        // GET: ImportSlips/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var importSlip = await _context.PhiếuNhập
                .Include(i => i.NhàCungCấp)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (importSlip == null)
            {
                return NotFound();
            }

            return View(importSlip);
        }

        // POST: ImportSlips/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var importSlip = await _context.PhiếuNhập.FindAsync(id);
            if (importSlip != null)
            {
                _context.PhiếuNhập.Remove(importSlip);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ImportSlipExists(int id)
        {
            return _context.PhiếuNhập.Any(e => e.Id == id);
        }
    }
}