using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vino.Context;
using VinoModel.Entities;


using var context = new VinoContext();

//if (!context.Fournisseurs.Any())
//{
//    var fournisseur = new Fournisseur
//    {
//        Libelle = "Auchan"
//    };

//    context.Fournisseurs.Add(fournisseur);
//    context.SaveChanges();
//}
