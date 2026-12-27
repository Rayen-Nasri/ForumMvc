using ForumMvc.Models;
using ForumMvc.Models.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ForumMvc.Controllers
{
    // Classe mère des contrôleurs : elle retrouve l'utilisateur connecté avant chaque action.
    public class BaseController : Controller
    {
        public IRepository<Utilisateur> UtilisateurRepository { get; }

        // L'utilisateur connecté, ou null pour un visiteur.
        public Utilisateur Moi { get; set; }

        public BaseController(IRepository<Utilisateur> utilisateurRepository)
        {
            UtilisateurRepository = utilisateurRepository;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            int? id = HttpContext.Session.GetInt32("UtilisateurId");
            if (id != null)
            {
                Moi = UtilisateurRepository.ListerSelonId(id.Value);
            }

            // Un compte désactivé perd tout de suite l'accès.
            if (Moi != null && !Moi.Actif)
            {
                Moi = null;
            }

            ViewBag.Moi = Moi; // pour le menu et les vues
        }

        protected bool EstAdmin()
        {
            return Moi != null && Moi.Admin;
        }

        protected IActionResult AllerConnexion()
        {
            return RedirectToAction("Connexion", "Compte");
        }

        protected IActionResult AccesRefuse()
        {
            Response.StatusCode = 403;
            return View("AccesRefuse");
        }
    }
}
