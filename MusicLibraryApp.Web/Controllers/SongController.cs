using Microsoft.AspNetCore.Mvc;
using MusicLibraryApp.Application.Interfaces;
using MusicLibraryApp.Domain.Entities;

namespace MusicLibraryApp.Web.Controllers
{
    public class SongController : Controller
    {
        private readonly ISongRepository _songRepository;

        public SongController(ISongRepository songRepository)
        {
            _songRepository = songRepository;
        }

        
        public async Task<IActionResult> Index(string searchTerm, string sortBy)
        {
             
            ViewBag.CurrentSearch = searchTerm;
            ViewBag.CurrentSort = sortBy;

            var songs = await _songRepository.GetAllAsync(searchTerm, sortBy);
            return View(songs);
        }

        
        public IActionResult Create()
        {
            return View();
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Song song)
        {
            if (ModelState.IsValid)
            {
                await _songRepository.AddAsync(song);
                return RedirectToAction(nameof(Index));
            }
            return View(song);
        }

       
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _songRepository.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        
        public async Task<IActionResult> Edit(int id)
        {
            var song = await _songRepository.GetByIdAsync(id);
            if (song == null)
            {
                return NotFound();
            }
            return View(song);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Song song)
        {
            if (id != song.Id)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                await _songRepository.UpdateAsync(song);
                return RedirectToAction(nameof(Index));
            }
            return View(song);
        }
    }
}