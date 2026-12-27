using ForumMvc.Models;
using ForumMvc.Models.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ForumMvc.Controllers
{
    // Administration des utilisateurs, réservée aux modérateurs.
    public class UtilisateurController : BaseController
    {
        public UtilisateurController(IRepository<Utilisateur> utilisateurRepository) : base(utilisateurRepository)
        {
        }

        public IActionResult Index()
        {
            if (!EstAdmin())
                return AccesRefuse();

            return View(UtilisateurRepository.Lister());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Valider(int id)
        {
            if (!EstAdmin())
                return AccesRefuse();

            var utilisateur = UtilisateurRepository.ListerSelonId(id);
            if (utilisateur == null)
                return NotFound();

            utilisateur.Valide = true;
            UtilisateurRepository.Modifier(id, utilisateur);
            return RedirectToAction("Index");
        }

        // Désactive un compte actif, réactive un compte désactivé.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangerActif(int id)
        {
            // Un modérateur ne peut pas agir sur son propre compte.
            if (!EstAdmin() || id == Moi.Id)
                return AccesRefuse();

            var utilisateur = UtilisateurRepository.ListerSelonId(id);
            if (utilisateur == null)
                return NotFound();

            utilisateur.Actif = !utilisateur.Actif;
            UtilisateurRepository.Modifier(id, utilisateur);
            return RedirectToAction("Index");
        }

        // Donne ou retire le rôle de modérateur.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangerAdmin(int id)
        {
            if (!EstAdmin() || id == Moi.Id)
                return AccesRefuse();

            var utilisateur = UtilisateurRepository.ListerSelonId(id);
            if (utilisateur == null)
                return NotFound();

            utilisateur.Admin = !utilisateur.Admin;
            UtilisateurRepository.Modifier(id, utilisateur);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            if (!EstAdmin() || id == Moi.Id)
                return AccesRefuse();

            var utilisateur = UtilisateurRepository.ListerSelonId(id);
            if (utilisateur == null)
                return NotFound();

            return View(utilisateur);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, Utilisateur _utilisateur)
        {
            if (!EstAdmin() || id == Moi.Id)
                return AccesRefuse();
            if (UtilisateurRepository.ListerSelonId(id) == null)
                return NotFound();

            UtilisateurRepository.Supprimer(id);
            return RedirectToAction("Index");
        }
    }
}
