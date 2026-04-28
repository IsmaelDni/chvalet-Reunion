using GenerateurChevalet.Facades;
using Projet.BDD_req;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Projet.Main
{
    public class MenuForm : Form
    {
        private readonly ImportFacade _importFacade = new ImportFacade();
        private List<Participant> _listeParticipants = new();
        private List<Participant> _derniereImportation = new(); // Nouvelle liste pour l'affichage restreint
        private string? _rootPath;
        private DataGridView dgvParticipants;

        private Button btnImporter;
        private Button btnEditer;
        private Button btnCreer;

        public MenuForm()
        {
            InitializeComponents();
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Menu principal";
            // Nouvelles dimensions recommandées pour voir tout le tableau
            this.Width = 800;
            this.Height = 450;


            InitialiserPremierLancement();
        }

        private void InitializeComponents()
        {
            this.Size = new System.Drawing.Size(900, 600);
            this.BackColor = System.Drawing.Color.WhiteSmoke;

            // Panneau d'actions supérieur
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                BackColor = System.Drawing.Color.FromArgb(45, 52, 71) // Bleu nuit moderne
            };

            Label lblTitre = new Label
            {
                Text = "Générateur de Chevalets",
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 16, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(20, 10),
                AutoSize = true
            };

            // Boutons stylisés
            btnImporter = CreateStyledButton("Importer Excel", 20, 50, System.Drawing.Color.FromArgb(39, 174, 96));
            btnEditer = CreateStyledButton("Gérer Personnel", 160, 50, System.Drawing.Color.FromArgb(41, 128, 185));
            btnCreer = CreateStyledButton("Préparer Réunion", 300, 50, System.Drawing.Color.FromArgb(211, 84, 0));

            pnlHeader.Controls.Add(lblTitre);
            pnlHeader.Controls.Add(btnImporter);
            pnlHeader.Controls.Add(btnEditer);
            pnlHeader.Controls.Add(btnCreer);

            // Style du DataGridView
            dgvParticipants = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = System.Drawing.Color.White,
                BorderStyle = BorderStyle.None,
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = System.Drawing.Color.FromArgb(240, 240, 240) },
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false
            };

            // Abonnement des gestionnaires d'événements (les méthodes existaient mais n'étaient pas branchées)
            dgvParticipants.CellBeginEdit += DgvParticipants_CellBeginEdit;
            dgvParticipants.CellEndEdit += DgvParticipants_CellEndEdit;

            this.Controls.Add(dgvParticipants);
            this.Controls.Add(pnlHeader);

            // Liaison des événements des boutons
            btnImporter.Click += BtnImporter_Click;
            btnEditer.Click += BtnEditer_Click;
            btnCreer.Click += BtnCreer_Click;
        }

        // Méthode utilitaire pour des boutons homogènes
        private Button CreateStyledButton(string text, int x, int y, System.Drawing.Color color)
        {
            return new Button
            {
                Text = text,
                Location = new System.Drawing.Point(x, y),
                Width = 130,
                Height = 35,
                FlatStyle = FlatStyle.Flat,
                BackColor = color,
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        private void DgvParticipants_CellBeginEdit(object? sender, DataGridViewCellCancelEventArgs e)
        {
            // Récupération de l'ID de la cellule ou de l'objet
            var idValue = dgvParticipants.Rows[e.RowIndex].Cells["ID_Personnel"].Value;

            if (idValue != null && Convert.ToInt32(idValue) == 0)
            {
                e.Cancel = true; // Bloque l'édition de n'importe quelle cellule de cette ligne
            }
        }

        // Logique de mise à jour automatique
        private void DgvParticipants_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            if (!string.IsNullOrEmpty(_rootPath))
            {
                // Sauvegarde immédiate dans le fichier Excel après modification d'une cellule
                _importFacade.SauvegarderDansBDDLocale(_rootPath, _listeParticipants);
                // Optionnel : un petit indicateur de succès
                this.Text = "Menu principal - Données enregistrées";
            }


            
        }

        private void InitialiserPremierLancement()
        {
            string logFile = Path.Combine(Application.StartupPath, "config.log");

            if (!File.Exists(logFile))
            {
                MessageBox.Show(this, "Première utilisation : sélectionnez un dossier pour l'installation du projet.", "Initialisation", MessageBoxButtons.OK, MessageBoxIcon.Information);

                using var fbd = new FolderBrowserDialog();
                if (fbd.ShowDialog(this) == DialogResult.OK)
                {
                    _rootPath = fbd.SelectedPath;
                    Directory.CreateDirectory(Path.Combine(_rootPath, "BDD", "Réunions"));
                    Directory.CreateDirectory(Path.Combine(_rootPath, "Export"));
                    File.WriteAllText(logFile, _rootPath);

                    var neant = _importFacade.GenererParticipantNeant();
                    _importFacade.CreerFichierBDDInitial(_rootPath, neant);

                    _listeParticipants = new List<Participant> { neant };
                    MessageBox.Show(this, "Initialisation terminée.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    Application.Exit();
                }
            }
            else
            {
                _rootPath = File.ReadAllText(logFile);
                _listeParticipants = _importFacade.ChargerDepuisBDDLocale(_rootPath);

                if (_listeParticipants.Count == 0)
                {
                    _listeParticipants.Add(_importFacade.GenererParticipantNeant());
                }
            }
        }

        private void BtnImporter_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog();
            ofd.Title = "Sélectionner le tableur Excel des participants";
            if (!string.IsNullOrEmpty(_rootPath)) ofd.InitialDirectory = Path.Combine(_rootPath, "BDD");
            ofd.Filter = "Fichiers Excel (*.xlsx;*.xls)|*.xlsx;*.xls";

            if (ofd.ShowDialog(this) == DialogResult.OK)
            {
                var resultats = _importFacade.TraiterImportationExcel(ofd.FileName, _listeParticipants);
                if (resultats.Count > 0)
                {
                    // 2. Mettre à jour la base complète en mémoire
                    _listeParticipants.AddRange(resultats);

                    // 3. Stocker uniquement les nouveaux importés pour l'affichage
                    _derniereImportation = resultats;

                    // 4. Sauvegarder la base complète dans le fichier Excel
                    if (!string.IsNullOrEmpty(_rootPath))
                        _importFacade.SauvegarderDansBDDLocale(_rootPath, _listeParticipants);

                    _importFacade.CreerFichierReunion(_rootPath, resultats, _listeParticipants, DateTime.Now);



                    // 5. Afficher UNIQUEMENT les nouveaux  participants dans le tableau
                    dgvParticipants.DataSource = null;
                    dgvParticipants.DataSource = _derniereImportation;

                    //rendre impossible la modification de l'ID_Personnel

                    if (dgvParticipants.Columns["ID_Personnel"] != null)
                    {
                        dgvParticipants.Columns["ID_Personnel"].ReadOnly = true;
                        dgvParticipants.Columns["ID_Personnel"].DefaultCellStyle.BackColor = System.Drawing.Color.LightGray;
                    }


                    MessageBox.Show(this, $"Importation réussie. La liste de réunion a été générée dans BDD/Réunions.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                
            }
        }

        

        private void BtnEditer_Click(object? sender, EventArgs e)
        {
            using var form = new Projet.Form1(_listeParticipants, _rootPath);
            form.ShowDialog(this);
            if (!string.IsNullOrEmpty(_rootPath)) _importFacade.SauvegarderDansBDDLocale(_rootPath, _listeParticipants);
        }

        private void InitializeComponent()
        {

        }

        // Dans MenuForm.cs
       private void BtnCreer_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog();
            ofd.Title = "Sélectionner une liste de réunion";
            if (!string.IsNullOrEmpty(_rootPath)) 
                ofd.InitialDirectory = Path.Combine(_rootPath, "BDD", "Réunions");
            ofd.Filter = "Fichiers Excel (*.xlsx)|*.xlsx";

            if (ofd.ShowDialog(this) == DialogResult.OK)
            {
                try 
                {
                    // 1. Récupérer les IDs des participants depuis le fichier réunion Excel
                    List<int> idsParticipants = _importFacade.RecupererIdsDuneReunion(ofd.FileName);

                    // 2. Filtrer la liste complète du personnel pour n'avoir que les participants de la réunion
                    var participantsAExporter = _listeParticipants
                        .Where(p => idsParticipants.Contains(p.ID_Personnel))
                        .ToList();

                    if (participantsAExporter.Count > 0 && !string.IsNullOrEmpty(_rootPath))
                    {
                        string exportFolder = Path.Combine(_rootPath, "Export");
                
                        // 3. Lancer l'export PDF avec effet miroir
                        _importFacade.ExporterListeRéunionEnPDF(exportFolder, participantsAExporter);

                        // Calculer le nombre effectivement exporté (ignorer ceux dont l'ID == 0)
                        int exportedCount = participantsAExporter.Count(p => p.ID_Personnel != 0);

                        MessageBox.Show(this, $"Génération réussie ! {exportedCount} chevalets créés dans le dossier Export.", 
                            "Succès PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show(this, "Aucun participant correspondant trouvé dans la base locale.", "Avertissement", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "Erreur lors du traitement : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}