using ClosedXML.Excel;
using GenerateurChevalet.Facades;
using Microsoft.VisualBasic;
using Projet.BDD_req;
using Projet.Main;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace Projet
{
    public partial class Form1 : Form
    {
        private readonly ImportFacade _importFacade = new();
        private List<Participant> listeParticipants;
        private string? rootPath;


        // Constructeur modifié : reçoit la liste partagée et le chemin racine
        public Form1(List<Participant> participants, string? rootPath)
        {
            InitializeComponent();
            dgvParticipants.CellBeginEdit += DgvParticipants_CellBeginEdit;
            InitialiserPremierLancement();
            

            this.listeParticipants = participants ?? new List<Participant>();
            this.rootPath = rootPath;

            RafraichirEtTrierVue();


        }



        private void RafraichirEtTrierVue()
        {


            // Défensive : s'assurer que la liste n'est pas null
            if (listeParticipants == null)
            {
                listeParticipants = new List<Participant>();
            }

            // Tri IN-PLACE pour conserver la même instance de liste (référence partagée)
            listeParticipants.Sort((a, b) =>
            {
                int cmp = string.Compare(a?.Service, b?.Service, StringComparison.OrdinalIgnoreCase);
                if (cmp != 0) return cmp;
                return string.Compare(a?.Grade, b?.Grade, StringComparison.OrdinalIgnoreCase);
            });

            dgvParticipants.DataSource = null;
            dgvParticipants.DataSource = listeParticipants;

            

            // Verrouillage de l'ID pour ne pas corrompre la BDD [cite: 33]
            if (dgvParticipants.Columns["ID_Personnel"] != null)
            {
                dgvParticipants.Columns["ID_Personnel"].ReadOnly = true;
                dgvParticipants.Columns["ID_Personnel"].DefaultCellStyle.BackColor = System.Drawing.Color.LightGray;
            }
        }


        private void DgvParticipants_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            // On récupère l'objet lié à la ligne actuelle
            var participant = dgvParticipants.Rows[e.RowIndex].DataBoundItem as Participant;

            // Si c'est le participant Néant (ID 0), on annule l'édition de TOUTES les colonnes
            if (participant != null && participant.ID_Personnel == 0)
            {
                e.Cancel = true;
            }
        }






        // Minimal implementation to satisfy calls from default ctor.
        // When opened from MenuForm, MenuForm passes the list and this is not used.
        private void InitialiserPremierLancement()
        {
            // No-op: MenuForm gère l'initialisation centrale.
        }

        // Bouton Ajouter sur la Form
        private void BtnAjouter_Click(object? sender, EventArgs e)
        {
            using (var addForm = new AjouterParticipantForm())
            {
                if (addForm.ShowDialog(this) == DialogResult.OK)
                {
                    int id = _importFacade.GenererIDUnique();
                    var p = addForm.CreateParticipant(id);

                    this.listeParticipants.Add(p);

                    // Sauvegarde physique si chemin disponible
                    if (!string.IsNullOrEmpty(this.rootPath)) _importFacade.SauvegarderDansBDDLocale(this.rootPath, this.listeParticipants);

                    // Rafraîchir la vue (conserve la même instance)
                    RafraichirEtTrierVue();
                    lblStatut.Text = "Participant ajouté.";
                }
            }
        }

        // Bouton Supprimer sur la Form
        private void BtnSupprimer_Click(object? sender, EventArgs e)
        {
            if (dgvParticipants.CurrentRow == null) return;
            var sel = dgvParticipants.CurrentRow.DataBoundItem as Participant;
            if (sel == null || sel.ID_Personnel == 0) return; // On ne supprime pas le compte Néant !

            if (MessageBox.Show($"Supprimer {sel.Prenom} {sel.Nom} et le remplacer par 'Néant' dans les listes ?", "Confirmation", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                // 1. Suppression de la BDD principale (en mémoire)
                this.listeParticipants.Remove(sel);

                // FORCE LA SAUVEGARDE PHYSIQUE
                if (!string.IsNullOrEmpty(this.rootPath))
                {
                    _importFacade.SauvegarderDansBDDLocale(this.rootPath, this.listeParticipants);
                }

                // 2. Nettoyage des listes de réunions (Mise à jour vers Néant)
                string dossierReunions = Path.Combine(this.rootPath ?? string.Empty, "BDD", "Réunions");
                if (Directory.Exists(dossierReunions))
                {
                    foreach (string fichier in Directory.GetFiles(dossierReunions, "*.xlsx"))
                    {   
                        _importFacade.RemplacerParNeantDansFichier(fichier, sel.ID_Personnel);
                    }
                }   

                // Rafraîchir la vue (conserve la même instance)
                RafraichirEtTrierVue();
            }
        }




        private void Form1_Load(object sender, EventArgs e)
        {
            // Aucun initialiseur ici : tout est géré par MenuForm
        }

        // Dans Form1.cs, ajoutez ou modifiez l'événement du nouveau bouton
        private void btnOuvrirEdition_Click(object sender, EventArgs e)
        {
            // Ouvre la fenêtre que nous venons de créer
            using (var editionForm = new ListeEditionForm(this.listeParticipants, this.rootPath))
            {
                editionForm.ShowDialog();
            }
        }
    }
}
