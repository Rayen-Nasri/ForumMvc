using System.Diagnostics;
using ForumMvc.Models;
using ForumMvc.Models.Repositories;
using ForumMvc.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ForumMvc.Controllers
{
    public class HomeController : BaseController
    {
        public IRepository<Theme> ThemeRepository { get; }
        public IRepository<Forum> ForumRepository { get; }

        public HomeController(IRepository<Theme> themeRepository, IRepository<Forum> forumRepository,
            IRepository<Utilisateur> utilisateurRepository) : base(utilisateurRepository)
        {
            ThemeRepository = themeRepository;
            ForumRepository = forumRepository;
        }

        // Page d'accueil : tous les thèmes et leurs forums.
        public IActionResult Index()
        {
            var viewModel = new AccueilViewModel
            {
                Themes = ThemeRepository.Lister(),
                Forums = ForumRepository.Lister()
            };
            return View(viewModel);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
