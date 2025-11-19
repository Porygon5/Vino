using VinoModel.Context;
using VinoModel.Entities;

namespace VinoModel.Seed
{
    public static class SeedService
    {
        public static async Task<bool> Seed(VinoContext context)
        {
            bool result = false;

            if (!context.Fournisseurs.Any())
            {
                var lstFournisseurs = new List<Fournisseur>
                {
                    new()
                    {
                        Nom = "Domaine de Tariquet",
                        Telephone = "0645678123",
                        Mail = "contact@domaine-de-tariquet.fr"
                    },
                    new()
                    {
                        Nom = "Domaine de Pelleheaut",
                        Telephone = "0712345678",
                        Mail = "contact@domaine-de-pelleheaut.fr"
                    },
                    new()
                    {
                        Nom = "Domaine de Joy",
                        Telephone = "0689123456",
                        Mail = "contact@domaine-de-joy.fr"
                    },
                    new()
                    {
                        Nom = "Vignoble Fontant",
                        Telephone = "0778912345",
                        Mail = "contact@vignoble-fontant.fr"
                    },
                    new()
                    {
                        Nom = "Domaine de Uby",
                        Telephone = "0612345678",
                        Mail = "contact@domaine-de-uby.fr"
                    }
                };
                context.Fournisseurs.AddRange(lstFournisseurs);
                await context.SaveChangesAsync();
                result = true;
            }

            if (!context.Utilisateurs.Any())
            {
                var adminUser = new Utilisateur
                {
                    Nom = "Admin",
                    Prenom = "Vino",
                    Email = "admin@admin.fr",
                    MotDePasse = BCrypt.Net.BCrypt.HashPassword("Admin123"),
                    EstAdmin = true
                };

                context.Utilisateurs.Add(adminUser);
                await context.SaveChangesAsync();
                result = true;
            }

            return result;
        }
    }
}
