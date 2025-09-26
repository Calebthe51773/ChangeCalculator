namespace ChangeCalculator
{
    public partial class ChangeCalculator : Form
    {
        public ChangeCalculator()
        {
            InitializeComponent();
        }
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            int change = Convert.ToInt32(txtChangeDue.Text);
            int quarters = change / 25;
            int dimes = (change % 25) / 10;
            int nickels = ((change % 25) % 10) / 5;
            int pennies = ((change % 25) % 10) % 5;

            txtQuarters.Text = quarters.ToString();
            txtDimes.Text = dimes.ToString();
            txtNickels.Text = nickels.ToString();
            txtPennies.Text = pennies.ToString();

            txtChangeDue.Focus();
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
