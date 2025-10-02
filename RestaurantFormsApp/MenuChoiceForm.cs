using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestaurantFormsApp
{
    public partial class MenuChoiceForm : Form
    {
        public MenuChoiceForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddForm addForm = new AddForm();
            addForm.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ShowEverythingInTheTablesForm showEverythingInTheTablesForm = new ShowEverythingInTheTablesForm();
            showEverythingInTheTablesForm.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FormForUpdateAndDelete formForUpdateAndDelete = new FormForUpdateAndDelete();
            formForUpdateAndDelete.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            FormForSelectQueueries formForSelectQueueries = new FormForSelectQueueries();
            formForSelectQueueries.Show();
            this.Hide();
        }
    }
}
