namespace InvoiceTotal
{
    public partial class frmInvoiceTotal : Form
    {
        public frmInvoiceTotal()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtSubtotal.Text))
                {
                    MessageBox.Show("Subtotal is a required field.");
                    txtSubtotal.Focus();
                    return;
                }
                decimal subtotal = Decimal.Parse(txtSubtotal.Text);
                if (subtotal < 0 || subtotal > 10000)
                {
                    MessageBox.Show("Please enter an amount between 1 and 10,000.");
                    txtSubtotal.Focus();
                    return;
                }
                decimal discountPct = .25m;
                decimal discountAmt = Math.Round(subtotal * discountPct, 2);
                decimal invoiceTotal = Math.Round(subtotal - discountAmt, 2);

                txtDiscountPct.Text = discountPct.ToString("p1");
                txtDiscountAmt.Text = discountAmt.ToString("c");
                txtTotal.Text = invoiceTotal.ToString("c");

                txtSubtotal.Focus();
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Please enter a valid number for the Subtotal field.",
                    "Entry Error");
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}