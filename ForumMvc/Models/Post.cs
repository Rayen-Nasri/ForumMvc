namespace ForumMvc.Models
{
    // Un message : soit un sujet qui lance une discussion, soit une réponse.
    public class Post
    {
        public int Id { get; set; }
        public string Titre { get; set; } // seulement pour un sujet
        public string Message { get; set; }
        public string MotsCles { get; set; } // seulement pour un sujet
        public DateTime DateCreation { get; set; } = DateTime.Now;
        public Utilisateur Auteur { get; set; }
        public Forum Forum { get; set; }

        // Le sujet auquel ce message répond (null si ce message est un sujet).
        public Post Fil { get; set; }

        public List<Post> Reponses { get; set; } = new List<Post>();
        public List<SuiviMessage> Suivis { get; set; } = new List<SuiviMessage>();
        public List<Utilisateur> Abonnes { get; set; } = new List<Utilisateur>();

        public bool Sujet
        {
            get { return Fil == null; }
        }

        // Sert à trier les discussions.
        public DateTime DateDernierMessage
        {
            get
            {
                if (Reponses.Count == 0)
                {
                    return DateCreation;
                }
                return Reponses.Max(r => r.DateCreation);
            }
        }

        public bool EstLuPar(Utilisateur utilisateur)
        {
            return Suivis.Any(s => s.Utilisateur == utilisateur && s.Lu);
        }

        // Cherche un mot dans le sujet et dans ses réponses, sans tenir compte des majuscules.
        public bool Contient(string mot)
        {
            string texte = Titre + " " + MotsCles + " " + Message;
            foreach (var reponse in Reponses)
            {
                texte += " " + reponse.Message;
            }
            return texte.Contains(mot, StringComparison.OrdinalIgnoreCase);
        }
    }
}
