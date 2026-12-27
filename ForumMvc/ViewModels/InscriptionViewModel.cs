using System.ComponentModel.DataAnnotations;

namespace ForumMvc.ViewModels
{
    public class InscriptionViewModel
    {
        [Required(ErrorMessage = "Choisissez un pseudonyme.")]
        [StringLength(30, ErrorMessage = "Le pseudonyme est limité à 30 caractères.")]
        public string Pseudonyme { get; set; }

        [Display(Name = "Adresse e-mail")]
        [Required(ErrorMessage = "Indiquez votre adresse e-mail.")]
        [EmailAddress(ErrorMessage = "Cette adresse e-mail n'est pas valide.")]
        public string Email { get; set; }

        [Display(Name = "Mot de passe")]
        [Required(ErrorMessage = "Choisissez un mot de passe.")]
        [MinLength(8, ErrorMessage = "Le mot de passe doit contenir au moins 8 caractères.")]
        [DataType(DataType.Password)]
        public string MotDePasse { get; set; }
    }
}
