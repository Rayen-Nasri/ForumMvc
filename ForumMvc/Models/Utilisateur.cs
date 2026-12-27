using Microsoft.AspNetCore.Identity;

namespace ForumMvc.Models
{
    public class Utilisateur
    {
        public int Id { get; set; }
        public string Pseudonyme { get; set; }
        public string MotDePasse { get; set; } // haché, jamais en clair
        public string Email { get; set; }
        public string CheminAvatar { get; set; }
        public string Signature { get; set; }
        public bool Valide { get; set; } // inscription acceptée par un modérateur
        public bool Actif { get; set; } = true;
        public bool Admin { get; set; } // modérateur

        public void ChangerMotDePasse(string nouveau)
        {
            MotDePasse = new PasswordHasher<Utilisateur>().HashPassword(this, nouveau);
        }

        public bool MotDePasseCorrect(string motDePasse)
        {
            var resultat = new PasswordHasher<Utilisateur>().VerifyHashedPassword(this, MotDePasse, motDePasse);
            return resultat != PasswordVerificationResult.Failed;
        }

        // Un modérateur modifie tous les messages, un membre seulement les siens.
        public bool PeutModifier(Post post)
        {
            return Admin || post.Auteur == this;
        }
    }
}
