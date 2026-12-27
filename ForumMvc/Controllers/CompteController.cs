using ForumMvc.Models;
using ForumMvc.Models.Repositories;
using ForumMvc.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ForumMvc.Controllers
{
    public class CompteController : BaseController
    {
        public IWebHostEnvironment Environnement { get; }

        public CompteController(IRepository<Utilisateur> utilisateurRepository,
            IWebHostEnvironment environnement) : base(utilisateurRepository)
        {
            Environnement = environnement;
        }

        public IActionResult Inscription()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Inscription(InscriptionViewModel viewModel)
        {
            if (ChercherParPseudonyme(viewModel.Pseudonyme) != null)
                ModelState.AddModelError("Pseudonyme", "Ce pseudonyme est déjà pris.");
            if (!ModelState.IsValid)
                return View(viewModel);

            // Valide reste à false : un modérateur doit accepter l'inscription.
            var utilisateur = new Utilisateur
            {
                Pseudonyme = viewModel.Pseudonyme,
                Email = viewModel.Email
            };
            utilisateur.ChangerMotDePasse(viewModel.MotDePasse);
            UtilisateurRepository.Ajouter(utilisateur);

            TempData["Message"] = "Inscription enregistrée. Un modérateur doit la valider avant votre première connexion.";
            return RedirectToAction("Connexion");
        }

        public IActionResult Connexion()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Connexion(ConnexionViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return View(viewModel);

            var utilisateur = ChercherParPseudonyme(viewModel.Pseudonyme);

            if (utilisateur == null || !utilisateur.MotDePasseCorrect(viewModel.MotDePasse))
                ModelState.AddModelError("", "Pseudonyme ou mot de passe incorrect.");
            else if (!utilisateur.Valide)
                ModelState.AddModelError("", "Votre inscription n'a pas encore été validée par un modérateur.");
            else if (!utilisateur.Actif)
                ModelState.AddModelError("", "Ce compte a été désactivé par un modérateur.");

            if (!ModelState.IsValid)
                return View(viewModel);

            HttpContext.Session.SetInt32("UtilisateurId", utilisateur.Id);
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Deconnexion()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Profil()
        {
            if (Moi == null)
                return AllerConnexion();

            return View(new ProfilViewModel { Signature = Moi.Signature });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Profil(ProfilViewModel viewModel)
        {
            if (Moi == null)
                return AllerConnexion();

            if (viewModel.Avatar != null)
            {
                string extension = Path.GetExtension(viewModel.Avatar.FileName).ToLower();
                if (extension != ".png" && extension != ".jpg" && extension != ".jpeg" && extension != ".gif")
                {
                    ModelState.AddModelError("Avatar", "Choisissez une image PNG, JPG ou GIF.");
                    return View(viewModel);
                }
                Moi.CheminAvatar = EnregistrerAvatar(viewModel.Avatar, extension);
            }

            Moi.Signature = viewModel.Signature;
            UtilisateurRepository.Modifier(Moi.Id, Moi);

            TempData["Message"] = "Votre profil est à jour.";
            return RedirectToAction("Profil");
        }

        public IActionResult MotDePasse()
        {
            if (Moi == null)
                return AllerConnexion();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MotDePasse(MotDePasseViewModel viewModel)
        {
            if (Moi == null)
                return AllerConnexion();
            if (!ModelState.IsValid)
                return View(viewModel);

            if (!Moi.MotDePasseCorrect(viewModel.Ancien))
            {
                ModelState.AddModelError("Ancien", "Le mot de passe actuel est incorrect.");
                return View(viewModel);
            }

            Moi.ChangerMotDePasse(viewModel.Nouveau);
            UtilisateurRepository.Modifier(Moi.Id, Moi);

            TempData["Message"] = "Votre mot de passe est modifié.";
            return RedirectToAction("Profil");
        }

        // « Sarra » et « sarra » désignent le même compte.
        private Utilisateur ChercherParPseudonyme(string pseudonyme)
        {
            return UtilisateurRepository.Lister()
                .FirstOrDefault(u => u.Pseudonyme.Equals(pseudonyme, StringComparison.OrdinalIgnoreCase));
        }

        // Copie l'image dans wwwroot/avatars et renvoie son adresse.
        private string EnregistrerAvatar(IFormFile image, string extension)
        {
            string dossier = Path.Combine(Environnement.WebRootPath, "avatars");
            Directory.CreateDirectory(dossier);

            string nom = Guid.NewGuid() + extension; // un nom unique pour chaque image
            using (var fichier = new FileStream(Path.Combine(dossier, nom), FileMode.Create))
            {
                image.CopyTo(fichier);
            }
            return "/avatars/" + nom;
        }
    }
}
