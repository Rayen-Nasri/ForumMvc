namespace ForumMvc.Models.Repositories
{
    public class ThemeRepository : IRepository<Theme>
    {
        private IList<Theme> themes;
        private int prochainId = 4;

        public ThemeRepository()
        {
            themes = new List<Theme>()
            {
                new Theme { Id = 1, Titre = "Programmation", Description = "Questions et entraide sur le développement." },
                new Theme { Id = 2, Titre = "Études", Description = "Cours, examens et projets." },
                new Theme { Id = 3, Titre = "Vie du forum", Description = "Annonces et suggestions." }
            };
        }

        public IList<Theme> Lister()
        {
            return themes;
        }

        public Theme ListerSelonId(int id)
        {
            return themes.FirstOrDefault(t => t.Id == id);
        }

        public void Ajouter(Theme element)
        {
            element.Id = prochainId;
            prochainId++;
            themes.Add(element);
        }

        public void Modifier(int id, Theme element)
        {
            var theme = ListerSelonId(id);
            theme.Titre = element.Titre;
            theme.Description = element.Description;
        }

        public void Supprimer(int id)
        {
            themes.Remove(ListerSelonId(id));
        }
    }
}
