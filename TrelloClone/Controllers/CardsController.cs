using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrelloClone.Data;
using TrelloClone.Models;

namespace TrelloClone.Controllers
{
    [Authorize]
    public class CardsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CardsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string CurruntUserId => User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value;

        private async Task<Column> GetOwnedColumnAsync(int columnId)
        {
            return await _context.Columns
                .Include(c => c.Board)
                .Include(c => c.Cards)
                .FirstOrDefaultAsync(c => c.Id == columnId && c.Board.UserId == CurruntUserId);
        }

        private async Task<Card> GetOwnedCardAsync(int cardId)
        {
            return await _context.Cards
                .Include(c => c.Column)
                .ThenInclude(col => col.Board)
                .FirstOrDefaultAsync(c => c.Id == cardId && c.Column.Board.UserId == CurruntUserId);
        }

        public async Task<IActionResult> Create(int columnId)
        {
            var column = await GetOwnedColumnAsync(columnId);
            if (column == null) return NotFound();

            ViewBag.ColumnId = columnId;
            ViewBag.ColumnName = column.Name;
            ViewBag.BoardId = column.BoardId;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int columnId, [Bind("Title,Desciption")] Card card)
        {
            var column = await GetOwnedColumnAsync(columnId);
            if (column == null) return NotFound();

            if (ModelState.IsValid)
            {
                card.ColumnId = columnId;
                card.Order = column.Cards.Count;
                _context.Add(card);
                await _context.SaveChangesAsync();
                return RedirectToAction("Details", "Boards", new { id = column.BoardId });
            }

            ViewBag.ColumnId = columnId;
            ViewBag.ColumnName = column.Name;
            ViewBag.BoardId = column.BoardId;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Move(int cardId, int targetColumnId)
        {
            var card = await GetOwnedCardAsync(cardId);
            if (card == null) return NotFound();

            var targetColumn = await GetOwnedColumnAsync(targetColumnId);
            if (targetColumn == null) return NotFound();

            card.ColumnId = targetColumnId;
            card.Order = targetColumn.Cards.Count;
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Boards", new { id = targetColumn.BoardId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {

            var card = await GetOwnedCardAsync(id);
            if (card == null) return NotFound();

            int boardId = card.Column.BoardId;
            _context.Cards.Remove(card);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Boards", new { id = boardId });
        }
    }
}
