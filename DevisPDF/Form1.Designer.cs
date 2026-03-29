namespace DevisPDF
{
    partial class Form1
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.mesInfos = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.client = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.titre = new System.Windows.Forms.TextBox();
            this.produitNom = new System.Windows.Forms.TextBox();
            this.produitLabel = new System.Windows.Forms.Label();
            this.prix = new System.Windows.Forms.TextBox();
            this.prixLabel = new System.Windows.Forms.Label();
            this.quantite = new System.Windows.Forms.TextBox();
            this.QuantiteLabel = new System.Windows.Forms.Label();
            this.boutonGen = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Bernard MT Condensed", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(333, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(246, 47);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nouveau DEVIS";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // mesInfos
            // 
            this.mesInfos.Location = new System.Drawing.Point(35, 117);
            this.mesInfos.Multiline = true;
            this.mesInfos.Name = "mesInfos";
            this.mesInfos.Size = new System.Drawing.Size(220, 94);
            this.mesInfos.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(31, 94);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(134, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Vos coordonnées";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(468, 139);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(154, 20);
            this.label3.TabIndex = 4;
            this.label3.Text = "Coordonnées clients";
            // 
            // client
            // 
            this.client.Location = new System.Drawing.Point(472, 162);
            this.client.Multiline = true;
            this.client.Name = "client";
            this.client.Size = new System.Drawing.Size(310, 94);
            this.client.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(31, 307);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(102, 20);
            this.label4.TabIndex = 5;
            this.label4.Text = "Titre du devis";
            // 
            // titre
            // 
            this.titre.Location = new System.Drawing.Point(35, 330);
            this.titre.Name = "titre";
            this.titre.Size = new System.Drawing.Size(389, 26);
            this.titre.TabIndex = 6;
            // 
            // produitNom
            // 
            this.produitNom.Location = new System.Drawing.Point(35, 403);
            this.produitNom.Name = "produitNom";
            this.produitNom.Size = new System.Drawing.Size(271, 26);
            this.produitNom.TabIndex = 8;
            // 
            // produitLabel
            // 
            this.produitLabel.AutoSize = true;
            this.produitLabel.Location = new System.Drawing.Point(31, 380);
            this.produitLabel.Name = "produitLabel";
            this.produitLabel.Size = new System.Drawing.Size(117, 20);
            this.produitLabel.TabIndex = 7;
            this.produitLabel.Text = "Nom du produit";
            // 
            // prix
            // 
            this.prix.Location = new System.Drawing.Point(328, 403);
            this.prix.Name = "prix";
            this.prix.Size = new System.Drawing.Size(271, 26);
            this.prix.TabIndex = 10;
            // 
            // prixLabel
            // 
            this.prixLabel.AutoSize = true;
            this.prixLabel.Location = new System.Drawing.Point(324, 380);
            this.prixLabel.Name = "prixLabel";
            this.prixLabel.Size = new System.Drawing.Size(34, 20);
            this.prixLabel.TabIndex = 9;
            this.prixLabel.Text = "Prix";
            // 
            // quantite
            // 
            this.quantite.Location = new System.Drawing.Point(620, 403);
            this.quantite.Name = "quantite";
            this.quantite.Size = new System.Drawing.Size(274, 26);
            this.quantite.TabIndex = 12;
            // 
            // QuantiteLabel
            // 
            this.QuantiteLabel.AutoSize = true;
            this.QuantiteLabel.Location = new System.Drawing.Point(616, 380);
            this.QuantiteLabel.Name = "QuantiteLabel";
            this.QuantiteLabel.Size = new System.Drawing.Size(70, 20);
            this.QuantiteLabel.TabIndex = 11;
            this.QuantiteLabel.Text = "Quantité";
            // 
            // boutonGen
            // 
            this.boutonGen.Font = new System.Drawing.Font("Impact", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.boutonGen.Location = new System.Drawing.Point(294, 487);
            this.boutonGen.Name = "boutonGen";
            this.boutonGen.Size = new System.Drawing.Size(338, 90);
            this.boutonGen.TabIndex = 13;
            this.boutonGen.Text = "Générer le DEVIS";
            this.boutonGen.UseVisualStyleBackColor = true;
            this.boutonGen.Click += new System.EventHandler(this.boutonGen_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(951, 667);
            this.Controls.Add(this.boutonGen);
            this.Controls.Add(this.quantite);
            this.Controls.Add(this.QuantiteLabel);
            this.Controls.Add(this.prix);
            this.Controls.Add(this.prixLabel);
            this.Controls.Add(this.produitNom);
            this.Controls.Add(this.produitLabel);
            this.Controls.Add(this.titre);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.client);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.mesInfos);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Devis PDF generator";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox mesInfos;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox client;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox titre;
        private System.Windows.Forms.TextBox produitNom;
        private System.Windows.Forms.Label produitLabel;
        private System.Windows.Forms.TextBox prix;
        private System.Windows.Forms.Label prixLabel;
        private System.Windows.Forms.TextBox quantite;
        private System.Windows.Forms.Label QuantiteLabel;
        private System.Windows.Forms.Button boutonGen;
    }
}

