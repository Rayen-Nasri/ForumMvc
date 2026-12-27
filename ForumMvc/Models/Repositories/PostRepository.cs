namespace ForumMvc.Models.Repositories
{
    public class PostRepository : IRepository<Post>
    {
        private IList<Post> posts = new List<Post>();
        private int prochainId = 1;

        public PostRepository(IRepository<Forum> forumRepository, IRepository<Utilisateur> utilisateurRepository)
        {
            var csharp = forumRepository.ListerSelonId(1);
            var bases = forumRepository.ListerSelonId(2);
            var examens = forumRepository.ListerSelonId(3);
            var annonces = forumRepository.ListerSelonId(4);

            var admin = utilisateurRepository.ListerSelonId(1);
            var sarra = utilisateurRepository.ListerSelonId(2);
            var youssef = utilisateurRepository.ListerSelonId(3);
            var amine = utilisateurRepository.ListerSelonId(4);

            // Des discussions d'exemple, de la plus ancienne à la plus récente.
            Ajouter(new Post { Titre = "Bienvenue sur le forum", Message = "Présentez-vous en répondant à ce message.", MotsCles = "bienvenue", Forum = annonces, Auteur = admin, DateCreation = DateTime.Now.AddDays(-5) });

            var index = new Post { Titre = "Quand créer un index ?", Message = "Ma table contient 200 000 lignes et la recherche par e-mail est lente.", MotsCles = "sql, index", Forum = bases, Auteur = youssef, DateCreation = DateTime.Now.AddDays(-3) };
            Ajouter(index);

            var singleton = new Post { Titre = "Pourquoi utiliser AddSingleton ?", Message = "Avec AddTransient, ma liste revient à son état de départ à chaque page.\nQuelqu'un sait pourquoi ?", MotsCles = "c#, asp.net", Forum = csharp, Auteur = sarra, DateCreation = DateTime.Now.AddDays(-2) };
            Ajouter(singleton);

            Ajouter(new Post { Titre = "Réviser l'examen de réseaux", Message = "Qui a les anciens sujets ?", MotsCles = "réseaux, examen", Forum = examens, Auteur = amine, DateCreation = DateTime.Now.AddDays(-1) });

            Ajouter(new Post { Fil = index, Message = "Ajoute un index unique sur la colonne e-mail.", Forum = bases, Auteur = amine, DateCreation = DateTime.Now.AddHours(-8) });
            Ajouter(new Post { Fil = singleton, Message = "AddTransient crée un nouveau repository à chaque demande. AddSingleton garde toujours le même.", Forum = csharp, Auteur = youssef, DateCreation = DateTime.Now.AddHours(-4) });
            Ajouter(new Post { Fil = singleton, Message = "C'est clair, merci !", Forum = csharp, Auteur = sarra, DateCreation = DateTime.Now.AddHours(-2) });
        }

        public IList<Post> Lister()
        {
            return posts;
        }

        public Post ListerSelonId(int id)
        {
            return posts.FirstOrDefault(p => p.Id == id);
        }

        public void Ajouter(Post element)
        {
            element.Id = prochainId;
            prochainId++;
            posts.Add(element);

            // Une réponse est aussi rangée dans la discussion à laquelle elle appartient.
            if (element.Fil != null)
            {
                element.Fil.Reponses.Add(element);
            }
        }

        public void Modifier(int id, Post element)
        {
            var post = ListerSelonId(id);
            post.Titre = element.Titre;
            post.Message = element.Message;
            post.MotsCles = element.MotsCles;
        }

        public void Supprimer(int id)
        {
            var post = ListerSelonId(id);
            posts.Remove(post);

            // Supprimer un sujet supprime aussi ses réponses.
            foreach (var reponse in post.Reponses)
            {
                posts.Remove(reponse);
            }

            if (post.Fil != null)
            {
                post.Fil.Reponses.Remove(post);
            }
        }
    }
}
