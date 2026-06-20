using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LabWork13_Kunev_Anton.DBContext;

namespace LabWork13_Kunev_Anton
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            FormAddUsers form = new FormAddUsers();
            form.ShowDialog();
            LoadUsers();
        }

        private void LoadUsers()
        {
            using (Model1 model = new Model1())
            {
                dataGridView1.DataSource = model.Users.ToList();
            }
        }
    }
}

