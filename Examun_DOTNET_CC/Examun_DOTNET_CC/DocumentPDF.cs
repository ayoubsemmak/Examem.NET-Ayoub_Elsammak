using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examun_DOTNET_CC
{
    public class DocumentPDF : Document
    {
        public int TailleEnMo { get; set; }

        public DocumentPDF (string titre, string auteur, int annee, int nombre)
            : base(titre, auteur, annee)
        {
            this.TailleEnMo = nombre;
        }

        public override void AfficherDetails()
        {
            Console.WriteLine($"\n  ┌─ 📋 DOCUMENT PDF ──────────────────────────────┐");
            Console.WriteLine($"  │ Intitulé: {this.Titre}");
            Console.WriteLine($"  │ Créateur: {this.Auteur}");
            Console.WriteLine($"  │ Année de création: {this.Annee}");
            Console.WriteLine($"  │ Capacité: {this.TailleEnMo} Mo");
            Console.WriteLine($"  └────────────────────────────────────────────────┘");
        }
    }
}
