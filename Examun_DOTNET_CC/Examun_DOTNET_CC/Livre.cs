using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examun_DOTNET_CC
{
    public class Livre : Document
    {
        public int Nb_pages { get; set; }

        public Livre(string titre, string auteur, int annee, int nombrePages)
            : base(titre, auteur, annee)
        {
            this.Nb_pages = nombrePages;
        }

        public override void AfficherDetails()
        {
            Console.WriteLine($"\n  ┌─ 📕 LIVRE ─────────────────────────────────────┐");
            Console.WriteLine($"  │ Titre: {this.Titre}");
            Console.WriteLine($"  │ Écrivain: {this.Auteur}");
            Console.WriteLine($"  │ Année de parution: {this.Annee}");
            Console.WriteLine($"  │ Volume: {this.Nb_pages} pages");
            Console.WriteLine($"  └────────────────────────────────────────────────┘");
        }
    }
}
