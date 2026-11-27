using BoardGamesApp.Interfaces;
using BoardGamesApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace BoardGamesApp.Controllers
{
    public class BoardGamesController : Controller
    {
        private readonly IBoardGameRepository _repository;

        public BoardGamesController(IBoardGameRepository repository)
        {
            _repository = repository;
        }

        public async Task<IActionResult> Index()
        {
            var games = await _repository.GetAllAsync();
            return View(games);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var game = await _repository.GetByIdAsync(id.Value);
            if (game == null)
            {
                return NotFound();
            }

            return View(game);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Id,Title,Mechanic,ReleaseYear,Rating,Description")] BoardGame game)
        {
            if (ModelState.IsValid)
            {
                await _repository.AddAsync(game);
                return RedirectToAction(nameof(Index));
            }

            return View(game);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var game = await _repository.GetByIdAsync(id.Value);
            if (game == null)
            {
                return NotFound();
            }

            return View(game);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int? id,
            [Bind("Id,Title,Mechanic,ReleaseYear,Rating,Description,PublisherId")] BoardGame game)
        {
            if (id != game.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                if (!await _repository.ExistsAsync(game.Id))
                {
                    return NotFound();
                }

                await _repository.UpdateAsync(game);
                return RedirectToAction(nameof(Index));
            }

            return View(game);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var game = await _repository.GetByIdAsync(id.Value);
            if (game == null)
            {
                return NotFound();
            }

            return View(game);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            await _repository.DeleteAsync(id.Value);
            return RedirectToAction(nameof(Index));
        }
    }
}