using ForumMvc.Models;
using ForumMvc.Models.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ForumMvc.Controllers
{
    public class SuiviMessageController : BaseController
    {
        public IRepository<Post> PostRepository { get; }

        public SuiviMessageController(IRepository<Post> postRepository,
            IRepository<Utilisateur> utilisateurRepository) : base(utilisateurRepository)
        {
            PostRepository = postRepository;
        }

        // Les messages des autres que je n'ai pas encore lus.
        public IActionResult Index()
        {
            if (Moi == null)
                return AllerConnexion();

            return View(ListerMessagesNonLus());
        }

        public IActionResult Archives()
        {
            if (Moi == null)
                return AllerConnexion();

            var archives = PostRepository.Lister()
                .Where(p => p.Suivis.Any(s => s.Utilisateur == Moi && s.Archive))
                .OrderByDescending(p => p.DateCreation)
                .ToList();
            return View(archives);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Marquer(int id)
        {
            if (Moi == null)
                return AllerConnexion();

            var post = PostRepository.ListerSelonId(id);
            if (post == null)
                return NotFound();

            MarquerMessage(post);
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MarquerTous()
        {
            if (Moi == null)
                return AllerConnexion();

            foreach (var post in ListerMessagesNonLus())
            {
                MarquerMessage(post);
            }
            return RedirectToAction("Index");
        }

        private List<Post> ListerMessagesNonLus()
        {
            return PostRepository.Lister()
                .Where(p => p.Auteur != Moi && !p.EstLuPar(Moi))
                .OrderByDescending(p => p.DateCreation)
                .ToList();
        }

        // Un message lu est archivé automatiquement.
        private void MarquerMessage(Post post)
        {
            if (!post.EstLuPar(Moi))
            {
                post.Suivis.Add(new SuiviMessage { Utilisateur = Moi, Lu = true, Archive = true });
            }
        }
    }
}
