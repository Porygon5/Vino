using System.Collections.Generic;
using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;
using VinoModel.Entities;

namespace VinoModel.Context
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

        public VinoContext(DbContextOptions<VinoContext> options)
            : base(options)
        {

        }

        //convention de nommage pour postgres en snake case
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Utilisateur>()
                .UseTptMappingStrategy()
                .ToTable("utilisateurs");
            modelBuilder.Entity<Client>()
                .ToTable("clients");
            modelBuilder.Entity<Fournisseur>()
                .ToTable("fournisseurs");
            modelBuilder.Entity<FamilleArticle>()
                .ToTable("familles_articles");
            modelBuilder.Entity<Article>()
                .ToTable("articles");
            modelBuilder.Entity<CommandeClient>()
                .ToTable("commandes_clients");
            modelBuilder.Entity<CommandeFournisseur>()
                .ToTable("commandes_fournisseurs");
            modelBuilder.Entity<CommandeClientDetail>()
                .ToTable("commandes_clients_details");
            modelBuilder.Entity<CommandeFournisseurDetail>()
                .ToTable("commandes_fournisseurs_details");
            modelBuilder.Entity<Inventaire>()
                .ToTable("inventaires");
            modelBuilder.Entity<InventaireDetail>()
                .ToTable("inventaires_details");     
            modelBuilder.Entity<PanierDetail>()
                .ToTable("paniers_details");
        }

    }
}