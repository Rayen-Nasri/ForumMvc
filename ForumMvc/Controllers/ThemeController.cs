using ForumMvc.Models;
using ForumMvc.Models.Repositories;
using ForumMvc.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ForumMvc.Controllers
{
    public class ThemeController : BaseController
    {
        public IRepository<Theme> ThemeRepository { get; }
        public IRepository<Forum> ForumRepository { get; }
        public IRepository<Post> PostRepository { get; }

        public ThemeController(IRepository<Theme> themeRepository, IRepository<Forum> forumRepository,
            IRepository<Post> postRepository, IRepository<Utilisateur> utilisateurRepository) : base(utilisateurRepository)
        {
            ThemeRepository = themeRepository;
            ForumRepository = forumRepository;
            PostRepository = postRepository;
        }

        // Les discussions du thème, la plus récemment active en premier.
        public IActionResult Details(int id)
        {
            var theme = ThemeRepository.ListerSelonId(id);
            if (theme == null)
                return NotFound();

            var viewModel = new ThemeDetailsViewModel
            {
                Theme = theme,
                Forums = ForumRepository.Lister().Where(f => f.Theme == theme).ToList(),
                Discussions = PostRepository.Lister()
                    .Where(p => p.Sujet && p.Forum.Theme == theme)
                    .OrderByDescending(p => p.DateDernierMessage)
                    .ToList()
            };
            return View(viewModel);
        }

        public IActionResult Create()
        {
            if (!EstAdmin())
                return AccesRefuse();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Theme theme)
        {
            if (!EstAdmin())
                return AccesRefuse();
            if (!ModelState.IsValid)
                return View(theme);

            ThemeRepository.Ajouter(theme);
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Edit(int id)
        {
            if (!EstAdmin())
                return AccesRefuse();

            var theme = ThemeRepository.ListerSelonId(id);
            if (theme == null)
                return NotFound();

            return View(theme);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Theme theme)
        {
            if (!EstAdmin())
                return AccesRefuse();
            if (ThemeRepository.ListerSelonId(id) == null)
                return NotFound();
            if (!ModelState.IsValid)
                return View(theme);

            ThemeRepository.Modifier(id, theme);
            return RedirectToAction("Details", new { id });
        }

        public IActionResult Delete(int id)
        {
            if (!EstAdmin())
                return AccesRefuse();

            var theme = ThemeRepository.ListerSelonId(id);
            if (theme == null)
                return NotFound();

            return View(theme);
        }

        // Le paramètre theme ne sert qu'à distinguer cette méthode de Delete(int id).
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, Theme theme)
        {
            if (!EstAdmin())
                return AccesRefuse();
            if (ThemeRepository.ListerSelonId(id) == null)
                return NotFound();

            // On supprime d'abord les discussions du thème, puis ses forums, puis le thème.
            var sujets = PostRepository.Lister().Where(p => p.Sujet && p.Forum.Theme.Id == id).ToList();
            foreach (var sujet in sujets)
            {
                PostRepository.Supprimer(sujet.Id);
            }

            var forums = ForumRepository.Lister().Where(f => f.Theme.Id == id).ToList();
            foreach (var forum in forums)
            {
                ForumRepository.Supprimer(forum.Id);
            }

            ThemeRepository.Supprimer(id);
            return RedirectToAction("Index", "Home");
        }
    }
}
