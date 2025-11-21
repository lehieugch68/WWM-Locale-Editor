namespace WWM_Locale_Editor
{
    partial class MainForm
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
            this.btnSelectLocaleFile = new System.Windows.Forms.Button();
            this.textBoxLocaleFile = new System.Windows.Forms.TextBox();
            this.labelLocaleFile = new System.Windows.Forms.Label();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnReimport = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnSelectLocaleFile
            // 
            this.btnSelectLocaleFile.Location = new System.Drawing.Point(12, 44);
            this.btnSelectLocaleFile.Name = "btnSelectLocaleFile";
            this.btnSelectLocaleFile.Size = new System.Drawing.Size(75, 23);
            this.btnSelectLocaleFile.TabIndex = 0;
            this.btnSelectLocaleFile.Text = "Select";
            this.btnSelectLocaleFile.UseVisualStyleBackColor = true;
            this.btnSelectLocaleFile.Click += new System.EventHandler(this.btnSelectLocaleFile_Click);
            // 
            // textBoxLocaleFile
            // 
            this.textBoxLocaleFile.Location = new System.Drawing.Point(93, 46);
            this.textBoxLocaleFile.Name = "textBoxLocaleFile";
            this.textBoxLocaleFile.ReadOnly = true;
            this.textBoxLocaleFile.Size = new System.Drawing.Size(379, 20);
            this.textBoxLocaleFile.TabIndex = 1;
            // 
            // labelLocaleFile
            // 
            this.labelLocaleFile.Location = new System.Drawing.Point(12, 20);
            this.labelLocaleFile.Name = "labelLocaleFile";
            this.labelLocaleFile.Size = new System.Drawing.Size(100, 23);
            this.labelLocaleFile.TabIndex = 2;
            this.labelLocaleFile.Text = "Locale File";
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(12, 93);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(220, 60);
            this.btnExport.TabIndex = 3;
            this.btnExport.Text = "Export Text";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // btnReimport
            // 
            this.btnReimport.Location = new System.Drawing.Point(252, 93);
            this.btnReimport.Name = "btnReimport";
            this.btnReimport.Size = new System.Drawing.Size(220, 60);
            this.btnReimport.TabIndex = 4;
            this.btnReimport.Text = "Re-Import Text";
            this.btnReimport.UseVisualStyleBackColor = true;
            this.btnReimport.Click += new System.EventHandler(this.btnReimport_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 191);
            this.Controls.Add(this.btnReimport);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.labelLocaleFile);
            this.Controls.Add(this.textBoxLocaleFile);
            this.Controls.Add(this.btnSelectLocaleFile);
            this.Name = "MainForm";
            this.Text = "Where Winds Meet - Locale Extractor";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSelectLocaleFile;
        private System.Windows.Forms.TextBox textBoxLocaleFile;
        private System.Windows.Forms.Label labelLocaleFile;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnReimport;
    }
}

