using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;

namespace WWM_Locale_Editor
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnSelectLocaleFile_Click(object sender, EventArgs e)
        {
            string filePath = DialogHelper.FileBrowser("translate_words_map_en", "All files (*.*)|*.*");
            if (!string.IsNullOrEmpty(filePath))
            {
                textBoxLocaleFile.Text = filePath;
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            var inputFile = textBoxLocaleFile.Text;
            if (string.IsNullOrEmpty(inputFile)) return;
            string saveFile = DialogHelper.SaveFile(Path.GetFileName(inputFile), "CSV files (*.csv)|*.csv|All files (*.*)|*.*");
            if (!string.IsNullOrEmpty(saveFile))
            {
                var data = WWMLocale.Extract(inputFile);
                File.WriteAllBytes(saveFile, data);
            }
        }

        private void btnReimport_Click(object sender, EventArgs e)
        {
            var inputFile = textBoxLocaleFile.Text;
            if (string.IsNullOrEmpty(inputFile)) return;
            string csvFile = DialogHelper.FileBrowser(Path.GetFileName(inputFile), "CSV files (*.csv)|*.csv|All files (*.*)|*.*");
            if (!string.IsNullOrEmpty(csvFile))
            {
                string saveFile = DialogHelper.SaveFile(Path.GetFileName(inputFile) + "_new", "All files (*.*)|*.*");
                if (!string.IsNullOrEmpty(saveFile))
                {
                    var data = WWMLocale.ReImport(inputFile, csvFile);
                    File.WriteAllBytes(saveFile, data);
                }
            }
        }
    }
}
