using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PointOfSale
{
    public partial class frmPointOfSale : Form
    {
        List<Client> clients = new List<Client>();
        List<Product> products = new List<Product>();
        public frmPointOfSale()
        {
            InitializeComponent();

            // clients
            clients.Add(new Client("03332498905", "Ali Kashif"));
            clients.Add(new Client("03332448935", "Ismail Silat"));
            clients.Add(new Client("03242438903", "Hammad Abdul Rahim"));
            clients.Add(new Client("03002492908", "Ali Hussain"));
            clients.Add(new Client("03102498902", "Syed Sultan"));
            clients.Add(new Client("03332196910", "Huzaifa Shahid"));

            // products
            products.Add(new Product("P001", "Rice (1kg)", 250));
            products.Add(new Product("P002", "Milk (1L)", 180));
            products.Add(new Product("P003", "Bread", 120));
            products.Add(new Product("P004", "Eggs (12pcs)", 320));
            products.Add(new Product("P005", "Cooking Oil (1L)", 480));
            products.Add(new Product("P006", "Sugar (1kg)", 160));
            products.Add(new Product("P007", "Tea (200g)", 350));
            products.Add(new Product("P008", "Flour (5kg)", 750));
        }

        private void txtContactNumber_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Client found = clients.Where(c => c.ContactNumber == txtContactNumber.Text).FirstOrDefault();

                if (found != null)
                {
                    txtClientName.Text = found.ClientName;
                }
                else
                {
                    txtClientName.Text = "";
                    MessageBox.Show("Client not found! Please enter client name manually.");
                }
            }
        }

        private void txtProductCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Product found = products.Where(p => p.ProductCode == txtProductCode.Text).FirstOrDefault();

                if (found != null)
                {
                    txtProductName.Text = found.ProductName;
                    txtPrice.Text = found.Price.ToString();
                }
                else
                {
                    txtProductName.Text = "";
                    txtPrice.Text = "";
                    MessageBox.Show("Product not found :/");
                }
            }
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            // validating
            if (txtProductCode.Text == "" || txtProductName.Text == "" ||
                txtQty.Text == "" || txtPrice.Text == "")
            {
                MessageBox.Show("Please fill all product fields.");
                return;
            }

            string productCode = txtProductCode.Text;
            string productName = txtProductName.Text;
            int qty = int.Parse(txtQty.Text);
            double price = double.Parse(txtPrice.Text);
            double discount = txtDiscount.Text == "" ? 0 : double.Parse(txtDiscount.Text);

            double total = (qty * price) - ((discount / 100) * (qty * price));

            grdDetail.Rows.Add(productCode, productName, qty, price, discount, total);

            int totalQty = 0;
            double totalAmount = 0;

            foreach (DataGridViewRow row in grdDetail.Rows)
            {
                totalQty += int.Parse(row.Cells["colQty"].Value.ToString());
                totalAmount += double.Parse(row.Cells["colTotal"].Value.ToString());
            }

            txtTotalQty.Text = totalQty.ToString();
            txtTotalAmount.Text = totalAmount.ToString();

            // clearing for the next item
            txtProductCode.Text = "";
            txtProductName.Text = "";
            txtQty.Text = "";
            txtPrice.Text = "";
            txtDiscount.Text = "";
        }

        private void RecalculateTotals(double bankDiscount)
        {
            double totalAmount = 0;
            int totalQty = 0;

            foreach (DataGridViewRow row in grdDetail.Rows)
            {
                totalQty += int.Parse(row.Cells["colQty"].Value.ToString());
                totalAmount += double.Parse(row.Cells["colTotal"].Value.ToString());
            }

            double bankDiscountAmount = (bankDiscount / 100) * totalAmount;
            totalAmount = totalAmount - bankDiscountAmount;

            txtTotalQty.Text = totalQty.ToString();
            txtTotalAmount.Text = totalAmount.ToString();
        }

        private void cmbPaymentMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPaymentMode.SelectedItem == null) return;
            if (cmbPaymentMode.SelectedItem.ToString() == "Card")
            {
                lblBank.Visible = true;
                cmbBank.Visible = true;
                txtPaymentAmount.ReadOnly = true;
            }
            else
            {
                lblBank.Visible = false;
                cmbBank.Visible = false;
                cmbBank.SelectedIndex = -1;
                txtPaymentAmount.Text = "";
                txtPaymentAmount.ReadOnly = false;
                RecalculateTotals(0);
            }
        }

        private void cmbBank_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBank.SelectedItem == null) return;
            double bankDiscount = 0;

            if (cmbBank.SelectedItem.ToString() == "HBL") bankDiscount = 5;
            else if (cmbBank.SelectedItem.ToString() == "Meezan") bankDiscount = 10;
            else if (cmbBank.SelectedItem.ToString() == "UBL") bankDiscount = 7;
            else if (cmbBank.SelectedItem.ToString() == "Bank Al Habib") bankDiscount = 12;

            RecalculateTotals(bankDiscount);
            txtPaymentAmount.Text = txtTotalAmount.Text;
        }

        private void txtPaymentAmount_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtPaymentAmount.Text == "" || txtTotalAmount.Text == "")
                {
                    txtCashBack.Text = "";
                    return;
                }

                double paymentAmount = double.Parse(txtPaymentAmount.Text);
                double totalAmount = double.Parse(txtTotalAmount.Text);
                double cashBack = paymentAmount - totalAmount;

                if (cashBack < 0)
                {
                    txtCashBack.Text = "0";
                    txtCashBack.ForeColor = Color.Red;
                    MessageBox.Show("Payment amount is less than total amount!");
                }
                else
                {
                    txtCashBack.Text = cashBack.ToString();
                    txtCashBack.ForeColor = Color.Green;
                }
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            txtContactNumber.Text = "";
            txtClientName.Text = "";

            txtProductCode.Text = "";
            txtProductName.Text = "";
            txtQty.Text = "";
            txtPrice.Text = "";
            txtDiscount.Text = "";

            txtTotalQty.Text = "";
            txtTotalAmount.Text = "";

            txtPaymentAmount.Text = "";
            txtPaymentAmount.ReadOnly = false;
            txtCashBack.Text = "";
            txtCashBack.ForeColor = Color.Black;

            cmbPaymentMode.SelectedIndex = -1;
            cmbBank.SelectedIndex = -1;

            lblBank.Visible = false;
            cmbBank.Visible = false;

            grdDetail.Rows.Clear();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtClientName.Text == "")
            {
                MessageBox.Show("Please enter client name.");
                return;
            }
            if (grdDetail.Rows.Count == 0)
            {
                MessageBox.Show("Please add at least one product.");
                return;
            }
            if (cmbPaymentMode.SelectedIndex == -1)
            {
                MessageBox.Show("Please select payment mode.");
                return;
            }
            if (txtPaymentAmount.Text == "")
            {
                MessageBox.Show("Please enter payment amount.");
                return;
            }
            if (double.Parse(txtPaymentAmount.Text) < double.Parse(txtTotalAmount.Text))
            {
                MessageBox.Show("Payment amount is less than total amount.");
                return;
            }

            MessageBox.Show("Sale saved successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnNew_Click(sender, e);
        }
    }

    public class Client
    {
        public string ClientName;
        public string ContactNumber;

        public Client(string contactNumber, string clientName)
        {
            ContactNumber = contactNumber;
            ClientName = clientName;
        }
    }

    public class Product
    {
        public string ProductCode;
        public string ProductName;
        public double Price;

        public Product(string productCode, string productName, double price)
        {
            ProductCode = productCode;
            ProductName = productName;
            Price = price;
        }
    }
}