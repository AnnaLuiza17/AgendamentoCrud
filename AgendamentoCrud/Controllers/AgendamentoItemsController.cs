using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AgendamentoCrud.Models;
using AgendamentoCrud.Data;

namespace AgendamentoCrud.Controllers
{
    public class AgendamentoItemsController : Controller
    {
        private readonly AppDbContext _context;

        public AgendamentoItemsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: AgendamentoItems
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.AgendamentoItens.Include(a => a.Agendamento).Include(a => a.Servico);
            return View(await appDbContext.ToListAsync());
        }

        // GET: AgendamentoItems/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var agendamentoItem = await _context.AgendamentoItens
                .Include(a => a.Agendamento)
                .Include(a => a.Servico)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (agendamentoItem == null)
            {
                return NotFound();
            }

            return View(agendamentoItem);
        }

        // GET: AgendamentoItems/Create
        public IActionResult Create()
        {
            ViewData["AgendamentoId"] = new SelectList(_context.Agendamentos, "Id", "Id");
            ViewData["ServicoId"] = new SelectList(_context.Servicos, "Id", "Id");
            return View();
        }

        // POST: AgendamentoItems/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,AgendamentoId,ServicoId")] AgendamentoItem agendamentoItem)
        {
            if (ModelState.IsValid)
            {
                _context.Add(agendamentoItem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["AgendamentoId"] = new SelectList(_context.Agendamentos, "Id", "Id", agendamentoItem.AgendamentoId);
            ViewData["ServicoId"] = new SelectList(_context.Servicos, "Id", "Id", agendamentoItem.ServicoId);
            return View(agendamentoItem);
        }

        // GET: AgendamentoItems/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var agendamentoItem = await _context.AgendamentoItens.FindAsync(id);
            if (agendamentoItem == null)
            {
                return NotFound();
            }
            ViewData["AgendamentoId"] = new SelectList(_context.Agendamentos, "Id", "Id", agendamentoItem.AgendamentoId);
            ViewData["ServicoId"] = new SelectList(_context.Servicos, "Id", "Id", agendamentoItem.ServicoId);
            return View(agendamentoItem);
        }

        // POST: AgendamentoItems/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,AgendamentoId,ServicoId")] AgendamentoItem agendamentoItem)
        {
            if (id != agendamentoItem.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(agendamentoItem);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AgendamentoItemExists(agendamentoItem.Id))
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
            ViewData["AgendamentoId"] = new SelectList(_context.Agendamentos, "Id", "Id", agendamentoItem.AgendamentoId);
            ViewData["ServicoId"] = new SelectList(_context.Servicos, "Id", "Id", agendamentoItem.ServicoId);
            return View(agendamentoItem);
        }

        // GET: AgendamentoItems/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var agendamentoItem = await _context.AgendamentoItens
                .Include(a => a.Agendamento)
                .Include(a => a.Servico)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (agendamentoItem == null)
            {
                return NotFound();
            }

            return View(agendamentoItem);
        }

        // POST: AgendamentoItems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var agendamentoItem = await _context.AgendamentoItens.FindAsync(id);
            if (agendamentoItem != null)
            {
                _context.AgendamentoItens.Remove(agendamentoItem);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AgendamentoItemExists(int id)
        {
            return _context.AgendamentoItens.Any(e => e.Id == id);
        }
    }
}
