namespace sposta_label
{
    partial class Form1
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnSu = new System.Windows.Forms.Button();
            this.btnSx = new System.Windows.Forms.Button();
            this.btnGiu = new System.Windows.Forms.Button();
            this.btnDx = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnSu
            // 
            this.btnSu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnSu.Location = new System.Drawing.Point(777, 349);
            this.btnSu.Name = "btnSu";
            this.btnSu.Size = new System.Drawing.Size(20, 20);
            this.btnSu.TabIndex = 1;
            this.btnSu.Text = "^";
            this.btnSu.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnSu.UseVisualStyleBackColor = true;
            this.btnSu.Visible = false;
            this.btnSu.Click += new System.EventHandler(this.btnSu_Click);
            // 
            // btnSx
            // 
            this.btnSx.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.btnSx.Location = new System.Drawing.Point(777, 375);
            this.btnSx.Name = "btnSx";
            this.btnSx.Size = new System.Drawing.Size(20, 20);
            this.btnSx.TabIndex = 2;
            this.btnSx.Text = "<";
            this.btnSx.UseVisualStyleBackColor = true;
            this.btnSx.Visible = false;
            this.btnSx.Click += new System.EventHandler(this.btnSx_Click);
            // 
            // btnGiu
            // 
            this.btnGiu.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F);
            this.btnGiu.Location = new System.Drawing.Point(777, 427);
            this.btnGiu.Name = "btnGiu";
            this.btnGiu.Size = new System.Drawing.Size(20, 20);
            this.btnGiu.TabIndex = 3;
            this.btnGiu.Text = "V";
            this.btnGiu.UseVisualStyleBackColor = true;
            this.btnGiu.Visible = false;
            this.btnGiu.Click += new System.EventHandler(this.btnGiu_Click);
            // 
            // btnDx
            // 
            this.btnDx.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.btnDx.Location = new System.Drawing.Point(777, 401);
            this.btnDx.Name = "btnDx";
            this.btnDx.Size = new System.Drawing.Size(20, 20);
            this.btnDx.TabIndex = 4;
            this.btnDx.Text = ">";
            this.btnDx.UseVisualStyleBackColor = true;
            this.btnDx.Visible = false;
            this.btnDx.Click += new System.EventHandler(this.btnDx_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label1.Location = new System.Drawing.Point(369, 208);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 22);
            this.label1.TabIndex = 0;
            this.label1.Text = "Sirtoli";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label2.Location = new System.Drawing.Point(440, 208);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 22);
            this.label2.TabIndex = 5;
            this.label2.Text = "label2";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnDx);
            this.Controls.Add(this.btnGiu);
            this.Controls.Add(this.btnSx);
            this.Controls.Add(this.btnSu);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Form1_KeyPress);
            this.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.Form1_PreviewKeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnSu;
        private System.Windows.Forms.Button btnSx;
        private System.Windows.Forms.Button btnGiu;
        private System.Windows.Forms.Button btnDx;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}

