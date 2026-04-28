namespace Projet
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // Déclaration des contrôles
        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Button btnAjouterParticipant;
        private System.Windows.Forms.Button btnSupprimerParticipant;
        private System.Windows.Forms.Button btnOuvrirEdition;
        private System.Windows.Forms.DataGridView dgvParticipants;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblStatut;
        private System.Windows.Forms.Label lblTitre;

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
            this.components = new System.ComponentModel.Container();
            this.panelMenu = new System.Windows.Forms.Panel();

            




            this.dgvParticipants = new System.Windows.Forms.DataGridView();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblStatut = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblTitre = new System.Windows.Forms.Label();

            this.dgvParticipants.Dock = System.Windows.Forms.DockStyle.Fill;

          
                    
            ((System.ComponentModel.ISupportInitialize)(this.dgvParticipants)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();

            // lblTitre (en-tête simple)
            this.lblTitre.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitre.Height = 48;
            this.lblTitre.Text = "Générateur de Chevalets";
            this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitre.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);

            // panelMenu (gauche)
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Width = 200;
            this.panelMenu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

           

            // Boutons d'édition (visibles dans l'onglet Éditer)
            this.btnAjouterParticipant = new System.Windows.Forms.Button();
            this.btnSupprimerParticipant = new System.Windows.Forms.Button();

            this.btnAjouterParticipant.Location = new System.Drawing.Point(250, 10);
            this.btnAjouterParticipant.Size = new System.Drawing.Size(120, 30);
            this.btnAjouterParticipant.Text = "Ajouter";
            this.btnAjouterParticipant.Click += new System.EventHandler(this.BtnAjouter_Click);

            this.btnSupprimerParticipant.Location = new System.Drawing.Point(380, 10);
            this.btnSupprimerParticipant.Size = new System.Drawing.Size(120, 30);
            this.btnSupprimerParticipant.Text = "Supprimer";
            this.btnSupprimerParticipant.Click += new System.EventHandler(this.BtnSupprimer_Click);

            this.btnOuvrirEdition = new System.Windows.Forms.Button();
            this.btnOuvrirEdition.Location = new System.Drawing.Point(510, 10); // Placé à côté du bouton Supprimer
            this.btnOuvrirEdition.Size = new System.Drawing.Size(150, 30);
            this.btnOuvrirEdition.Text = "Gérer les réunions";
            this.btnOuvrirEdition.BackColor = System.Drawing.Color.LightSkyBlue; // Optionnel pour le distinguer
            this.btnOuvrirEdition.Click += new System.EventHandler(this.btnOuvrirEdition_Click);

            // Ajouter les boutons au Form
            this.Controls.Add(this.btnAjouterParticipant);
            this.Controls.Add(this.btnSupprimerParticipant);
            this.Controls.Add(this.btnOuvrirEdition);

            // 2. DataGridView (Centre)
            this.dgvParticipants.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvParticipants.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvParticipants.Location = new System.Drawing.Point(200, 0);
            this.dgvParticipants.Size = new System.Drawing.Size(600, 428);
            this.dgvParticipants.TabIndex = 0;
            this.dgvParticipants.AllowUserToAddRows = false;
            this.dgvParticipants.AllowUserToDeleteRows = false;
            this.dgvParticipants.ReadOnly = false;

            // statusStrip1 (bas)
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.lblStatut });
            this.statusStrip1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.statusStrip1.Location = new System.Drawing.Point(0, 428);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(800, 22);

            // lblStatut
            this.lblStatut.Name = "lblStatut";
            this.lblStatut.Size = new System.Drawing.Size(180, 17);
            this.lblStatut.Text = "Prêt. Utilisez le menu principal.";

            // Configuration de la Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvParticipants);
            this.Controls.Add(this.lblTitre);
            this.Controls.Add(this.statusStrip1);
            this.Name = "Form1";
            this.Text = "Générateur de Chevalets";

            ((System.ComponentModel.ISupportInitialize)(this.dgvParticipants)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}