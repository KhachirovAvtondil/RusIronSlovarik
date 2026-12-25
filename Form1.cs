using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RusIronSlovarik
{
    public partial class FormDictionery : Form
    {
        private Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private TextBox lastFocusedTextBox = null;

        public FormDictionery()
        {
            InitializeComponent();
            
            
        }
       

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void FormDictionery_Load(object sender, EventArgs e)
        {

        }

        private void buttonAddӕ_Click(object sender, EventArgs e)
        {
            TextBox target = textBoxRussianword;

            if (this.ActiveControl == textBoxRussianword)
                target = textBoxRussianword;
            else if (this.ActiveControl == textBoxSearch)
                target = textBoxSearch;

            int pos = target.SelectionStart;
            target.Text = target.Text.Insert(pos, "ӕ");
            target.Focus();
            target.SelectionStart = pos + 1;
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
          
            
        }
    }
}
