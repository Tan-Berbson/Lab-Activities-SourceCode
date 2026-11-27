using System;
using System.Linq;
using System.Windows.Forms;

namespace Tan_PersonalInfo
{
    public partial class FrmInformation : Form
    {
        private ErrorProvider errorProvider = new ErrorProvider();

        public FrmInformation()
        {
            InitializeComponent();
            errorProvider.ContainerControl = this;
        }

        private void btn_CompleteInformation_Click(object sender, EventArgs e)
        {
            // error provider
            errorProvider.Clear();
            // invalid input variable
            bool hasError = false;

            // 1. Full Name: Required + letters only (allows spaces, periods, hyphens)
            if (string.IsNullOrWhiteSpace(txt_FullName.Text))
            {
                errorProvider.SetError(txt_FullName, "Full Name is required.");
                hasError = true;
            }
            else if (!txt_FullName.Text.All(c => char.IsLetter(c) || c == ' ' || c == '.' || c == '-'))
            {
                errorProvider.SetError(txt_FullName, "Full Name must contain letters only.");
                hasError = true;
            }

            // 2. Program: Required
            if (string.IsNullOrWhiteSpace(cmb_Program.Text))
            {
                errorProvider.SetError(cmb_Program, "Please select a Program.");
                hasError = true;
            }

            // 3. Date of Birth: Must be before today
            if (dtp_DateBirth.Value.Date >= DateTime.Today)
            {
                errorProvider.SetError(dtp_DateBirth, "Please select a valid Date of Birth.");
                hasError = true;
            }

            // 4. Email Address: Required + basic format check
            if (string.IsNullOrWhiteSpace(txt_EmailAddress.Text))
            {
                errorProvider.SetError(txt_EmailAddress, "Email Address is required.");
                hasError = true;
            }
            else if (!txt_EmailAddress.Text.Contains("@") || !txt_EmailAddress.Text.Contains("."))
            {
                errorProvider.SetError(txt_EmailAddress, "Please enter a valid Email Address.");
                hasError = true;
            }

            // 5. Contact Number: Required + 11 digits only
            if (string.IsNullOrWhiteSpace(txt_ContactNumber.Text))
            {
                errorProvider.SetError(txt_ContactNumber, "Contact Number is required.");
                hasError = true;
            }
            else if (!txt_ContactNumber.Text.All(char.IsDigit) || txt_ContactNumber.Text.Length != 11)
            {
                errorProvider.SetError(txt_ContactNumber, "Contact Number must be 11 digits (e.g., 09171234567).");
                hasError = true;
            }

            //show if theres an error
            if (hasError)
            {
                MessageBox.Show("Please fix the highlighted fields before continuing.", "Incomplete or Invalid Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            //show if the input success
            else
            {
                MessageBox.Show("Personal information has been successfully saved.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
