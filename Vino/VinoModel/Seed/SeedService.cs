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

            if (!context.FamillesArticles.Any())
            {
                var lstFamilles = new List<FamilleArticle>
                {
                    new() { Libelle = "Rouge" },
                    new() { Libelle = "Blanc" },
                    new() { Libelle = "Rosé" },
                    new() { Libelle = "Effervescent" },
                    new() { Libelle = "Doux" }
                };
                context.FamillesArticles.AddRange(lstFamilles);
                await context.SaveChangesAsync();
                result = true;
            }

            if (!context.Articles.Any())
            {
                var lstArticles = new List<Article>
                {
                    new()
                    {
                        Reference = "RM2015CM",
                        Description = "Un vin rouge d'exception du Médoc.",
                        Libelle = "Château Margaux 2015",
                        PrixUnitaireClient = 450.00m,
                        PrixGroupeClient = 400.00m,
                        PrixUnitaireFournisseur = 300.00m,
                        Annee = 2015,
                        Maison = "Château Margaux",
                        Volume = 0.75m,
                        DegreAlcool = 13.5m,
                        DateCreation = DateTime.UtcNow,
                        QuantiteActuelle = 20,
                        QuantiteReservee = 0,
                        SeuilMinimum = 5,
                        ReaproAuto = true,
                        FamilleArticleId = context.FamillesArticles.First(f => f.Libelle == "Rouge").Id,
                        FournisseurId = context.Fournisseurs.First(f => f.Nom == "Domaine de Tariquet").Id
                    },
                    new()
                    {
                        Reference = "BB2020CB",
                        Description = "Un vin blanc frais et fruité de Bourgogne.",
                        Libelle = "Chablis 2020",
                        PrixUnitaireClient = 30.00m,
                        PrixGroupeClient = 25.00m,
                        PrixUnitaireFournisseur = 15.00m,
                        Annee = 2020,
                        Maison = "Domaine William Fèvre",
                        Volume = 0.75m,
                        DegreAlcool = 12.5m,
                        DateCreation = DateTime.UtcNow,
                        QuantiteActuelle = 50,
                        QuantiteReservee = 0,
                        SeuilMinimum = 10,
                        ReaproAuto = true,
                        FamilleArticleId = context.FamillesArticles.First(f => f.Libelle == "Blanc").Id,
                        FournisseurId = context.Fournisseurs.First(f => f.Nom == "Domaine de Pelleheaut").Id
                    },
                    new()
                    {
                        Reference = "RE2019CR",
                        Description = "Un vin rosé élégant de Provence.",
                        Libelle = "Rosé de Provence 2019",
                        PrixUnitaireClient = 25.00m,
                        PrixGroupeClient = 20.00m,
                        PrixUnitaireFournisseur = 12.00m,
                        Annee = 2019,
                        Maison = "Château de Selle",
                        Volume = 0.75m,
                        DegreAlcool = 12.0m,
                        DateCreation = DateTime.UtcNow,
                        QuantiteActuelle = 35,
                        QuantiteReservee = 0,
                        SeuilMinimum = 8,
                        ReaproAuto = true,
                        FamilleArticleId = context.FamillesArticles.First(f => f.Libelle == "Rosé").Id,
                        FournisseurId = context.Fournisseurs.First(f => f.Nom == "Domaine de Joy").Id
                    }
                };
                context.Articles.AddRange(lstArticles);
                await context.SaveChangesAsync();
                result = true;
            }
            if (!context.Utilisateurs.Any())
            {
                // Générer les hash BCrypt valides avec la version 2a
                var adminPasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123", workFactor: 11);
                var userPasswordHash = BCrypt.Net.BCrypt.HashPassword("User123", workFactor: 11);
                
                var utilisateurs = new List<Utilisateur>
                {
                    // Utilisateur Admin
                    new Utilisateur
                    {
                        Nom = "Admin",
                        Prenom = "Vino",
                        Email = "admin@admin.fr",
                        MotDePasse = adminPasswordHash,
                        EstAdmin = true
                    },
                    // Utilisateur standard (pour tester le blocage)
                    new Utilisateur
                    {
                        Nom = "Dupont",
                        Prenom = "Jean",
                        Email = "user@user.fr",
                        MotDePasse = userPasswordHash,
                        EstAdmin = false
                    }
                };

                context.Utilisateurs.AddRange(utilisateurs);
                await context.SaveChangesAsync();
                result = true;
            }

            if (!context.Inventaires.Any()) 
            {
                var articles = context.Articles.ToList();
                var firstInventaireDate = DateTime.UtcNow.AddMonths(-1);
                var secondInventaireDate = DateTime.UtcNow;

                var lstInventaires = new List<Inventaire>
                {
                    new()
                    {
                        Date = firstInventaireDate,
                        InventaireDetails = articles.Select(article => new InventaireDetail
                        {
                            ArticleId = article.Id,
                            QuantiteAvant = article.QuantiteActuelle,
                            QuantiteApres = article.QuantiteActuelle + 5
                        }).ToList()
                    },
                    new()
                    {
                        Date = secondInventaireDate,
                        InventaireDetails = articles.Select(article => new InventaireDetail
                        {
                            ArticleId = article.Id,
                            QuantiteAvant = article.QuantiteActuelle,
                            QuantiteApres = article.QuantiteActuelle - 2
                        }).ToList()
                    }
                };

                context.Inventaires.AddRange(lstInventaires);
                await context.SaveChangesAsync();
                result = true;
            }

            return result;
        }
    }
}
