using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ForumMvc.ViewModels
{
    // Formulaire d'un forum, avec la liste déroulante des thèmes.
    public class ForumThemeViewModel
    {
        [Required(ErrorMessage = "Donnez un titre.")]
        public string Titre { get; set; }

        public string Description { get; set; }

        [Display(Name = "Thème")]
        public int ThemeId { get; set; }

        public IEnumerable<SelectListItem> Themes { get; set; } = new List<SelectListItem>();
    }
}
