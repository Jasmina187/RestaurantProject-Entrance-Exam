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
    public partial class FormForUpdateAndDelete : Form
    {
        public FormForUpdateAndDelete()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 5)
            {
                textBox1.Text = "Въведете позиция на служител: ";
                textBox3.Text = "Въведете нова позиция на служител: ";
            }
            else if (comboBox1.SelectedIndex == 4)
            {
                textBox1.Text = "Въведете цена на ястие от менюто: ";
                textBox3.Text = "Въведете нова цена на ястие от менюто : ";
            }
            else if (comboBox1.SelectedIndex == 3)
            {
                textBox1.Text = "Въведете имейл  на клиент: ";
                textBox3.Text = "Въведете нов имейл  на клиент: ";
            }
            else if (comboBox1.SelectedIndex == 0)
            {
                textBox3.Hide();
                textBox4.Hide();
                textBox1.Text = "Въведете ID за изтриване: ";
            }
            else if (comboBox1.SelectedIndex == 1)
            {
                textBox3.Hide();
                textBox4.Hide();
                textBox1.Text = "Въведете ID за изтриване: ";
            }
            else if (comboBox1.SelectedIndex == 2)
            {
                textBox3.Hide();
                textBox4.Hide();
                textBox1.Text = "Въведете ID за изтриване: ";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MenuChoiceForm menuChoiceForm = new MenuChoiceForm();
            menuChoiceForm.Show();
            this.Hide();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            RestaurantController controller = new RestaurantController();
            if (comboBox1.SelectedIndex == 0)
            {
                listBox2.Items.Clear();
                textBox3.Hide();
                textBox4.Hide();
                textBox1.Text = "Въведете ID за изтриване: ";
                int customerid = int.Parse(textBox2.Text);
                controller.RemoveCustomer(customerid);
                listBox2.Text = "Успешно изтрит клиент!";
            }
            else if (comboBox1.SelectedIndex == 1)
            {
                listBox2.Items.Clear();
                textBox3.Hide();
                textBox4.Hide();
                textBox1.Text = "Въведете ID за изтриване: ";
                int employeeid = int.Parse(textBox2.Text);
                controller.RemoveEmployee(employeeid);
                listBox2.Text = "Успешно изтрит служител!";
            }
            else if (comboBox1.SelectedIndex == 2)
            {
                listBox2.Items.Clear();
                textBox3.Hide();
                textBox4.Hide();
                textBox1.Text = "Въведете ID за изтриване: ";
                int tableid = int.Parse(textBox2.Text);
                controller.RemoveTable(tableid);
                listBox2.Text = "Успешно изтрита маса!";
            }
            else if (comboBox1.SelectedIndex == 3)
            {
                listBox2.Items.Clear();
                textBox1.Text = "Въведете имейл  на клиент: ";
                string email = textBox2.Text;
                textBox3.Text = "Въведете нов имейл  на клиент: ";
                string newemail = textBox4.Text;
                controller.UpdateCustomer(email, newemail);
                textBox2.Clear();
                textBox4.Clear();
                listBox2.Text = "Успешно актуализиран клиент!";
            }
            else if (comboBox1.SelectedIndex == 4)
            {
                listBox2.Items.Clear();
                textBox1.Text = "Въведете цена на ястие от менюто: ";
                decimal priceofthedish = decimal.Parse(textBox2.Text);
                textBox3.Text = "Въведете нова цена на ястие от менюто : ";
                decimal newpriceofthedish = decimal.Parse(textBox4.Text);
                controller.UpdateDish(priceofthedish, newpriceofthedish);
                listBox2.Text = "Успешно актуализирано ястие!";
            }
            else if (comboBox1.SelectedIndex == 5)
            {
                listBox2.Items.Clear();
                textBox1.Text = "Въведете позиция на служител:";
                string position = textBox2.Text;
                textBox3.Text = "Въведете нова позиция на служител: ";
                string newposition = textBox4.Text;
                controller.UpdateEmployee(position, newposition);
                textBox2.Clear();
                textBox4.Clear();
                listBox2.Text = "Успешно актуализиран служител!";
            }
        }

        private void FormForUpdateAndDelete_Load(object sender, EventArgs e)
        {

        }

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
