namespace ForumMvc.Models
{
    // Indique qu'un utilisateur a lu un message.
    public class SuiviMessage
    {
        public Utilisateur Utilisateur { get; set; }
        public bool Lu { get; set; }
        public bool Archive { get; set; }
    }
}
