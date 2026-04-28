using ClosedXML.Excel; // Assurez-vous d'avoir installé ce package via NuGet
using ExcelDataReader;
using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using Projet.BDD_req;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Rectangle = iText.Kernel.Geom.Rectangle;

namespace GenerateurChevalet.Facades
{
    public class ImportFacade
    {

        // On passe la liste actuelle pour pouvoir vérifier les doublons
        public List<Participant> TraiterImportationExcel(string filePath, List<Participant> listeExistante)
        {
            var nouveauxParticipants = new List<Participant>();
            var comparaison = listeExistante ?? new List<Participant>();

            using (var stream = File.Open(filePath, FileMode.Open, FileAccess.Read))
            {
                using (var reader = ExcelReaderFactory.CreateReader(stream))
                {
                    reader.Read(); // Sauter l'entête

                    while (reader.Read())
                    {
                        // Récupération et normalisation des valeurs
                        string? grade = reader.GetValue(0)?.ToString()?.Trim();
                        string? prenom = reader.GetValue(1)?.ToString()?.Trim();
                        string? nom = reader.GetValue(2)?.ToString()?.Trim();
                        string? service = reader.GetValue(3)?.ToString()?.Trim();
                        string? fonction = reader.GetValue(4)?.ToString()?.Trim();

                        // Ignorer les lignes sans nom ET sans prénom (lignes vides ou mise en forme)
                        if (string.IsNullOrWhiteSpace(nom) && string.IsNullOrWhiteSpace(prenom))
                        {
                            continue;
                        }

                        // Règle métier : Ignorer si doublon (Nom + Prénom) - comparaison insensible à la casse
                        bool existeDeja = comparaison.Any(p =>
                            string.Equals(p.Nom?.Trim(), nom, StringComparison.OrdinalIgnoreCase) &&
                            string.Equals(p.Prenom?.Trim(), prenom, StringComparison.OrdinalIgnoreCase));

                        if (!existeDeja)
                        {
                            var p = new Participant(
                                GenererIDUnique(),
                                grade,
                                prenom,
                                nom,
                                service,
                                fonction
                            );
                            nouveauxParticipants.Add(p);
                        }
                    }
                }
            }
            return nouveauxParticipants;
        }



        public List<int> RecupererIdsDuneReunion(string filePath)
        {
            var ids = new List<int>();
            if (!File.Exists(filePath)) return ids;

            using (var workbook = new XLWorkbook(filePath))
            {
                var worksheet = workbook.Worksheet(1);
                var rows = worksheet.RangeUsed().RowsUsed().Skip(1); // Sauter l'entête
                foreach (var row in rows)
                {
                    if (int.TryParse(row.Cell(1).Value.ToString(), out int id))
                    {
                        ids.Add(id);
                    }
                }
            }
            return ids;
        }


        // Dans importFacade.cs
        public void CreerFichierReunion(string rootPath, List<Participant> selection, List<Participant> baseComplete, DateTime dateReunion)
        {
            string dossierReunions = System.IO.Path.Combine(rootPath, "BDD", "Réunions");
            if (!Directory.Exists(dossierReunions)) Directory.CreateDirectory(dossierReunions);

            // Utilisation de la date passée en paramètre au lieu de DateTime.Now
            string dateStr = dateReunion.ToString("dd-MM-yyyy");
            int increment = 1;
            string nomFichier;
            string pathComplet;

            do
            {
                nomFichier = $"{dateStr}_{increment}.xlsx";
                pathComplet = System.IO.Path.Combine(dossierReunions, nomFichier);
                increment++;
            } while (File.Exists(pathComplet));

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Réunion");
                worksheet.Cell(1, 1).Value = "ID_Personnel";
                worksheet.Cell(1, 2).Value = "NOM";
                worksheet.Cell(1, 3).Value = "Prénom";

                for (int i = 0; i < selection.Count; i++)
                {
                    worksheet.Cell(i + 2, 1).Value = selection[i].ID_Personnel;
                    worksheet.Cell(i + 2, 2).Value = selection[i].Nom;
                    worksheet.Cell(i + 2, 3).Value = selection[i].Prenom;
                }
                workbook.SaveAs(pathComplet);
            }
        }

