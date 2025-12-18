using Microsoft.EntityFrameworkCore;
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
                    // ROUGES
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
                        QuantiteActuelle = 155,
                        QuantiteReservee = 0,
                        SeuilMinimum = 50,
                        ReaproAuto = true,
                        FamilleArticleId = context.FamillesArticles.First(f => f.Libelle == "Rouge").Id,
                        FournisseurId = context.Fournisseurs.First(f => f.Nom == "Domaine de Tariquet").Id
                    },
                    new()
                    {
                        Reference = "RP2018CH",
                        Description = "Château Haut-Brion Pessac-Léognan Grand Cru Classé",
                        Libelle = "Château Haut-Brion 2018",
                        PrixUnitaireClient = 580.00m,
                        PrixGroupeClient = 520.00m,
                        PrixUnitaireFournisseur = 420.00m,
                        Annee = 2018,
                        Maison = "Château Haut-Brion",
                        Volume = 0.75m,
                        DegreAlcool = 14.0m,
                        DateCreation = DateTime.UtcNow,
                        QuantiteActuelle = 88,
                        QuantiteReservee = 0,
                        SeuilMinimum = 30,
                        ReaproAuto = true,
                        FamilleArticleId = context.FamillesArticles.First(f => f.Libelle == "Rouge").Id,
                        FournisseurId = context.Fournisseurs.First(f => f.Nom == "Domaine de Tariquet").Id
                    },
                    new()
                    {
                        Reference = "RP2017PL",
                        Description = "Pomerol d'élégance et de finesse",
                        Libelle = "Château Pétrus 2017",
                        PrixUnitaireClient = 2800.00m,
                        PrixGroupeClient = 2600.00m,
                        PrixUnitaireFournisseur = 2200.00m,
                        Annee = 2017,
                        Maison = "Château Pétrus",
                        Volume = 0.75m,
                        DegreAlcool = 14.5m,
                        DateCreation = DateTime.UtcNow,
                        QuantiteActuelle = 24,
                        QuantiteReservee = 0,
                        SeuilMinimum = 10,
                        ReaproAuto = true,
                        FamilleArticleId = context.FamillesArticles.First(f => f.Libelle == "Rouge").Id,
                        FournisseurId = context.Fournisseurs.First(f => f.Nom == "Vignoble Fontant").Id
                    },
                    // BLANCS
                    new()
                    {
                        Reference = "BB2020CB",
                        Description = "Un vin blanc frais et fruité de Bourgogne.",
                        Libelle = "Chablis Grand Cru 2020",
                        PrixUnitaireClient = 65.00m,
                        PrixGroupeClient = 55.00m,
                        PrixUnitaireFournisseur = 40.00m,
                        Annee = 2020,
                        Maison = "Domaine William Fèvre",
                        Volume = 0.75m,
                        DegreAlcool = 12.5m,
                        DateCreation = DateTime.UtcNow,
                        QuantiteActuelle = 142,
                        QuantiteReservee = 0,
                        SeuilMinimum = 40,
                        ReaproAuto = true,
                        FamilleArticleId = context.FamillesArticles.First(f => f.Libelle == "Blanc").Id,
                        FournisseurId = context.Fournisseurs.First(f => f.Nom == "Domaine de Pelleheaut").Id
                    },
                    new()
                    {
                        Reference = "BB2019MPC",
                        Description = "Meursault Premier Cru, pur et minéral",
                        Libelle = "Meursault Charmes 2019",
                        PrixUnitaireClient = 85.00m,
                        PrixGroupeClient = 75.00m,
                        PrixUnitaireFournisseur = 55.00m,
                        Annee = 2019,
                        Maison = "Domaine Leflaive",
                        Volume = 0.75m,
                        DegreAlcool = 13.0m,
                        DateCreation = DateTime.UtcNow,
                        QuantiteActuelle = 67,
                        QuantiteReservee = 0,
                        SeuilMinimum = 25,
                        ReaproAuto = true,
                        FamilleArticleId = context.FamillesArticles.First(f => f.Libelle == "Blanc").Id,
                        FournisseurId = context.Fournisseurs.First(f => f.Nom == "Domaine de Pelleheaut").Id
                    },
                    // ROSÉS
                    new()
                    {
                        Reference = "RE2022PR",
                        Description = "Un vin rosé élégant de Provence.",
                        Libelle = "Rosé de Provence 2022",
                        PrixUnitaireClient = 18.00m,
                        PrixGroupeClient = 15.00m,
                        PrixUnitaireFournisseur = 10.00m,
                        Annee = 2022,
                        Maison = "Château de Selle",
                        Volume = 0.75m,
                        DegreAlcool = 12.0m,
                        DateCreation = DateTime.UtcNow,
                        QuantiteActuelle = 203,
                        QuantiteReservee = 0,
                        SeuilMinimum = 60,
                        ReaproAuto = true,
                        FamilleArticleId = context.FamillesArticles.First(f => f.Libelle == "Rosé").Id,
                        FournisseurId = context.Fournisseurs.First(f => f.Nom == "Domaine de Joy").Id
                    },
                    new()
                    {
                        Reference = "RE2023BP",
                        Description = "Bandol rosé, puissant et aromatique",
                        Libelle = "Bandol Rosé 2023",
                        PrixUnitaireClient = 28.00m,
                        PrixGroupeClient = 24.00m,
                        PrixUnitaireFournisseur = 16.00m,
                        Annee = 2023,
                        Maison = "Domaine Tempier",
                        Volume = 0.75m,
                        DegreAlcool = 13.0m,
                        DateCreation = DateTime.UtcNow,
                        QuantiteActuelle = 95,
                        QuantiteReservee = 0,
                        SeuilMinimum = 30,
                        ReaproAuto = true,
                        FamilleArticleId = context.FamillesArticles.First(f => f.Libelle == "Rosé").Id,
                        FournisseurId = context.Fournisseurs.First(f => f.Nom == "Domaine de Joy").Id
                    },
                    // EFFERVESCENTS
                    new()
                    {
                        Reference = "EC2015DPC",
                        Description = "Champagne Dom Pérignon millésimé prestigieux",
                        Libelle = "Champagne Dom Pérignon 2015",
                        PrixUnitaireClient = 220.00m,
                        PrixGroupeClient = 200.00m,
                        PrixUnitaireFournisseur = 160.00m,
                        Annee = 2015,
                        Maison = "Moët & Chandon",
                        Volume = 0.75m,
                        DegreAlcool = 12.5m,
                        DateCreation = DateTime.UtcNow,
                        QuantiteActuelle = 48,
                        QuantiteReservee = 0,
                        SeuilMinimum = 15,
                        ReaproAuto = true,
                        FamilleArticleId = context.FamillesArticles.First(f => f.Libelle == "Effervescent").Id,
                        FournisseurId = context.Fournisseurs.First(f => f.Nom == "Domaine de Uby").Id
                    },
                    new()
                    {
                        Reference = "EC2018KR",
                        Description = "Champagne Krug Grande Cuvée, excellence à l'état pur",
                        Libelle = "Champagne Krug Grande Cuvée 2018",
                        PrixUnitaireClient = 195.00m,
                        PrixGroupeClient = 175.00m,
                        PrixUnitaireFournisseur = 140.00m,
                        Annee = 2018,
                        Maison = "Krug",
                        Volume = 0.75m,
                        DegreAlcool = 12.0m,
                        DateCreation = DateTime.UtcNow,
                        QuantiteActuelle = 31,
                        QuantiteReservee = 0,
                        SeuilMinimum = 12,
                        ReaproAuto = true,
                        FamilleArticleId = context.FamillesArticles.First(f => f.Libelle == "Effervescent").Id,
                        FournisseurId = context.Fournisseurs.First(f => f.Nom == "Domaine de Uby").Id
                    },
                    // DOUX
                    new()
                    {
                        Reference = "VD2019SB",
                        Description = "Sauternes liquoreux d'exception",
                        Libelle = "Château d'Yquem 2019",
                        PrixUnitaireClient = 420.00m,
                        PrixGroupeClient = 380.00m,
                        PrixUnitaireFournisseur = 300.00m,
                        Annee = 2019,
                        Maison = "Château d'Yquem",
                        Volume = 0.75m,
                        DegreAlcool = 13.5m,
                        DateCreation = DateTime.UtcNow,
                        QuantiteActuelle = 36,
                        QuantiteReservee = 0,
                        SeuilMinimum = 12,
                        ReaproAuto = true,
                        FamilleArticleId = context.FamillesArticles.First(f => f.Libelle == "Doux").Id,
                        FournisseurId = context.Fournisseurs.First(f => f.Nom == "Domaine de Tariquet").Id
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

            // Clients
            if (!context.Clients.Any())
            {
                var clients = new List<Client>
                {
                    new Client
                    {
                        Nom = "Martin",
                        Prenom = "Sophie",
                        Adresse = "12 Rue de la Paix",
                        CodePostal = "75002",
                        Ville = "Paris",
                        Email = "sophie.martin@email.fr",
                        Telephone = "0612345678",
                        MotDePasse = BCrypt.Net.BCrypt.HashPassword("Client123", workFactor: 11)
                    },
                    new Client
                    {
                        Nom = "Durand",
                        Prenom = "Pierre",
                        Adresse = "8 Avenue des Champs-Élysées",
                        CodePostal = "75008",
                        Ville = "Paris",
                        Email = "pierre.durand@email.fr",
                        Telephone = "0612345678",
                        MotDePasse = BCrypt.Net.BCrypt.HashPassword("Client123", workFactor: 11)
                    },
                    new Client
                    {
                        Nom = "Lefebvre",
                        Prenom = "Marie",
                        Adresse = "45 Boulevard Haussmann",
                        CodePostal = "75009",
                        Ville = "Paris",
                        Email = "marie.lefebvre@email.fr",
                        Telephone = "0612345678",
                        MotDePasse = BCrypt.Net.BCrypt.HashPassword("Client123", workFactor: 11)
                    },
                    new Client
                    {
                        Nom = "Moreau",
                        Prenom = "Jean",
                        Adresse = "23 Rue du Faubourg Saint-Honoré",
                        CodePostal = "75008",
                        Ville = "Paris",
                        Email = "jean.moreau@email.fr",
                        Telephone = "0612345678",
                        MotDePasse = BCrypt.Net.BCrypt.HashPassword("Client123", workFactor: 11)
                    },
                    new Client
                    {
                        Nom = "Laurent",
                        Prenom = "Isabelle",
                        Adresse = "67 Rue de Rivoli",
                        CodePostal = "75004",
                        Ville = "Paris",
                        Email = "isabelle.laurent@email.fr",
                        Telephone = "0612345678",
                        MotDePasse = BCrypt.Net.BCrypt.HashPassword("Client123", workFactor: 11)
                    }
                };
                context.Clients.AddRange(clients);
                await context.SaveChangesAsync();
                result = true;
            }

            // Commandes Fournisseur
            if (!context.CommandesFournisseurs.Any())
            {
                var tariquet = context.Fournisseurs.First(f => f.Nom == "Domaine de Tariquet");
                var pelleheaut = context.Fournisseurs.First(f => f.Nom == "Domaine de Pelleheaut");
                var uby = context.Fournisseurs.First(f => f.Nom == "Domaine de Uby");

                var commandesFournisseur = new List<CommandeFournisseur>
                {
                    new ()
                    {
                        Reference = "CF-2024-0001",
                        DateCommande = DateTime.UtcNow.AddDays(-45),
                        Statut = "Livrée",
                        FournisseurId = tariquet.Id,
                        CommandeFournisseurDetails = new List<CommandeFournisseurDetail>
                        {
                            new ()
                            {
                                ArticleId = context.Articles.First(a => a.Reference == "RM2015CM").Id,
                                Quantite = 50
                            },
                            new ()
                            {
                                ArticleId = context.Articles.First(a => a.Reference == "RP2018CH").Id,
                                Quantite = 30
                            }
                        }
                    },
                    new ()
                    {
                        Reference = "CF-2024-0002",
                        DateCommande = DateTime.UtcNow.AddDays(-30),
                        Statut = "Livrée",
                        FournisseurId = pelleheaut.Id,
                        CommandeFournisseurDetails = new List<CommandeFournisseurDetail>
                        {
                            new ()
                            {
                                ArticleId = context.Articles.First(a => a.Reference == "BB2020CB").Id,
                                Quantite = 80
                            },
                            new ()
                            {
                                ArticleId = context.Articles.First(a => a.Reference == "BB2019MPC").Id,
                                Quantite = 40
                            }
                        }
                    },
                    new ()
                    {
                        Reference = "CF-2024-0003",
                        DateCommande = DateTime.UtcNow.AddDays(-15),
                        Statut = "En attente",
                        FournisseurId = uby.Id,
                        CommandeFournisseurDetails = new List<CommandeFournisseurDetail>
                        {
                            new ()
                            {
                                ArticleId = context.Articles.First(a => a.Reference == "EC2015DPC").Id,
                                Quantite = 24
                            },
                            new ()
                            {
                                ArticleId = context.Articles.First(a => a.Reference == "EC2018KR").Id,
                                Quantite = 18
                            }
                        }
                    },
                    new ()
                    {
                        Reference = "CF-2024-0004",
                        DateCommande = DateTime.UtcNow.AddDays(-5),
                        Statut = "En attente",
                        FournisseurId = tariquet.Id,
                        CommandeFournisseurDetails = new List<CommandeFournisseurDetail>
                        {
                            new ()
                            {
                                ArticleId = context.Articles.First(a => a.Reference == "VD2019SB").Id,
                                Quantite = 20
                            }
                        }
                    }
                };
                context.CommandesFournisseurs.AddRange(commandesFournisseur);
                await context.SaveChangesAsync();
                result = true;
            }

            //Commandes Client
            if (!context.CommandesClients.Any())
            {
                var sophieMartin = context.Clients.First(c => c.Nom == "Martin" && c.Prenom == "Sophie");
                var pierreDurand = context.Clients.First(c => c.Nom == "Durand" && c.Prenom == "Pierre");
                var marieLefebvre = context.Clients.First(c => c.Nom == "Lefebvre" && c.Prenom == "Marie");

                var commandesClient = new List<CommandeClient>
                {
                    new CommandeClient
                    {
                        Reference = "CC-2024-0001",
                        Date = DateTime.UtcNow.AddDays(-20),
                        Statut = "Livrée",
                        ClientId = sophieMartin.Id,
                        CommandesClients = new List<CommandeClientDetail>
                        {
                            new CommandeClientDetail
                            {
                                ArticleId = context.Articles.First(a => a.Reference == "RM2015CM").Id,
                                Quantite = 6
                            },
                            new CommandeClientDetail
                            {
                                ArticleId = context.Articles.First(a => a.Reference == "BB2020CB").Id,
                                Quantite = 12
                            },
                            new CommandeClientDetail
                            {
                                ArticleId = context.Articles.First(a => a.Reference == "EC2015DPC").Id,
                                Quantite = 3
                            }
                        }
                    },
                    new CommandeClient
                    {
                        Reference = "CC-2024-0002",
                        Date = DateTime.UtcNow.AddDays(-12),
                        Statut = "En attente",
                        ClientId = pierreDurand.Id,
                        CommandesClients = new List<CommandeClientDetail>
                        {
                            new CommandeClientDetail
                            {
                                ArticleId = context.Articles.First(a => a.Reference == "RP2017PL").Id,
                                Quantite = 2
                            },
                            new CommandeClientDetail
                            {
                                ArticleId = context.Articles.First(a => a.Reference == "VD2019SB").Id,
                                Quantite = 4
                            }
                        }
                    },
                    new CommandeClient
                    {
                        Reference = "CC-2024-0003",
                        Date = DateTime.UtcNow.AddDays(-8),
                        Statut = "En attente",
                        ClientId = marieLefebvre.Id,
                        CommandesClients = new List<CommandeClientDetail>
                        {
                            new CommandeClientDetail
                            {
                                ArticleId = context.Articles.First(a => a.Reference == "RE2022PR").Id,
                                Quantite = 24
                            },
                            new CommandeClientDetail
                            {
                                ArticleId = context.Articles.First(a => a.Reference == "BB2019MPC").Id,
                                Quantite = 12
                            },
                            new CommandeClientDetail
                            {
                                ArticleId = context.Articles.First(a => a.Reference == "EC2018KR").Id,
                                Quantite = 6
                            }
                        }
                    },
                    new CommandeClient
                    {
                        Reference = "CC-2024-0004",
                        Date = DateTime.UtcNow.AddDays(-3),
                        Statut = "En attente",
                        ClientId = sophieMartin.Id,
                        CommandesClients = new List<CommandeClientDetail>
                        {
                            new CommandeClientDetail
                            {
                                ArticleId = context.Articles.First(a => a.Reference == "RP2018CH").Id,
                                Quantite = 6
                            },
                            new CommandeClientDetail
                            {
                                ArticleId = context.Articles.First(a => a.Reference == "RE2023BP").Id,
                                Quantite = 12
                            }
                        }
                    }
                };
                context.CommandesClients.AddRange(commandesClient);
<<<<<<< Updated upstream
                await context.SaveChangesAsync();
                result = true;
            }
            // Inventaires
            if (!context.Inventaires.Any())
            {
                var articles = context.Articles.ToList();
                var firstInventaireDate = DateTime.UtcNow.AddMonths(-1);
                var secondInventaireDate = DateTime.UtcNow;
=======
                if (!context.Inventaires.Any())
                {
                    var articles = context.Articles.ToList();
                    var firstInventaireDate = DateTime.UtcNow.AddMonths(-1);
                    var secondInventaireDate = DateTime.UtcNow;
>>>>>>> Stashed changes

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

<<<<<<< Updated upstream
                context.Inventaires.AddRange(lstInventaires);
                await context.SaveChangesAsync();
                result = true;
=======
                    context.Inventaires.AddRange(lstInventaires);
                    await context.SaveChangesAsync();
                    result = true;
                }

                // Mise à jour des téléphones des clients si vides
                var clientsSansTelephone = await context.Clients
                    .Where(c => string.IsNullOrEmpty(c.Telephone))
                    .ToListAsync();

                if (clientsSansTelephone.Any())
                {
                    var telephones = new[] { "0612345678", "0698765432", "0645123789", "0687654321", "0623456789" };
                    int index = 0;
                    foreach (var client in clientsSansTelephone)
                    {
                        client.Telephone = telephones[index % telephones.Length];
                        index++;
                    }
                    await context.SaveChangesAsync();
                    Console.WriteLine($"{clientsSansTelephone.Count} clients mis à jour avec des téléphones");
                }
>>>>>>> Stashed changes
            }

            return result;
        }
    }
}
