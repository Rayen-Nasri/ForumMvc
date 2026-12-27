using ForumMvc.Models;
using ForumMvc.Models.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ForumMvc.Controllers
{
    public class AbonnementController : BaseController
    {
        public IRepository<Post> PostRepository { get; }

        public AbonnementController(IRepository<Post> postRepository,
            IRepository<Utilisateur> utilisateurRepository) : base(utilisateurRepository)
        {
            PostRepository = postRepository;
        }

        // Les discussions que je suis.
        public IActionResult Index()
        {
            if (Moi == null)
                return AllerConnexion();

            var discussions = PostRepository.Lister()
                .Where(p => p.Abonnes.Contains(Moi))
                .OrderByDescending(p => p.DateDernierMessage)
                .ToList();
            return View(discussions);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Abonner(int id)
        {
            if (Moi == null)
                return AllerConnexion();

            var sujet = PostRepository.ListerSelonId(id);
            if (sujet == null || !sujet.Sujet)
                return NotFound();

            if (!sujet.Abonnes.Contains(Moi))
            {
                sujet.Abonnes.Add(Moi);
            }
            return RedirectToAction("Details", "Post", new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Desabonner(int id)
        {
            if (Moi == null)
                return AllerConnexion();

            var sujet = PostRepository.ListerSelonId(id);
            if (sujet == null)
                return NotFound();

            sujet.Abonnes.Remove(Moi);
            return RedirectToAction("Details", "Post", new { id });
        }
    }
}
