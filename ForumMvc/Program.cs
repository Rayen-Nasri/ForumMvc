using ForumMvc.Models;
using ForumMvc.Models.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Singleton : une seule liste en mémoire, partagée par toutes les requêtes.
builder.Services.AddSingleton<IRepository<Utilisateur>, UtilisateurRepository>();
builder.Services.AddSingleton<IRepository<Theme>, ThemeRepository>();
builder.Services.AddSingleton<IRepository<Forum>, ForumRepository>();
builder.Services.AddSingleton<IRepository<Post>, PostRepository>();

// La session garde l'identifiant de l'utilisateur connecté.
builder.Services.AddSession();
builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // pour les avatars envoyés pendant l'exécution
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
