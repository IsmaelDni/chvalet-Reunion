using System;
using System.Drawing;
using System.Windows.Forms;
using Projet.BDD_req;

namespace Projet.Main
{
    public class AjouterParticipantForm : Form
    {
        private TextBox txtPrenom;
        private TextBox txtNom;
        private TextBox txtGrade;
        private TextBox txtService;
        private TextBox txtFonction;
        private Button btnOk;
        private Button btnCancel;

        public string Prenom => txtPrenom.Text.Trim();
        public string Nom => txtNom.Text.Trim();
        public string Grade => txtGrade.Text.Trim();
        public string Service => txtService.Text.Trim();
        public string Fonction => txtFonction.Text.Trim();

        public AjouterParticipantForm()
        {
            Text = "Ajouter un participant";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(420, 260);

            var lblPrenom = new Label { Text = "Prénom *", Left = 12, Top = 12, AutoSize = true };
            txtPrenom = new TextBox { Left = 120, Top = 8, Width = 280 };

            var lblNom = new Label { Text = "NOM *", Left = 12, Top = 48, AutoSize = true };
            txtNom = new TextBox { Left = 120, Top = 44, Width = 280 };

            var lblGrade = new Label { Text = "Grade *", Left = 12, Top = 84, AutoSize = true };
            txtGrade = new TextBox { Left = 120, Top = 80, Width = 280 };

            var lblService = new Label { Text = "Service *", Left = 12, Top = 120, AutoSize = true };
            txtService = new TextBox { Left = 120, Top = 116, Width = 280 };

            var lblFonction = new Label { Text = "Fonction *", Left = 12, Top = 156, AutoSize = true };
            txtFonction = new TextBox { Left = 120, Top = 152, Width = 280 };

            btnOk = new Button { Text = "OK", Left = 220, Width = 80, Top = 200, DialogResult = DialogResult.None };
            btnCancel = new Button { Text = "Annuler", Left = 320, Width = 80, Top = 200, DialogResult = DialogResult.Cancel };

            btnOk.Click += BtnOk_Click;

            Controls.AddRange(new Control[] {
                lblPrenom, txtPrenom,
                lblNom, txtNom,
                lblGrade, txtGrade,
                lblService, txtService,
                lblFonction, txtFonction,
                btnOk, btnCancel
            });

            AcceptButton = btnOk;
            CancelButton = btnCancel;
        }

        private void BtnOk_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Prenom))
            {
                MessageBox.Show(this, "Le prénom est requis.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrenom.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(Nom))
            {
                MessageBox.Show(this, "Le NOM est requis.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNom.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(Grade))
            {
                MessageBox.Show(this, "Le Grade est requis.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrenom.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(Service))
            {
                MessageBox.Show(this, "Le Service est requis.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNom.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(Fonction))
            {
                MessageBox.Show(this, "La Fonction est requis.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNom.Focus();
                return;
            }


            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // Crée un Participant en utilisant la classe objet fournie.
        // L'ID doit être fourni par l'appelant (ImportFacade.GenererIDUnique()).
        public Participant CreateParticipant(int id)
        {
            return new Participant(
                id,
                Grade ?? string.Empty,
                Prenom ?? string.Empty,
                Nom ?? string.Empty,
                Service ?? string.Empty,
                Fonction ?? string.Empty
            );
        }
    }
}