# Forum - mini-projet ASP.NET Core MVC

Forum de discussion en ASP.NET Core MVC (.NET 10). Les données sont gardées en mémoire, dans des
listes : il n'y a pas de base de données, et tout revient à l'état de départ quand l'application redémarre.

Documents : [manuel d'utilisation](docs/Manuel_Utilisation.pdf) et [présentation](docs/Presentation_Forum.pptx).

## Lancer le projet

Ouvrir `ForumMvc.slnx` dans Visual Studio 2026 et appuyer sur F5, ou taper `dotnet run --project ForumMvc`.

| Pseudonyme | Mot de passe | Rôle |
| --- | --- | --- |
| admin | Admin123! | Modérateur |
| sarra, youssef, amine | Test1234 | Membre |
| nour | Test1234 | Inscription à valider |

## Architecture

| Dossier | Contenu |
| --- | --- |
| `Models` | Les classes du diagramme : Utilisateur, Theme, Forum, Post, SuiviMessage |
| `Models/Repositories` | L'interface `IRepository<T>` et une classe par liste de données |
| `ViewModels` | Les données des formulaires et des pages qui affichent plusieurs listes |
| `Controllers` | Un contrôleur par partie du site. `BaseController` retrouve l'utilisateur connecté |
| `Views` | Une vue Razor par action |

## Changements par rapport au diagramme de l'énoncé

- `Post` a une liste `Abonnes`, car l'énoncé demande de pouvoir s'abonner à une discussion.
- `Post` a un `Titre`, affiché dans les listes de discussions.
- Un forum appartient à un seul thème, et un message à un forum.
- `inscrit` est supprimé : un utilisateur présent dans la liste est forcément inscrit.
- Les méthodes `lister`, `ajouter`, `modifier` et `supprimer` sont dans les repositories.
