using ForumMvc.Models;
using ForumMvc.Models.Repositories;
using ForumMvc.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ForumMvc.Controllers
{
    public class ForumController : BaseController
    {
        public IRepository<Forum> ForumRepository { get; }
        public IRepository<Theme> ThemeRepository { get; }
        public IRepository<Post> PostRepository { get; }

        public ForumController(IRepository<Forum> forumRepository, IRepository<Theme> themeRepository,
            IRepository<Post> postRepository, IRepository<Utilisateur> utilisateurRepository) : base(utilisateurRepository)
        {
            ForumRepository = forumRepository;
            ThemeRepository = themeRepository;
            PostRepository = postRepository;
        }

        // Les discussions du forum, la plus récemment active en premier.
        public IActionResult Details(int id)
        {
            var forum = ForumRepository.ListerSelonId(id);
            if (forum == null)
                return NotFound();

            var viewModel = new ForumDetailsViewModel
            {
                Forum = forum,
                Discussions = PostRepository.Lister()
                    .Where(p => p.Sujet && p.Forum == forum)
                    .OrderByDescending(p => p.DateDernierMessage)
                    .ToList()
            };
            return View(viewModel);
        }

        public IActionResult Create(int themeId)
        {
            if (!EstAdmin())
                return AccesRefuse();

            var viewModel = new ForumThemeViewModel
            {
                ThemeId = themeId,
                Themes = ListeThemes()
            };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ForumThemeViewModel viewModel)
        {
            if (!EstAdmin())
                return AccesRefuse();

            var theme = ThemeRepository.ListerSelonId(viewModel.ThemeId);
            if (theme == null)
                ModelState.AddModelError("ThemeId", "Choisissez un thème.");

            if (!ModelState.IsValid)
            {
                viewModel.Themes = ListeThemes();
                return View(viewModel);
            }

            var forum = new Forum
            {
                Titre = viewModel.Titre,
                Description = viewModel.Description,
                Theme = theme
            };
            ForumRepository.Ajouter(forum);
            return RedirectToAction("Details", new { id = forum.Id });
        }

        public IActionResult Edit(int id)
        {
            if (!EstAdmin())
                return AccesRefuse();

            var forum = ForumRepository.ListerSelonId(id);
            if (forum == null)
                return NotFound();

            var viewModel = new ForumThemeViewModel
            {
                Titre = forum.Titre,
                Description = forum.Description,
                ThemeId = forum.Theme.Id,
                Themes = ListeThemes()
            };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, ForumThemeViewModel viewModel)
        {
            if (!EstAdmin())
                return AccesRefuse();
            if (ForumRepository.ListerSelonId(id) == null)
                return NotFound();

            var theme = ThemeRepository.ListerSelonId(viewModel.ThemeId);
            if (theme == null)
                ModelState.AddModelError("ThemeId", "Choisissez un thème.");

            if (!ModelState.IsValid)
            {
                viewModel.Themes = ListeThemes();
                return View(viewModel);
            }

            var forum = new Forum
            {
                Titre = viewModel.Titre,
                Description = viewModel.Description,
                Theme = theme
            };
            ForumRepository.Modifier(id, forum);
            return RedirectToAction("Details", new { id });
        }

        public IActionResult Delete(int id)
        {
            if (!EstAdmin())
                return AccesRefuse();

            var forum = ForumRepository.ListerSelonId(id);
            if (forum == null)
                return NotFound();

            return View(forum);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, Forum _forum)
        {
            if (!EstAdmin())
                return AccesRefuse();

            var forum = ForumRepository.ListerSelonId(id);
            if (forum == null)
                return NotFound();

            // On supprime d'abord les discussions du forum.
            var sujets = PostRepository.Lister().Where(p => p.Sujet && p.Forum == forum).ToList();
            foreach (var sujet in sujets)
            {
                PostRepository.Supprimer(sujet.Id);
            }

            ForumRepository.Supprimer(id);
            return RedirectToAction("Details", "Theme", new { id = forum.Theme.Id });
        }

        // Prépare la liste déroulante des thèmes.
        private List<SelectListItem> ListeThemes()
        {
            return ThemeRepository.Lister()
                .Select(t => new SelectListItem
                {
                    Value = t.Id.ToString(),
                    Text = t.Titre
                }).ToList();
        }
    }
}
