using System.Collections.Generic;
using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;
using VinoModel.Entities;

namespace Vino.Context
{
    public class VinoContext : DbContext
    {
        public DbSet<Article> Articles { get; set; }
        public DbSet<CategorieUtilisateur> CategoriesUtilisateurs { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<CommandeClient> CommandesClients { get; set; }
        public DbSet<CommandeFournisseur> CommandesFournisseurs { get; set; }
        public DbSet<FamilleArticle> FamillesArticles { get; set; }
        public DbSet<Fournisseur> Fournisseurs { get; set; }
        public DbSet<StockArticle> StocksArticles { get; set; }
        public DbSet<Utilisateur> Utilisateurs { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var connectionString = Environment.GetEnvironmentVariable("VINO_CONNECTION_STRING");

                optionsBuilder.UseNpgsql(connectionString);
            }

        }
    }
}