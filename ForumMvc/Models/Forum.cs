namespace ForumMvc.Models
{
    public class Forum
    {
        public int Id { get; set; }
        public string Titre { get; set; }
        public string Description { get; set; }
        public DateTime DateCreation { get; set; } = DateTime.Now;
        public Theme Theme { get; set; }
    }
}
