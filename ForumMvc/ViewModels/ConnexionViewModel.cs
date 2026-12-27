using System.ComponentModel.DataAnnotations;

namespace ForumMvc.ViewModels
{
    public class ConnexionViewModel
    {
        [Required(ErrorMessage = "Indiquez votre pseudonyme.")]
        public string Pseudonyme { get; set; }

        [Display(Name = "Mot de passe")]
        [Required(ErrorMessage = "Indiquez votre mot de passe.")]
        [DataType(DataType.Password)]
        public string MotDePasse { get; set; }
    }
}
