using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrelloClone.Data;
using TrelloClone.Models;

namespace TrelloClone.Controllers
{
    [Authorize]
    public class ColumnsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ColumnsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string CurruntUserId => User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value;

        private async Task<Board> GetOwnedBoardAsync(int boardId)
        {
            return await _context.Boards
                .Include(b => b.Columns)
                .FirstOrDefaultAsync(b => b.Id == boardId && b.UserId == CurruntUserId);
        }

        public async Task<IActionResult> Create(int boardId)
        {
            var board = await GetOwnedBoardAsync(boardId);
            if (board == null) return NotFound();

            ViewBag.BoardId = boardId;
            ViewBag.BoardName = board.Name;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int boardId, [Bind("Name")] Column column)
        {
            var board = await GetOwnedBoardAsync(boardId);
            if (board == null) return NotFound();

            if (ModelState.IsValid)
            {
                column.BoardId = boardId;
                column.Order = board.Columns.Count;
                _context.Add(column);
                await _context.SaveChangesAsync();
                return RedirectToAction("Details", "Boards", new { id = boardId });
            }

            ViewBag.BoardId = boardId;
            ViewBag.BoardName = board.Name;
            return View(column);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var column = await _context.Columns
                .Include(c => c.Board)
                .FirstOrDefaultAsync(c => c.Id == id && c.Board.UserId == CurruntUserId);

            if (column == null) return NotFound();

            int boardId = column.BoardId;
            _context.Columns.Remove(column);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Boards", new { id = boardId });
        }
    }
}
