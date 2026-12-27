using ForumMvc.Models;

namespace ForumMvc.ViewModels
{
    public class ForumDetailsViewModel
    {
        public Forum Forum { get; set; }
        public IList<Post> Discussions { get; set; }
    }
}
