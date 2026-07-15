using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrelloClone.Data;
using TrelloClone.Models;

namespace TrelloClone.Controllers
{
    [Authorize]
    public class BoardsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BoardsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string CurruntUserId => User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value;

        public async Task<IActionResult> Index()
        {
            var boards = await _context.Boards.Where(b => b.UserId == CurruntUserId).ToListAsync();
            return View(boards);
        }

        public async Task<IActionResult> Details(int id)
        {
            var board = await _context.Boards
                .Include(b => b.Columns.OrderBy(c => c.Order))
                .ThenInclude(c => c.Cards)
                .FirstOrDefaultAsync(b => b.Id == id && b.UserId == CurruntUserId);

            if (board == null) return NotFound();
            return View(board);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name")] Board board)
        {
            if (ModelState.IsValid)
            {
                board.UserId = CurruntUserId;
                _context.Add(board);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(board);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var board = await _context.Boards.FirstOrDefaultAsync(b => b.Id == id && b.UserId == CurruntUserId);

            if (board == null) return NotFound();

            return View(board);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] Board board)
        {
            if (id != board.Id) return NotFound();

            var existingBoard = await _context.Boards.FirstOrDefaultAsync(b => b.Id == id && b.UserId == CurruntUserId);

            if (existingBoard == null) return NotFound();

            if (ModelState.IsValid)
            {
                existingBoard.Name = board.Name;
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(board);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var board = await _context.Boards.FirstOrDefaultAsync(b => b.Id == id && b.UserId == CurruntUserId);

            if (board == null) return NotFound();

            return View(board);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var board = _context.Boards.FirstOrDefault(b => b.Id == id && b.UserId == CurruntUserId);

            if (board != null)
            {
                _context.Boards.Remove(board);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
