namespace Projet
{
    partial class ListeEditionForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvEdition;
        private System.Windows.Forms.Button btnEnregistrerListe;
        private System.Windows.Forms.Button btnChargerListe;
        private System.Windows.Forms.Label lblInstruction;
        private System.Windows.Forms.DateTimePicker dtpDateReunion;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvEdition = new System.Windows.Forms.DataGridView();
            this.btnEnregistrerListe = new System.Windows.Forms.Button();
            this.btnChargerListe = new System.Windows.Forms.Button();
            this.lblInstruction = new System.Windows.Forms.Label();
            this.dtpDateReunion = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEdition)).BeginInit();
            this.SuspendLayout();

            // Configuration du DateTimePicker
            this.dtpDateReunion.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateReunion.Location = new System.Drawing.Point(510, 8); // À côté du bouton charger
            this.dtpDateReunion.Size = new System.Drawing.Size(120, 25);
            this.dtpDateReunion.Name = "dtpDateReunion";

            this.Controls.Add(this.dtpDateReunion);



            // Boutons de chargement (visibles dans l'onglet Éditer)
            this.btnChargerListe.Location = new System.Drawing.Point(380, 5);
            this.btnChargerListe.Size = new System.Drawing.Size(120, 30);
            this.btnChargerListe.Text = "Charger";
            this.btnChargerListe.Click += new System.EventHandler(this.btnChargerListe_Click);

            this.Controls.Add(this.btnChargerListe);

            // lblInstruction
            this.lblInstruction.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblInstruction.Height = 40;
            this.lblInstruction.Text = "Cochez les participants présents pour cette réunion :";
            this.lblInstruction.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblInstruction.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);

            // dgvEdition
            this.dgvEdition.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEdition.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvEdition.Location = new System.Drawing.Point(0, 40);
            this.dgvEdition.Name = "dgvEdition";
            this.dgvEdition.Size = new System.Drawing.Size(800, 350);
            this.dgvEdition.AllowUserToAddRows = false;
            // IMPORTANT : Abonnement à l'événement pour la checkbox
            this.dgvEdition.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvEdition_CurrentCellDirtyStateChanged);

            // btnEnregistrerListe
            this.btnEnregistrerListe.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnEnregistrerListe.Height = 50;
            this.btnEnregistrerListe.Text = "ENREGISTRER LA LISTE DE RÉUNION (EXCEL)";
            this.btnEnregistrerListe.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnEnregistrerListe.BackColor = System.Drawing.Color.LimeGreen;
            this.btnEnregistrerListe.Click += new System.EventHandler(this.btnEnregistrerListe_Click);

            // ListeEditionForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvEdition);
            this.Controls.Add(this.lblInstruction);
            this.Controls.Add(this.btnEnregistrerListe);
            this.Name = "ListeEditionForm";
            this.Text = "Sélection des participants à la réunion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;

            ((System.ComponentModel.ISupportInitialize)(this.dgvEdition)).EndInit();
            this.ResumeLayout(false);
        }
    }
}