using InventoryManagement.Data;
using InventoryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Controllers
{
    public class ExportSlipsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ExportSlipsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: ExportSlips
        public async Task<IActionResult> Index()
        {
            return View(await _context.PhiếuXuất.ToListAsync());
        }

        // GET: ExportSlips/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var exportSlip = await _context.PhiếuXuất
                .Include(e => e.ChiTiếtPhiếuXuất)
                .ThenInclude(d => d.ThiếtBị)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (exportSlip == null)
            {
                return NotFound();
            }

            return View(exportSlip);
        }

        // GET: ExportSlips/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ExportSlips/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,NgàyXuất,TênKháchHàng,GhiChú")] ExportSlip exportSlip)
        {
            if (ModelState.IsValid)
            {
                _context.Add(exportSlip);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(exportSlip);
        }

        // GET: ExportSlips/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var exportSlip = await _context.PhiếuXuất.FindAsync(id);
            if (exportSlip == null)
            {
                return NotFound();
            }
            return View(exportSlip);
        }

        // POST: ExportSlips/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,NgàyXuất,TênKháchHàng,GhiChú")] ExportSlip exportSlip)
        {
            if (id != exportSlip.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(exportSlip);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ExportSlipExists(exportSlip.Id))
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
            return View(exportSlip);
        }

        // GET: ExportSlips/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var exportSlip = await _context.PhiếuXuất
                .FirstOrDefaultAsync(m => m.Id == id);
            if (exportSlip == null)
            {
                return NotFound();
            }

            return View(exportSlip);
        }

        // POST: ExportSlips/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var exportSlip = await _context.PhiếuXuất.FindAsync(id);
            if (exportSlip != null)
            {
                _context.PhiếuXuất.Remove(exportSlip);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ExportSlipExists(int id)
        {
            return _context.PhiếuXuất.Any(e => e.Id == id);
        }
    }
}