using System.Collections.Generic;
using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;
using VinoModel.Entities;

namespace Vino.Context
{
    public class VinoContext : DbContext
    {
        public DbSet<Article> Articles { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<CommandeClient> CommandesClients { get; set; }
        public DbSet<CommandeFournisseur> CommandesFournisseurs { get; set; }
        public DbSet<FamilleArticle> FamillesArticles { get; set; }
        public DbSet<Fournisseur> Fournisseurs { get; set; }
        public DbSet<Utilisateur> Utilisateurs { get; set; }
        public DbSet<CommandeClientDetail> CommandeClientDetails { get; set; }
        public DbSet<CommandeFournisseurDetail> CommandeFournisseurDetails { get; set; }
        public DbSet<Inventaire> Inventaires { get; set; }
        public DbSet<InventaireDetail> InventaireDetails { get; set; }
        public DbSet<PanierDetail> PanierDetails { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Server=localhost;Database=Vino;Username=postgres;Password=Yygpbgor5");
        }

    }
}