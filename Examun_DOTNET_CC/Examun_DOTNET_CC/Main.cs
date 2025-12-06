using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examun_DOTNET_CC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Bannière de démarrage
            Console.WriteLine("\n");
            Console.WriteLine("  ╔══════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("  ║                                                                      ║");
            Console.WriteLine("  ║        📚 SYSTÈME DE GESTION DOCUMENTAIRE 📚                        ║");
            Console.WriteLine("  ║                                                                      ║");
            Console.WriteLine("  ║               Créé par: AYOUB SEMMAK                                 ║");
            Console.WriteLine("  ║                                                                      ║");
            Console.WriteLine("  ╚══════════════════════════════════════════════════════════════════════╝");
            Console.WriteLine();

            Bibliotheques maBibliotheque = new Bibliotheques();
            bool quitter = false;

            while (!quitter)
            {
                //menu
                Console.WriteLine("\n  ┏━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━┓");
                Console.WriteLine("  ┃        🔖 MENU PRINCIPAL - BIBLIOTHÈQUE 🔖       ┃");
                Console.WriteLine("  ┗━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━┛");
                Console.WriteLine("\n  ╭─────────────────────────────────────────────────╮");
                Console.WriteLine("  │  1⃣  📝 Créer un nouveau document               │");
                Console.WriteLine("  │  2⃣  📚 Lister l'ensemble des documents          │");
                Console.WriteLine("  │  3⃣  🔎 Trouver un document                      │");
                Console.WriteLine("  │  4⃣  ❌ Retirer un document                      │");
                Console.WriteLine("  │  5⃣  💿 Enregistrer les données                  │");
                Console.WriteLine("  │  6⃣  📥 Importer les données                     │");
                Console.WriteLine("  │  7⃣  🚫 Fermer le programme                      │");
                Console.WriteLine("  ╰─────────────────────────────────────────────────╯");

                Console.Write("\n  ➤ Entrez votre choix: ");
                string choix = Console.ReadLine();
                try
                {
                    switch (choix)
                    {
                        
                        // 1. AJOUTER UN DOCUMENT
                        case "1":
                            Console.WriteLine("\n  ╔═══════════════════════════════════╗");
                            Console.WriteLine("  ║  SÉLECTION DU TYPE DE DOCUMENT  ║");
                            Console.WriteLine("  ╠═══════════════════════════════════╣");
                            Console.WriteLine("  ║  [1] 📕 Livre                     ║");
                            Console.WriteLine("  ║  [2] 📄 Magazine                  ║");
                            Console.WriteLine("  ║  [3] 📋 Fichier PDF               ║");
                            Console.WriteLine("  ╚═══════════════════════════════════╝");
                            Console.Write("  ► Votre sélection: ");
                            string type = Console.ReadLine();

                            Console.Write("Titre : ");
                            string titre = Console.ReadLine();

                            Console.Write("Auteur : ");
                            string auteur = Console.ReadLine();

                            Console.Write("Année : ");
                            int annee = int.Parse(Console.ReadLine());

                            Document doc = null;

                            if (type == "1")
                            {
                                Console.Write("Nombre de pages : ");
                                int pages = int.Parse(Console.ReadLine());
                                doc = new Livre( titre, auteur, annee, pages);
                            }
                            else if (type == "2")
                            {
                                Console.Write("Numéro du magazine : ");
                                int numero = int.Parse(Console.ReadLine());
                                doc = new Magazine( titre, auteur, annee, numero);
                            }
                            else if (type == "3")
                            {
                                Console.Write("Taille (Mo) : ");
                                int taille = int.Parse(Console.ReadLine());
                                doc = new DocumentPDF( titre, auteur, annee, taille);
                            }
                            else
                            {
                                Console.WriteLine("Type invalide.");
                                break;
                            }

                            maBibliotheque.AjouterDocument(doc);
                            Console.WriteLine("\n  ✓✓✓ Insertion réussie! Le document a été enregistré dans la base. ✓✓✓");
                            break;

                        // 2. AFFICHER TOUS
                        
                        case "2":
                            Console.WriteLine("\n  ▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬");
                            Console.WriteLine("       📖 INVENTAIRE GÉNÉRAL DES DOCUMENTS");
                            Console.WriteLine("  ▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬");
                            maBibliotheque.AfficherTous();
                            break;

                        // 3. RECHERCHER
                        
                        case "3":
                            Console.Write("\n  🔎 Tapez un mot-clé pour la recherche: ");
                            string mot = Console.ReadLine();
                            maBibliotheque.Rechercher(mot);
                            break;

                        // 4. SUPPRIMER

                        case "4":
                            Console.Write("\n  ❌ Identifiant du document à éliminer: ");
                            Guid idASupprimer = Guid.Parse(Console.ReadLine());
                            maBibliotheque.SupprimerDocument(idASupprimer);
                            Console.WriteLine("\n  ✓ Document retiré définitivement de la collection!");
                            break;

                        // 5. SAUVEGARDER

                        case "5":
                            Console.Write("\n  💿 Emplacement pour l'enregistrement: ");
                            string cheminS = Console.ReadLine();
                            maBibliotheque.Sauvegarder(cheminS);
                            Console.WriteLine("\n  ✓ Données exportées correctement vers le fichier!");
                            break;

                        // 6. CHARGER
                        case "6":
                            Console.Write("\n  📥 Localisation du fichier source: ");
                            string cheminC = Console.ReadLine();
                            maBibliotheque.Charger(cheminC);
                            break;

                        // 7. QUITTER

                        case "7":
                            quitter = true;
                            Console.WriteLine("\n  ═══════════════════════════════════════════════════");
                            Console.WriteLine("    🔚 Session terminée. Au plaisir de vous revoir!");
                            Console.WriteLine("  ═══════════════════════════════════════════════════");
                            break;

                        default:
                            Console.WriteLine("Choix invalide.");
                            break;
                    }
                }
                catch (DocumentNonTrouveException ex)
                {
                    Console.WriteLine($"Erreur : {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Une erreur est survenue : {ex.Message}");
                }
            }
        }
    }

}
