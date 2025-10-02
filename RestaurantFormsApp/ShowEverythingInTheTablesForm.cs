using Restaurant.Core.Controllers;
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
    public partial class ShowEverythingInTheTablesForm : Form
    {
        public ShowEverythingInTheTablesForm()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            RestaurantController controller = new RestaurantController();
            if (comboBox1.SelectedIndex == 4)
            {
                listBox1.Items.Clear();
                foreach (var item in controller.AllAllergens())
                {
                    listBox1.Items.Add(item);
                }
            }
            else if (comboBox1.SelectedIndex == 7)
            {
                listBox1.Items.Clear();
                foreach (var item in controller.AllCustomerFavorites())
                {
                    listBox1.Items.Add(item);
                }
            }
            else if (comboBox1.SelectedIndex == 3)
            {
                listBox1.Items.Clear();
                foreach (var item in controller.AllCustomerOrders())
                {
                    listBox1.Items.Add(item);
                }
            }
            else if (comboBox1.SelectedIndex == 1)
            {
                listBox1.Items.Clear();
                foreach (var item in controller.AllCustomers())
                {
                    listBox1.Items.Add(item);
                }
            }
            else if (comboBox1.SelectedIndex == 5)
            {
                listBox1.Items.Clear();
                foreach (var item in controller.AllDish())
                {
                    listBox1.Items.Add(item);
                }
            }
            else if (comboBox1.SelectedIndex == 0)
            {
                listBox1.Items.Clear();
                foreach (var item in controller.AllEmployees())
                {
                    listBox1.Items.Add(item);
                }
            }
            else if (comboBox1.SelectedIndex == 6)
            {
                listBox1.Items.Clear();
                foreach (var item in controller.AllMenu())
                {
                    listBox1.Items.Add(item);
                }
            }
            else if (comboBox1.SelectedIndex == 2)
            {
                listBox1.Items.Clear();
                foreach (var item in controller.AllTables())
                {
                    listBox1.Items.Add(item);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MenuChoiceForm menuChoiceForm = new MenuChoiceForm();
            menuChoiceForm.Show();
            this.Hide();
        }
    }
}
