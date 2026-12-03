
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Bai7_MovieEFCore.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;

[Authorize]//chỉ cho phép user đã đăng nhập mới được truy cập vào controller này
public class MovieController : Controller
{
    private readonly Bai7_MovieEFCoreContext _context;

    public MovieController(Bai7_MovieEFCoreContext context)
    {
        _context = context;
    }

    // GET: MOVIES
    [AllowAnonymous]//cho phép user chưa đăng nhập vẫn có thể truy cập vào action này
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Movie.Include(m => m.Genre).ToListAsync());
    }

    // GET: MOVIES/Details/5
    [Authorize(Roles = "Admin")]//chỉ cho phép user có role là Admin mới được truy cập vào action này
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movie = await _context.Movie
            .Include(m => m.Genre)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null)
        {
            return NotFound();
        }

        return View(movie);
    }

    // GET: MOVIES/Create
    [Authorize(Roles = "Admin")]//chỉ cho phép user có role là Admin mới được truy cập vào action này
    public IActionResult Create()
    {
        LoadGenres();
        return View();
    }

    // POST: MOVIES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]//chỉ cho phép user có role là Admin mới được truy cập vào action này
    public async Task<IActionResult> Create([Bind("Id,Title,ReleaseDate,GenreId,Genre")] Movie movie)
    {
        if (ModelState.IsValid)
        {
            _context.Add(movie);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(movie);
    }

    // GET: MOVIES/Edit/5
    [Authorize(Roles = "Admin")]//chỉ cho phép user có role là Admin mới được truy cập vào action này
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movie = await _context.Movie.FindAsync(id);
        if (movie == null)
        {
            return NotFound();
        }
        return View(movie);
    }

    // POST: MOVIES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]//chỉ cho phép user có role là Admin mới được truy cập vào action này
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Title,ReleaseDate,GenreId,Genre")] Movie movie)
    {
        if (id != movie.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(movie);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MovieExists(movie.Id))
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
        return View(movie);
    }

    // GET: MOVIES/Delete/5
    [Authorize(Roles = "Admin")]//chỉ cho phép user có role là Admin mới được truy cập vào action này
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movie = await _context.Movie
            .FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null)
        {
            return NotFound();
        }

        return View(movie);
    }

    // POST: MOVIES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]//chỉ cho phép user có role là Admin mới được truy cập vào action này
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var movie = await _context.Movie.FindAsync(id);
        if (movie != null)
        {
            _context.Movie.Remove(movie);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool MovieExists(int? id)
    {
        return _context.Movie.Any(e => e.Id == id);
    }
    private async Task LoadGenres(int? selectedId=null)
    {
        var genre=await _context.Genre.ToListAsync();
        ViewBag.Genres = new SelectList(genre, "Id", "Name", selectedId);
        
    }
}
