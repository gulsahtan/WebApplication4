
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication4.Models;

public class KitapController : Controller
{
    private readonly AppDbContext _context;

    public KitapController(AppDbContext context)
    {
        _context = context;
    }

    // GET: KITAPS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Kitaplar.Include(k => k.Kategori).ToListAsync());
    }

    // GET: KITAPS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var kitap = await _context.Kitaplar.
            Include(k => k.Kategori)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (kitap == null)
        {
            return NotFound();
        }

        return View(kitap);
    }

    // GET: KITAPS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: KITAPS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,KitapAdi,KategoriId,Kategori")] Kitap kitap)
    {
        if (ModelState.IsValid)
        {
            _context.Add(kitap);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(kitap);
    }

    // GET: KITAPS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var kitap = await _context.Kitaplar.FindAsync(id);
        if (kitap == null)
        {
            return NotFound();
        }
        return View(kitap);
    }

    // POST: KITAPS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,KitapAdi,KategoriId,Kategori")] Kitap kitap)
    {
        if (id != kitap.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(kitap);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!KitapExists(kitap.Id))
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
        return View(kitap);
    }

    // GET: KITAPS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var kitap = await _context.Kitaplar
            .FirstOrDefaultAsync(m => m.Id == id);
        if (kitap == null)
        {
            return NotFound();
        }

        return View(kitap);
    }

    // POST: KITAPS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var kitap = await _context.Kitaplar.FindAsync(id);
        if (kitap != null)
        {
            _context.Kitaplar.Remove(kitap);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool KitapExists(int? id)
    {
        return _context.Kitaplar.Any(e => e.Id == id);
    }
}
