using ForumMvc.Models;

namespace ForumMvc.ViewModels
{
    public class ThemeDetailsViewModel
    {
        public Theme Theme { get; set; }
        public IList<Forum> Forums { get; set; }
        public IList<Post> Discussions { get; set; }
    }
}
