using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examun_DOTNET_CC
{
    public class Magazine : Document
    {
        public int Numero { get; set; }

        public Magazine(string titre, string auteur, int annee, int nombre)
            : base(titre, auteur, annee)
        {
            this.Numero = nombre;
        }

        public override void AfficherDetails()
        {
            Console.WriteLine($"\n  ┌─ 📄 MAGAZINE ──────────────────────────────────┐");
            Console.WriteLine($"  │ Nom: {this.Titre}");
            Console.WriteLine($"  │ Éditeur: {this.Auteur}");
            Console.WriteLine($"  │ Date: {this.Annee}");
            Console.WriteLine($"  │ Numéro d'édition: {this.Numero}");
            Console.WriteLine($"  └────────────────────────────────────────────────┘");
        }
    }
}
