namespace ForumMvc.Models.Repositories
{
    public class UtilisateurRepository : IRepository<Utilisateur>
    {
        private IList<Utilisateur> utilisateurs;
        private int prochainId = 6;

        public UtilisateurRepository()
        {
            utilisateurs = new List<Utilisateur>()
            {
                new Utilisateur { Id = 1, Pseudonyme = "admin", Email = "admin@forum.tn", Valide = true, Admin = true, Signature = "Modération du forum" },
                new Utilisateur { Id = 2, Pseudonyme = "sarra", Email = "sarra@forum.tn", Valide = true, Signature = "Étudiante en 2e année" },
                new Utilisateur { Id = 3, Pseudonyme = "youssef", Email = "youssef@forum.tn", Valide = true, Signature = "C#, SQL et café" },
                new Utilisateur { Id = 4, Pseudonyme = "amine", Email = "amine@forum.tn", Valide = true },
                new Utilisateur { Id = 5, Pseudonyme = "nour", Email = "nour@forum.tn", Valide = false }
            };

            foreach (var utilisateur in utilisateurs)
            {
                utilisateur.ChangerMotDePasse("Test1234");
            }
            ListerSelonId(1).ChangerMotDePasse("Admin123!");
        }

        public IList<Utilisateur> Lister()
        {
            return utilisateurs;
        }

        public Utilisateur ListerSelonId(int id)
        {
            return utilisateurs.FirstOrDefault(u => u.Id == id);
        }

        public void Ajouter(Utilisateur element)
        {
            element.Id = prochainId;
            prochainId++;
            utilisateurs.Add(element);
        }

        public void Modifier(int id, Utilisateur element)
        {
            var utilisateur = ListerSelonId(id);
            utilisateur.MotDePasse = element.MotDePasse;
            utilisateur.CheminAvatar = element.CheminAvatar;
            utilisateur.Signature = element.Signature;
            utilisateur.Valide = element.Valide;
            utilisateur.Actif = element.Actif;
            utilisateur.Admin = element.Admin;
        }

        public void Supprimer(int id)
        {
            utilisateurs.Remove(ListerSelonId(id));
        }
    }
}
