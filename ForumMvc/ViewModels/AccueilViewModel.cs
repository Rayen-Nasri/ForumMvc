using ForumMvc.Models;

namespace ForumMvc.ViewModels
{
    public class AccueilViewModel
    {
        public IList<Theme> Themes { get; set; }
        public IList<Forum> Forums { get; set; }
    }
}
