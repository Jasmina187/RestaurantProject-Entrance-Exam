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
    public partial class AddForm : Form
    {
        public AddForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            RestaurantController controller = new RestaurantController();

            if (comboBox1.SelectedIndex == 0)
            {
                listBox2.Items.Clear();
                controller.AddCustomers();
                listBox2.Items.Add("Успешно добавени клиенти в ресторанта!");
            }
            else if (comboBox1.SelectedIndex == 1)
            {
                listBox2.Items.Clear();
                controller.AddEmployees();
                listBox2.Items.Add("Успешно добавени служители в ресторанта!");
            }
            else if (comboBox1.SelectedIndex == 2)
            {
                listBox2.Items.Clear();
                controller.AddTables();
                listBox2.Items.Add("Успешно добавени маси в ресторанта!");
            }
            else if (comboBox1.SelectedIndex == 3)
            {
                listBox2.Items.Clear();
                controller.AddCustomerOrders();
                listBox2.Items.Add("Успешно добавени поръчки на клиента в ресторанта!");
            }
            else if (comboBox1.SelectedIndex == 4)
            {
                listBox2.Items.Clear();
                controller.AddAllergens();
                listBox2.Items.Add("Успешно добавени алергени в ресторанта!");
            }
            else if (comboBox1.SelectedIndex == 5)
            {
                listBox2.Items.Clear();
                controller.AddDish();
                listBox2.Items.Add("Успешно добавени ястия в ресторанта!");
            }
            else if (comboBox1.SelectedIndex == 6)
            {
                listBox2.Items.Clear();
                controller.AddMenu();
                listBox2.Items.Add("Успешно добавено меню в ресторанта!");
            }
            else if (comboBox1.SelectedIndex == 7)
            {
                listBox2.Items.Clear();
                controller.AddCustomerFavorites();
                listBox2.Items.Add("Успешно добавени любими ястия на клиента!");
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            MenuChoiceForm menuChoiceForm = new MenuChoiceForm();
            menuChoiceForm.Show();
            this.Hide();
        }
    }

}
