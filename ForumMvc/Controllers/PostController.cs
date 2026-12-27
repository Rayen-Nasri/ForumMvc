using ForumMvc.Models;
using ForumMvc.Models.Repositories;
using ForumMvc.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ForumMvc.Controllers
{
    public class PostController : BaseController
    {
        public IRepository<Post> PostRepository { get; }
        public IRepository<Forum> ForumRepository { get; }

        public PostController(IRepository<Post> postRepository, IRepository<Forum> forumRepository,
            IRepository<Utilisateur> utilisateurRepository) : base(utilisateurRepository)
        {
            PostRepository = postRepository;
            ForumRepository = forumRepository;
        }

        // Une discussion : le sujet et ses réponses.
        public IActionResult Details(int id)
        {
            var sujet = PostRepository.ListerSelonId(id);
            if (sujet == null || !sujet.Sujet)
                return NotFound();

            return View(sujet);
        }

        // Les discussions qui contiennent tous les mots saisis.
        public IActionResult Rechercher(string motsCles)
        {
            ViewBag.MotsCles = motsCles;
            var resultats = new List<Post>();

            if (!string.IsNullOrWhiteSpace(motsCles))
            {
                var mots = motsCles.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                resultats = PostRepository.Lister()
                    .Where(p => p.Sujet && mots.All(mot => p.Contient(mot)))
                    .OrderByDescending(p => p.DateDernierMessage)
                    .ToList();
            }
            return View(resultats);
        }

        public IActionResult Create(int forumId)
        {
            if (Moi == null)
                return AllerConnexion();
            if (ForumRepository.ListerSelonId(forumId) == null)
                return NotFound();

            return View(new PostViewModel { ForumId = forumId, Sujet = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(PostViewModel viewModel)
        {
            if (Moi == null)
                return AllerConnexion();

            var forum = ForumRepository.ListerSelonId(viewModel.ForumId);
            if (forum == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(viewModel.Titre))
                ModelState.AddModelError("Titre", "Donnez un titre à la discussion.");
            if (!ModelState.IsValid)
                return View(viewModel);

            var sujet = new Post
            {
                Titre = viewModel.Titre,
                Message = viewModel.Message,
                MotsCles = viewModel.MotsCles,
                Forum = forum,
                Auteur = Moi
            };
            PostRepository.Ajouter(sujet);
            return RedirectToAction("Details", new { id = sujet.Id });
        }

        // id est l'identifiant du sujet auquel on répond.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Repondre(int id, string message)
        {
            if (Moi == null)
                return AllerConnexion();

            var sujet = PostRepository.ListerSelonId(id);
            if (sujet == null || !sujet.Sujet)
                return NotFound();

            if (!string.IsNullOrWhiteSpace(message))
            {
                var reponse = new Post
                {
                    Message = message,
                    Fil = sujet,
                    Forum = sujet.Forum,
                    Auteur = Moi
                };
                PostRepository.Ajouter(reponse);
            }
            return RedirectToAction("Details", new { id });
        }

        public IActionResult Edit(int id)
        {
            var post = PostRepository.ListerSelonId(id);
            if (post == null)
                return NotFound();
            if (Moi == null || !Moi.PeutModifier(post))
                return AccesRefuse();

            var viewModel = new PostViewModel
            {
                Sujet = post.Sujet,
                Titre = post.Titre,
                Message = post.Message,
                MotsCles = post.MotsCles
            };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, PostViewModel viewModel)
        {
            var post = PostRepository.ListerSelonId(id);
            if (post == null)
                return NotFound();
            if (Moi == null || !Moi.PeutModifier(post))
                return AccesRefuse();

            if (post.Sujet && string.IsNullOrWhiteSpace(viewModel.Titre))
                ModelState.AddModelError("Titre", "Donnez un titre à la discussion.");
            if (!ModelState.IsValid)
                return View(viewModel);

            var modification = new Post
            {
                Titre = viewModel.Titre,
                Message = viewModel.Message,
                MotsCles = viewModel.MotsCles
            };
            PostRepository.Modifier(id, modification);
            return AllerDiscussion(post);
        }

        public IActionResult Delete(int id)
        {
            var post = PostRepository.ListerSelonId(id);
            if (post == null)
                return NotFound();
            if (Moi == null || !Moi.PeutModifier(post))
                return AccesRefuse();

            return View(post);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, Post _post)
        {
            var post = PostRepository.ListerSelonId(id);
            if (post == null)
                return NotFound();
            if (Moi == null || !Moi.PeutModifier(post))
                return AccesRefuse();

            PostRepository.Supprimer(id);

            if (post.Sujet)
                return RedirectToAction("Details", "Forum", new { id = post.Forum.Id });
            return AllerDiscussion(post);
        }

        // Affiche la discussion qui contient ce message.
        private IActionResult AllerDiscussion(Post post)
        {
            if (post.Sujet)
                return RedirectToAction("Details", new { id = post.Id });
            return RedirectToAction("Details", new { id = post.Fil.Id });
        }
    }
}
