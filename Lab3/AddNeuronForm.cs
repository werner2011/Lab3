using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab3
{
    public partial class AddNeuronForm : Form
    {
        public string NeuronName => textName.Text.Trim();
        public string CellType => textTyp.Text.Trim();
        public string BrainRegion => textReg.Text.Trim();
        public string Opis => textDesc.Text.Trim(); 
        
        public AddNeuronForm()
        {
            InitializeComponent();
            AcceptButton = btnOK;
            CancelButton = btnCancel; 
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textName.Text))
            {
                MessageBox.Show("Podaj nazwe neuronu");
                textName.Focus();
                return; 
            }
            if (string.IsNullOrWhiteSpace(textTyp.Text))
            {
                MessageBox.Show("Podaj typ komorki");
                textTyp.Focus();
                return; 
            }
            if (string.IsNullOrWhiteSpace(textReg.Text))
            {
                MessageBox.Show("Podaj region mózgu");
                textReg.Focus();
                return; 
            }
            DialogResult=DialogResult.OK;
            Close(); 
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close(); 
        }
    }
}
