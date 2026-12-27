using System.ComponentModel.DataAnnotations;

namespace ForumMvc.ViewModels
{
    public class MotDePasseViewModel
    {
        [Display(Name = "Mot de passe actuel")]
        [Required(ErrorMessage = "Indiquez votre mot de passe actuel.")]
        [DataType(DataType.Password)]
        public string Ancien { get; set; }

        [Display(Name = "Nouveau mot de passe")]
        [Required(ErrorMessage = "Choisissez un nouveau mot de passe.")]
        [MinLength(8, ErrorMessage = "Le mot de passe doit contenir au moins 8 caractères.")]
        [DataType(DataType.Password)]
        public string Nouveau { get; set; }
    }
}
