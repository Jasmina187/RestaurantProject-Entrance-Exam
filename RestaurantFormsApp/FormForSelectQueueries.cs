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
    public partial class FormForSelectQueueries : Form
    {
        public FormForSelectQueueries()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            RestaurantController controller = new RestaurantController();
            if (comboBox1.SelectedIndex == 0)
            {
                listBox2.Items.Clear();
                string email = textBox1.Text;
                foreach (var item in controller.GetCustomerByEmail(email))
                {
                    listBox2.Items.Add(item);
                }
                textBox1.Clear();
                textBox2.Clear();

            }
            else if (comboBox1.SelectedIndex == 1)
            {
                listBox2.Items.Clear();
                int customerId = int.Parse(textBox1.Text);
                foreach (var item in controller.GetCustomerFavorites(customerId))
                {
                    listBox2.Items.Add(item);
                }
                textBox1.Clear();
                textBox2.Clear();
            }
            else if (comboBox1.SelectedIndex == 2)
            {
                listBox2.Items.Clear();
                foreach (var item in controller.GetMenuWithAllergens())
                {
                    listBox2.Items.Add(item);
                }
                textBox1.Clear();
                textBox2.Clear();
            }
            else if (comboBox1.SelectedIndex == 3)
            {
                listBox2.Items.Clear();
                foreach (var item in controller.GetAllOrdersWithCustomersAndEmployees())
                {
                    listBox2.Items.Add(item);
                }
                textBox1.Clear();
                textBox2.Clear();
            }
            else if (comboBox1.SelectedIndex == 4)
            {
                listBox2.Items.Clear();
                int tableId = int.Parse(textBox1.Text);
                foreach (var item in controller.GetOrdersByTableId(tableId))
                {
                    listBox2.Items.Add(item);
                }
                textBox1.Clear();
                textBox2.Clear();
            }
            else if (comboBox1.SelectedIndex == 5)
            {
                listBox2.Items.Clear();
                foreach (var item in controller.GetCustomersWithOrders())
                {
                    listBox2.Items.Add(item);
                }
                textBox1.Clear();
                textBox2.Clear();
            }
            else if (comboBox1.SelectedIndex == 6)
            {
                listBox2.Items.Clear();
                foreach (var item in controller.GetEmployeesWithOrders())
                {
                    listBox2.Items.Add(item);
                }
                textBox1.Clear();
                textBox2.Clear();
            }
            else if (comboBox1.SelectedIndex == 7)
            {
                listBox2.Items.Clear();
                decimal minTotalAmount = decimal.Parse(textBox1.Text);
                foreach (var item in controller.GetHighPayingCustomers(minTotalAmount))
                {
                    listBox2.Items.Add(item);
                }
                textBox1.Clear();
                textBox2.Clear();
            }
            else if (comboBox1.SelectedIndex == 8)
            {
                listBox2.Items.Clear();
                string allergenName = textBox1.Text;
                foreach (var item in controller.GetDishesByAllergen(allergenName))
                {
                    listBox2.Items.Add(item);
                }
                textBox1.Clear();
                textBox2.Clear();
            }
            else if (comboBox1.SelectedIndex == 9)
            {
                listBox2.Items.Clear();
                decimal minPrice = decimal.Parse(textBox1.Text);
                foreach (var item in controller.GetExpensiveDishes(minPrice))
                {
                    listBox2.Items.Add(item);
                }
                textBox1.Clear();
                textBox2.Clear();
            }

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {


            if (comboBox1.SelectedIndex == 0)
            {
                textBox1.Show();
                textBox2.Show();
                textBox2.Text = "Въведете имейл на клиент: ";
            }
            else if (comboBox1.SelectedIndex == 1)
            {
                textBox1.Show();
                textBox2.Show();
                textBox2.Text = "Въведете Id на клиент: ";
            }
            else if (comboBox1.SelectedIndex == 2)
            {
                textBox1.Hide();
                textBox2.Hide();
                listBox2.Items.Clear();
            }
            else if (comboBox1.SelectedIndex == 3)
            {
                textBox1.Hide();
                textBox2.Hide();
                listBox2.Items.Clear();
            }
            else if (comboBox1.SelectedIndex == 4)
            {
                textBox1.Show();
                textBox2.Show();
                textBox2.Text = "Въведете Id на маса : ";
            }
            else if (comboBox1.SelectedIndex == 5)
            {
                textBox1.Hide();
                textBox2.Hide();
                listBox2.Items.Clear();
            }
            else if (comboBox1.SelectedIndex == 6)
            {
                textBox1.Hide();
                textBox2.Hide();
                listBox2.Items.Clear();
            }
            else if (comboBox1.SelectedIndex == 7)
            {
                textBox1.Show();
                textBox2.Show();
                textBox2.Text = "Въведете крайната минимална сума : ";
            }
            else if (comboBox1.SelectedIndex == 8)
            {
                textBox1.Show();
                textBox2.Show();
                textBox2.Text = "Въведете името на алерген : ";
            }
            else if (comboBox1.SelectedIndex == 9)
            {
                textBox1.Show();
                textBox2.Show();
                textBox2.Text = "Въведете минимална цена на ястие : ";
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
