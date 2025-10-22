namespace SpeechToText
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnKayitBaslatDurdur = new System.Windows.Forms.Button();
            this.txtSonuc = new System.Windows.Forms.TextBox();
            this.lblDurum = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnKayitBaslatDurdur
            // 
            this.btnKayitBaslatDurdur.Location = new System.Drawing.Point(12, 378);
            this.btnKayitBaslatDurdur.Name = "btnKayitBaslatDurdur";
            this.btnKayitBaslatDurdur.Size = new System.Drawing.Size(151, 60);
            this.btnKayitBaslatDurdur.TabIndex = 0;
            this.btnKayitBaslatDurdur.Text = "Kaydı Başlat";
            this.btnKayitBaslatDurdur.UseVisualStyleBackColor = true;
            this.btnKayitBaslatDurdur.Click += new System.EventHandler(this.btnKayitBaslatDurdur_Click);
            // 
            // txtSonuc
            // 
            this.txtSonuc.Location = new System.Drawing.Point(169, 214);
            this.txtSonuc.Multiline = true;
            this.txtSonuc.Name = "txtSonuc";
            this.txtSonuc.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSonuc.Size = new System.Drawing.Size(619, 224);
            this.txtSonuc.TabIndex = 1;
            this.txtSonuc.TextChanged += new System.EventHandler(this.txtSonuc_TextChanged);
            // 
            // lblDurum
            // 
            this.lblDurum.AutoSize = true;
            this.lblDurum.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDurum.Location = new System.Drawing.Point(438, 229);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(50, 20);
            this.lblDurum.TabIndex = 2;
            this.lblDurum.Text = "Hazır.";
            this.lblDurum.Click += new System.EventHandler(this.lblDurum_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblDurum);
            this.Controls.Add(this.txtSonuc);
            this.Controls.Add(this.btnKayitBaslatDurdur);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnKayitBaslatDurdur;
        private System.Windows.Forms.TextBox txtSonuc;
        private System.Windows.Forms.Label lblDurum;
    }
}

