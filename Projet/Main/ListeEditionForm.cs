using GenerateurChevalet.Facades;
using Projet.BDD_req;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Globalization;
using System.Text.RegularExpressions;
using ClosedXML.Excel;

namespace Projet
{
    public partial class ListeEditionForm : Form
    {
        private readonly ImportFacade _importFacade = new ImportFacade();
        private List<Participant> _baseComplete;
        private string _rootPath;

        // Nouveaux champs pour la gestion du chargement/écrasement
        private bool _listeChargee = false;
        private string? _cheminListeChargee = null;

        public ListeEditionForm(List<Participant> baseComplete, string rootPath)
        {
            InitializeComponent();
            dgvEdition.CellBeginEdit += DgvEdition_CellBeginEdit;
            _baseComplete = baseComplete;
            _rootPath = rootPath;

            DeselectionnerTout();

            // S'assurer que le formulaire se nettoie à la fermeture 
            this.FormClosed += (s, e) => NettoyerMemoire();

            ChargerDonnees();
        }

        private void DeselectionnerTout()
        {
            if (_baseComplete != null)
            {
                foreach (var p in _baseComplete)
                {
                    p.Selection = false;
                }
            }
        }

        private void NettoyerMemoire()

        {

            // 1. On désélectionne tout pour que la mémoire partagée soit propre
            DeselectionnerTout();

            // 2. On détache la source de données du GridView
            dgvEdition.DataSource = null;

            // 3. On vide la référence à la liste pour aider le Garbage Collector
            _baseComplete = null;   

            // 4. Réinitialiser le flag et le chemin si une liste avait été chargée
            _listeChargee = false;
            _cheminListeChargee = null;

            // 5. Appel optionnel au Garbage Collector pour libérer la RAM immédiatement
            GC.Collect();
            GC.WaitForPendingFinalizers();

        }

        private void DgvEdition_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            // On récupère l'objet lié à la ligne actuelle
            var participant = dgvEdition.Rows[e.RowIndex].DataBoundItem as Participant;

            // Si c'est le participant Néant (ID 0), on annule l'édition de TOUTES les colonnes
            if (participant != null && participant.ID_Personnel == 0)
            {
                e.Cancel = true;
            }
        }

        private void ChargerDonnees()
        {
            // Tri par Service puis Grade comme demandé dans l'audio
            var listeTriee = _baseComplete;

            dgvEdition.DataSource = null;
            dgvEdition.DataSource = listeTriee;

           

            // Configuration de la colonne de sélection (Case à cocher)
            if (dgvEdition.Columns["Selection"] != null)
            {
                dgvEdition.Columns["Selection"].HeaderText = "Sélectionner";
                dgvEdition.Columns["Selection"].DisplayIndex = 0;
                dgvEdition.Columns["Selection"].ReadOnly = false;
            }

            // Verrouillage de l'ID pour ne pas corrompre la BDD [cite: 33]
            if (dgvEdition.Columns["ID_Personnel"] != null)
            {
                dgvEdition.Columns["ID_Personnel"].ReadOnly = true;
                dgvEdition.Columns["ID_Personnel"].DefaultCellStyle.BackColor = System.Drawing.Color.LightGray;
            }
        }

        private void btnChargerListe_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.InitialDirectory = Path.Combine(_rootPath, "BDD", "Réunions");
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    var idsExistants = _importFacade.RecupererIdsDuneReunion(ofd.FileName);

                    // On réinitialise toutes les sélections
                    _baseComplete.ForEach(p => p.Selection = false);

                    // On coche ceux qui sont dans le fichier
                    foreach (var p in _baseComplete)
                    {
                        if (idsExistants.Contains(p.ID_Personnel))
                        {
                            p.Selection = true;
                        }
                    }

                    // Retenir que l'on a chargé une liste et mémoriser le chemin
                    _listeChargee = true;
                    _cheminListeChargee = ofd.FileName;

                    // Essayer d'extraire la date depuis le nom du fichier
                    DateTime parsedDate = DateTime.MinValue;
                    bool dateTrouvee = false;
                    string fileName = Path.GetFileNameWithoutExtension(ofd.FileName) ?? string.Empty;

                    // 1) Pattern dd-MM-yyyy 
                    
                    var m = Regex.Match(fileName, @"(\d{2}-\d{2}-\d{4})"); // Suppression des \b pour plus de souplesse
                    if (m.Success)
                    {
                        if (DateTime.TryParseExact(m.Groups[1].Value, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
                        {
                            dateTrouvee = true;
                        }
                    }

                    // Si pas de date dans le nom, fallback sur la date de modification du fichier
                    if (!dateTrouvee)
                    {
                        try
                        {
                            parsedDate = File.GetLastWriteTime(ofd.FileName);
                            dateTrouvee = true;
                        }
                        catch
                        {
                            dateTrouvee = false;
                        }
                    }

                    if (dateTrouvee)
                    {
                        // S'assurer que la valeur est dans les bornes du DateTimePicker
                        try
                        {
                            if (parsedDate < dtpDateReunion.MinDate) dtpDateReunion.Value = dtpDateReunion.MinDate;
                            else if (parsedDate > dtpDateReunion.MaxDate) dtpDateReunion.Value = dtpDateReunion.MaxDate;
                            else dtpDateReunion.Value = parsedDate;

                            // DEBUG : confirmer la date chargée (retirer si inutile)
                            // MessageBox.Show($"Date chargée : {parsedDate}", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        }
                        catch
                        {
                            // Contrôle peut ne pas être initialisé dans certains contextes, ignorer
                        }
                    }

                    dgvEdition.Refresh();
                }
            }
        }

        private void btnEnregistrerListe_Click(object sender, EventArgs e)
        {
            var selection = _baseComplete.Where(p => p.Selection).ToList();

            if (selection.Count == 0)
            {
                MessageBox.Show("Veuillez cocher au moins un participant.");
                return;
            }

            // Récupération de la date programmée
            DateTime dateChoisie = dtpDateReunion.Value;

            // Si une liste a été chargée, écraser le fichier existant
            if (_listeChargee && !string.IsNullOrEmpty(_cheminListeChargee) && File.Exists(_cheminListeChargee))
            {
                try
                {
                    _importFacade.EcraserFichierReunion(_cheminListeChargee, selection, dateChoisie);

                    MessageBox.Show($"Mise à jour de la liste effectué.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors de l'écrasement du fichier : {ex.Message}");
                    return;
                }
                finally
                {
                    // Réinitialiser l'état de chargement
                    _listeChargee = false;
                    _cheminListeChargee = null;
                }

                this.Close();
                return;
            }

            // Sinon création d'un nouveau fichier comme auparavant
            _importFacade.CreerFichierReunion(_rootPath, selection, _baseComplete, dateChoisie);

            MessageBox.Show($"La liste pour la réunion du {dateChoisie.ToShortDateString()} a été enregistrée !");
            this.Close();
        }

        // Pour valider le clic immédiatement sur la checkbox
        private void dgvEdition_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvEdition.IsCurrentCellDirty)
            {
                dgvEdition.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }
    }
}