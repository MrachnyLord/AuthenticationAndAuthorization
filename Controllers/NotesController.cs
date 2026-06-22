using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using static AuthenticationAndAuthorization.Models.Storage;

namespace AuthenticationAndAuthorization.Controllers
{
    [Authorize]
    public class NotesController : Controller
    {
        public IActionResult Index()
        {
            string userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int currentUserId = int.Parse(userIdString);

            var userNotes = new List<Note>();

            foreach (var note in InMemoryDb.Notes)
            {
                if (note.UserId == currentUserId)
                {
                    userNotes.Add(note);
                }
            }

            return View(userNotes);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(string text)
        {
            string userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int currentUserId = int.Parse(userIdString);

            int newId = 1;
            if (InMemoryDb.Notes.Count > 0)
            {
                newId = InMemoryDb.Notes.Max(n => n.Id) + 1;
            }

            var newNote = new Note
            {
                Id = newId,
                UserId = currentUserId,
                Text = text
            };

            InMemoryDb.Notes.Add(newNote);

            return RedirectToAction("Index");
        }
    }
}
