using System.ComponentModel.DataAnnotations;

namespace ForumMvc.Models
{
    // Un thème est une catégorie : il regroupe plusieurs forums.
    public class Theme
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Donnez un titre.")]
        public string Titre { get; set; }

        public string Description { get; set; }
    }
}
