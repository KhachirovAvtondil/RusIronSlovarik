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
            SubscribeToEvents();
            UpdateDictionaryView();
        }
        private void SubscribeToEvents()
        {
            textBoxRussianword.Enter += (s, e) => lastFocusedTextBox = textBoxRussianword;
            textBoxIronWord.Enter += (s, e) => lastFocusedTextBox = textBoxIronWord;
            textBoxSearch.Enter += (s, e) => lastFocusedTextBox = textBoxSearch;

            buttonAdd.Click += ButtonAddAe_Click;
            buttonAdd.Click += ButtonAdd_Click;
            buttonDelete.Click += ButtonDelete_Click;
            textBoxSearch.TextChanged += TextBoxSearch_TextChanged;

            menuSortAsc.Click += MenuSortAsc_Click;
            menuSortDesc.Click += MenuSortDesc_Click;
            menuAbout.Click += MenuAbout_Click;
        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void FormDictionery_Load(object sender, EventArgs e)
        {

        }
    }
}
