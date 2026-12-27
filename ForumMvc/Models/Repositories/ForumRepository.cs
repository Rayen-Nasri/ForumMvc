namespace ForumMvc.Models.Repositories
{
    public class ForumRepository : IRepository<Forum>
    {
        private IList<Forum> forums;
        private int prochainId = 5;

        public ForumRepository(IRepository<Theme> themeRepository)
        {
            forums = new List<Forum>()
            {
                new Forum { Id = 1, Titre = "C# et .NET", Description = "Langage et ASP.NET Core.", Theme = themeRepository.ListerSelonId(1) },
                new Forum { Id = 2, Titre = "Bases de données", Description = "SQL et modélisation.", Theme = themeRepository.ListerSelonId(1) },
                new Forum { Id = 3, Titre = "Examens", Description = "Révisions et anciens sujets.", Theme = themeRepository.ListerSelonId(2) },
                new Forum { Id = 4, Titre = "Annonces", Description = "Les nouvelles du forum.", Theme = themeRepository.ListerSelonId(3) }
            };
        }

        public IList<Forum> Lister()
        {
            return forums;
        }

        public Forum ListerSelonId(int id)
        {
            return forums.FirstOrDefault(f => f.Id == id);
        }

        public void Ajouter(Forum element)
        {
            element.Id = prochainId;
            prochainId++;
            forums.Add(element);
        }

        public void Modifier(int id, Forum element)
        {
            var forum = ListerSelonId(id);
            forum.Titre = element.Titre;
            forum.Description = element.Description;
            forum.Theme = element.Theme;
        }

        public void Supprimer(int id)
        {
            forums.Remove(ListerSelonId(id));
        }
    }
}
