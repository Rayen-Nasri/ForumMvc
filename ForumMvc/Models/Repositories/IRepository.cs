namespace ForumMvc.Models.Repositories
{
    // Les cinq opérations communes à toutes les listes du projet.
    public interface IRepository<T>
    {
        IList<T> Lister();
        T ListerSelonId(int id);
        void Ajouter(T element);
        void Modifier(int id, T element);
        void Supprimer(int id);
    }
}
