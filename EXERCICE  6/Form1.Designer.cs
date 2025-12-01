namespace EXERCICE__6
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
            this.radioRouge = new System.Windows.Forms.RadioButton();
            this.radioVert = new System.Windows.Forms.RadioButton();
            this.radioBleu = new System.Windows.Forms.RadioButton();
            this.SuspendLayout();
            // 
            // radioRouge
            // 
            this.radioRouge.AutoSize = true;
            this.radioRouge.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioRouge.Location = new System.Drawing.Point(272, 42);
            this.radioRouge.Name = "radioRouge";
            this.radioRouge.Size = new System.Drawing.Size(111, 20);
            this.radioRouge.TabIndex = 0;
            this.radioRouge.TabStop = true;
            this.radioRouge.Text = "radio Rouge";
            this.radioRouge.UseVisualStyleBackColor = true;
            this.radioRouge.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // radioVert
            // 
            this.radioVert.AutoSize = true;
            this.radioVert.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioVert.Location = new System.Drawing.Point(272, 88);
            this.radioVert.Name = "radioVert";
            this.radioVert.Size = new System.Drawing.Size(93, 20);
            this.radioVert.TabIndex = 1;
            this.radioVert.TabStop = true;
            this.radioVert.Text = "radio Vert";
            this.radioVert.UseVisualStyleBackColor = true;
            this.radioVert.CheckedChanged += new System.EventHandler(this.radioVert_CheckedChanged);
            // 
            // radioBleu
            // 
            this.radioBleu.AutoSize = true;
            this.radioBleu.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioBleu.Location = new System.Drawing.Point(272, 141);
            this.radioBleu.Name = "radioBleu";
            this.radioBleu.Size = new System.Drawing.Size(96, 20);
            this.radioBleu.TabIndex = 2;
            this.radioBleu.TabStop = true;
            this.radioBleu.Text = "radio Bleu";
            this.radioBleu.UseVisualStyleBackColor = true;
            this.radioBleu.CheckedChanged += new System.EventHandler(this.radioBleu_CheckedChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.ControlBox = false;
            this.Controls.Add(this.radioBleu);
            this.Controls.Add(this.radioVert);
            this.Controls.Add(this.radioRouge);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton radioRouge;
        private System.Windows.Forms.RadioButton radioVert;
        private System.Windows.Forms.RadioButton radioBleu;
    }
}

