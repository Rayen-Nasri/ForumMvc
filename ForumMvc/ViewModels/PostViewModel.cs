using System.ComponentModel.DataAnnotations;

namespace ForumMvc.ViewModels
{
    public class PostViewModel
    {
        public int ForumId { get; set; }

        // Vrai pour un sujet : le formulaire affiche alors le titre et les mots-clés.
        public bool Sujet { get; set; }

        public string Titre { get; set; }

        [Required(ErrorMessage = "Écrivez un message.")]
        public string Message { get; set; }

        [Display(Name = "Mots-clés")]
        public string MotsCles { get; set; }
    }
}
