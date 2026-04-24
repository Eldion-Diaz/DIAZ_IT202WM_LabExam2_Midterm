using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DIAZ_IT202WM_LabExam2_Midterm
{
    public partial class Form1 : Form
    {
        int qty;
        double price, discount_amt, discounted_amt;

        public Form1()
        {
            displayTxtbox();
            quantityTxtbox();
            InitializeComponent();
        }
        // Display item name and price
        private void displayTxtbox(string itemname, string price)
        {
            itemnameTxtbox.Text = itemname;
            priceTxtbox.Text = price;
        }

        // Clear quantity
        private void quantityTxtbox()
        {
            qtyTxtbox.Clear();
            qtyTxtbox.Focus();
        }

        // Convert inputs
        private void quantity_price_Convert()
        {
            qty = Convert.ToInt32(qtyTxtbox.Text);
            price = Convert.ToDouble(priceTxtbox.Text);
        }

        // Compute result
        private void computation_Formula_and_DisplayData()
        {
            discounted_amt = (qty * price) - discount_amt;
            discounttxtbox.Text = discount_amt.ToString("n");
            discountedtxtbox.Text = discounted_amt.ToString("n");
        }

        // Set values (for checkbox)
        public void item_priceValue(string itemname, string price)
        {
            itemnameTxtbox.Text = itemname;
            priceTxtbox.Text = price;
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal A", "90.50");
            quantityTxtbox();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal B", "120.50");
            quantityTxtbox();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal C", "88.50");
            quantityTxtbox();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal D", "100.50");
            quantityTxtbox();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal 1", "95.00");
            quantityTxtbox();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal 2", "120.50");
            quantityTxtbox();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal 3", "120.50");
            quantityTxtbox();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal 4", "120.50");
            quantityTxtbox();
        }

        private void pictureBox16_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal Solo A", "190.50");
            quantityTxtbox();
        }

        private void pictureBox15_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal Combo D", "220.50");
            quantityTxtbox();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal Combo A", "120.50");
            quantityTxtbox();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal Budget A", "110");
            quantityTxtbox();
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal Solo A", "190.50");
            quantityTxtbox();
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal Double A", "220.50");
            quantityTxtbox();
        }

        private void pictureBox13_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal Couple A", "100.99");
            quantityTxtbox();
        }

        private void pictureBox14_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal Friend A", "129.70");
            quantityTxtbox();
        }

        private void pictureBox17_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal Double A", "220.50");
            quantityTxtbox();
        }

        private void pictureBox18_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal Couple A", "100.99");
            quantityTxtbox();
        }

        private void pictureBox19_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal Friend A", "129.70");
            quantityTxtbox();
        }

        private void pictureBox20_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal Combo D", "220.50");
            quantityTxtbox();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