        // Écrase le fichier de réunion spécifié avec la sélection et la date
        public void EcraserFichierReunion(string cheminFichier, List<Participant> selection, DateTime dateReunion)
        {
            if (string.IsNullOrWhiteSpace(cheminFichier)) throw new ArgumentException("cheminFichier manquant", nameof(cheminFichier));
            if (selection == null) throw new ArgumentNullException(nameof(selection));

            // S'assurer que le dossier existe
            string dir = System.IO.Path.GetDirectoryName(cheminFichier) ?? throw new DirectoryNotFoundException("Impossible de déterminer le dossier du fichier.");
            Directory.CreateDirectory(dir);

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Réunion");
                worksheet.Cell(1, 1).Value = "ID_Personnel";
                worksheet.Cell(1, 2).Value = "NOM";
                worksheet.Cell(1, 3).Value = "Prénom";
                

                for (int i = 0; i < selection.Count; i++)
                {
                    worksheet.Cell(i + 2, 1).Value = selection[i].ID_Personnel;
                    worksheet.Cell(i + 2, 2).Value = selection[i].Nom;
                    worksheet.Cell(i + 2, 3).Value = selection[i].Prenom;
                    
                }

                // SaveAs écrase si le fichier existe
                workbook.SaveAs(cheminFichier);
            }
        }

        // Remplace les occurrences d'un ID dans un fichier de réunion par la ligne "Néant"
        public void RemplacerParNeantDansFichier(string filePath, int idASupprimer)
        {
            if (!File.Exists(filePath)) return;

            var neant = GenererParticipantNeant();

            using (var workbook = new XLWorkbook(filePath))
            {
                var worksheet = workbook.Worksheet(1);
                var rows = worksheet.RangeUsed().RowsUsed().Skip(1);
                bool modification = false;

                foreach (var row in rows)
                {
                    if (int.TryParse(row.Cell(1).Value.ToString(), out int idCell) && idCell == idASupprimer)
                    {
                        // Utilise l'objet "neant" pour être cohérent avec la BDD initiale
                        row.Cell(1).Value = neant.ID_Personnel;
                        row.Cell(2).Value = neant.Nom;
                        row.Cell(3).Value = neant.Prenom;
                        modification = true;
                    }
                }
                if (modification) workbook.Save();
            }
        }

       

        // --- le reste du fichier inchangé ---
        public List<Participant> ChargerDepuisBDDLocale(string rootPath)
        {
            var participants = new List<Participant>();
            string bddFile = System.IO.Path.Combine(rootPath, "BDD", "Base_Personnel.xlsx");

            if (!File.Exists(bddFile)) return participants;


            using (var workbook = new XLWorkbook(bddFile))
            {
                var worksheet = workbook.Worksheet("Personnel");
                // On récupère toutes les lignes sauf l'entête (Skip(1))
                var rows = worksheet.RangeUsed().RowsUsed().Skip(1);

                foreach (var row in rows)
                {
                    participants.Add(new Participant(
                        int.Parse(row.Cell(1).CachedValue.ToString()), // ID_Personnel
                        row.Cell(2).CachedValue.ToString(),            // Grade
                        row.Cell(3).CachedValue.ToString(),            // Prénom
                        row.Cell(4).CachedValue.ToString(),            // NOM
                        row.Cell(5).CachedValue.ToString(),            // Service
                        row.Cell(6).CachedValue.ToString()             // Fonction
                    ));
                }
            }
            return participants;
        }




        public void SauvegarderDansBDDLocale(string rootPath, List<Participant> listeComplete)
        {
            // Le chemin vers le fichier de la BDD regroupant l'ensemble du personnel 
            string bddFile = System.IO.Path.Combine(rootPath, "BDD", "Base_Personnel.xlsx");

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Personnel");

                // Création des entêtes [cite: 14]
                worksheet.Cell(1, 1).Value = "ID_Personnel";
                worksheet.Cell(1, 2).Value = "Grade";
                worksheet.Cell(1, 3).Value = "Prénom";
                worksheet.Cell(1, 4).Value = "NOM";
                worksheet.Cell(1, 5).Value = "Service";
                worksheet.Cell(1, 6).Value = "Fonction";

                // Remplissage avec la liste des participants
                for (int i = 0; i < listeComplete.Count; i++)
                {
                    worksheet.Cell(i + 2, 1).Value = listeComplete[i].ID_Personnel;
                    worksheet.Cell(i + 2, 2).Value = listeComplete[i].Grade;
                    worksheet.Cell(i + 2, 3).Value = listeComplete[i].Prenom;
                    worksheet.Cell(i + 2, 4).Value = listeComplete[i].Nom;
                    worksheet.Cell(i + 2, 5).Value = listeComplete[i].Service;
                    worksheet.Cell(i + 2, 6).Value = listeComplete[i].Fonction;
                }

                workbook.SaveAs(bddFile);
            }
        }


        public void CreerFichierBDDInitial(string rootPath, Participant neant)
        {
            string cheminBDD = System.IO.Path.Combine(rootPath, "BDD", "Base_Personnel.xlsx");

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Personnel");

                // 1. Création des entêtes (Conforme à la Partie 1.2 du CDC)
                worksheet.Cell(1, 1).Value = "ID_Personnel";
                worksheet.Cell(1, 2).Value = "Grade";
                worksheet.Cell(1, 3).Value = "Prénom";
                worksheet.Cell(1, 4).Value = "NOM";
                worksheet.Cell(1, 5).Value = "Service";
                worksheet.Cell(1, 6).Value = "Fonction";

                // 2. Ajout de la ligne "Néant" obligatoire (ID 000000)
                worksheet.Cell(2, 1).Value = neant.ID_Personnel;
                worksheet.Cell(2, 2).Value = neant.Grade;
                worksheet.Cell(2, 3).Value = neant.Prenom;
                worksheet.Cell(2, 4).Value = neant.Nom;
                worksheet.Cell(2, 5).Value = neant.Service;
                worksheet.Cell(2, 6).Value = neant.Fonction;

                // Mise en forme (optionnel) : figer la première ligne
                worksheet.SheetView.FreezeRows(1);

                workbook.SaveAs(cheminBDD);
            }
        }
        public void ExporterListeRéunionEnPDF(string exportPath, List<Participant> participants)
        {
            // FILTRE : On ignore tous les participants ayant l'ID 0 (Néant)
            var participantsValides = participants
                .Where(p => p.ID_Personnel != 0)
                .ToList();

            // Si après filtrage il ne reste personne, on peut arrêter l'export ou prévenir l'utilisateur
            if (participantsValides.Count == 0) return;

            Directory.CreateDirectory(exportPath);
            string fileName = $"Chevalets_{DateTime.Now:ddMMyyyy_HHmm}.pdf";
            string fullPath = System.IO.Path.Combine(exportPath, fileName);

            using (PdfWriter writer = new PdfWriter(fullPath))
            {
                using (PdfDocument pdf = new PdfDocument(writer))
                {
                    pdf.SetDefaultPageSize(PageSize.A4.Rotate());
                    float largeurPts = 25f * 28.35f; // 25 cm
                    float hauteurPts = 6f * 28.35f;  // 6 cm

                    foreach (var p in participantsValides)
                    {
                        PdfPage page = pdf.AddNewPage();
                        PdfCanvas canvas = new PdfCanvas(page);

                        // 1. Créer le contenu du bloc (Table)
                        Table table = CreerStructureTable(p, largeurPts, hauteurPts);

                        // 2. Transformer la Table en un objet graphique (XObject)
                        iText.Layout.Canvas layoutCanvas;
                        iText.Kernel.Pdf.Xobject.PdfFormXObject xObject =
                            new iText.Kernel.Pdf.Xobject.PdfFormXObject(new Rectangle(largeurPts, hauteurPts));

                        using (Canvas xCanvas = new Canvas(xObject, pdf))
                        {
                            xCanvas.Add(table);
                        }

                        // Calcul des positions pour centrer sur du A4 Paysage (842x595 pts)
                        float xPos = (PageSize.A4.Rotate().GetWidth() - largeurPts) / 2;
                        float yMilieu = PageSize.A4.Rotate().GetHeight() / 2;

                        // --- DESSIN DU BLOC DU HAUT (INVERSÉ) ---
                        // On applique une rotation de 180° (Math.PI) au moment du dessin
                        canvas.SaveState();
                        canvas.ConcatMatrix(-1, 0, 0, -1, xPos + largeurPts, yMilieu + hauteurPts);
                        canvas.AddXObject(xObject);
                        canvas.RestoreState();

                        // --- DESSIN DU BLOC DU BAS (NORMAL) ---
                        canvas.AddXObjectAt(xObject, xPos, yMilieu - hauteurPts);
                    }
                }
            }
        }

        private float CalculerTaillePoliceDynamique(string texte)
        {
            if (string.IsNullOrEmpty(texte)) return 28f;

            int nbCaracteres = texte.Length;

            // Application des paliers discutés à Amiens
            if (nbCaracteres >= 20) return 28f; // Taille minimale
            if (nbCaracteres >= 14) return 32f;
            if (nbCaracteres >= 10) return 36f;
            return 40f; // Taille maximale pour les textes très courts
        }

        private Table CreerStructureTable(Participant p, float width, float height)
        {
            // Table principale
            Table table = new Table(1).SetWidth(width).SetHeight(height);
            table.SetBorder(new iText.Layout.Borders.SolidBorder(iText.Kernel.Colors.ColorConstants.BLACK, 1f));

            PdfFont fontBold = PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA_BOLD);
            PdfFont fontReg = PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA);

            // Calcul des tailles dynamiques harmonisées
            float tailleService = CalculerTaillePoliceDynamique(p.Service ?? "");
            float tailleFonction = CalculerTaillePoliceDynamique(p.Fonction ?? "");
            float tailleHarmonisee = Math.Min(tailleService, tailleFonction);

            // Répartition : 30% Service, 30% Fonction, 40% Nom
            float hService = height * 0.30f;
            float hFonction = height * 0.30f;
            float hNom = height * 0.40f;

            // --- CELLULE SERVICE ---
            Cell cellService = new Cell()
                .SetBorder(iText.Layout.Borders.Border.NO_BORDER)
                .SetHeight(hService)
                .SetVerticalAlignment(iText.Layout.Properties.VerticalAlignment.MIDDLE)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetPadding(0); // Supprimer le padding pour laisser de la place au texte

            // Utilisation d'un paragraphe sans marges internes
            Paragraph pService = new Paragraph(p.Service ?? "")
                .SetFont(fontBold)
                .SetFontSize(tailleHarmonisee)
                .SetMargin(0)
                .SetMultipliedLeading(1.0f); // Réduit l'interligne pour gagner de la place

            cellService.Add(pService);
            table.AddCell(cellService);

            // --- CELLULE FONCTION ---
            Cell cellFonction = new Cell()
                .SetBorder(iText.Layout.Borders.Border.NO_BORDER)
                .SetHeight(hFonction)
                .SetVerticalAlignment(iText.Layout.Properties.VerticalAlignment.MIDDLE)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetPadding(0);

            Paragraph pFonction = new Paragraph(p.Fonction ?? "")
                .SetFont(fontBold)
                .SetFontSize(tailleHarmonisee)
                .SetMargin(0)
                .SetMultipliedLeading(1.0f);

            cellFonction.Add(pFonction);
            table.AddCell(cellFonction);

            // --- CELLULE NOM ---
            string nomComplet = $"{p.Grade} {p.Prenom} {(p.Nom ?? "").ToUpper()}";
            float maxNomSize = Math.Min(44f, hNom );

            Cell cellNom = new Cell()
                .SetBorder(iText.Layout.Borders.Border.NO_BORDER)
                .SetHeight(hNom)
                .SetVerticalAlignment(iText.Layout.Properties.VerticalAlignment.MIDDLE)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetPadding(0);

            cellNom.Add(new Paragraph(nomComplet)
                .SetFont(fontReg)
                .SetFontSize(maxNomSize)
                .SetMargin(0)
                .SetMultipliedLeading(1.0f));

            table.AddCell(cellNom);

            return table;
        }


        public Participant GenererParticipantNeant()
        {
            // ID 000000 avec la mention "Néant" partout pour éviter les erreurs de liaison
            return new Participant(000000, "Néant", "Néant", "NÉANT", "Néant", "Néant");
        }

        private static readonly System.Random _random = new System.Random();

        // Changement : rendre la génération d'ID accessible pour la création via l'interface
        public int GenererIDUnique()
        {
            // Logique pour générer un ID à 6 chiffres
            return _random.Next(100000, 999999);
        }
    }
}