
using System;
using System.Linq;
using System.Windows.Forms;

namespace Tan_PersonalInfo
{
    public partial class FrmInformation : Form
    {
        // error provider
        private ErrorProvider errorProvider = new ErrorProvider();

        public FrmInformation()
        {
            InitializeComponent();
            // error provider initialize
            errorProvider.ContainerControl = this;
        }

        private void btn_CompleteInformation_Click(object sender, EventArgs e)
        {
            string fullname = txt_FullName.Text;
            string course = cmb_Program.Text;
            string datebirth = dtp_DateBirth.Text;
            string email = txt_EmailAddress.Text;
            string contact = txt_ContactNumber.Text;

            // Clear previous errors
            errorProvider.Clear();

            bool hasError = false;

            // 1. Full Name: Required + letters only
            if (string.IsNullOrWhiteSpace(fullname))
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
            if (string.IsNullOrWhiteSpace(course))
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
            if (string.IsNullOrWhiteSpace(email))
            {
                errorProvider.SetError(txt_EmailAddress, "Email Address is required.");
                hasError = true;
            }
            else if (!email.Contains("@") || !email.Contains("."))
            {
                errorProvider.SetError(txt_EmailAddress, "Please enter a valid Email Address.");
                hasError = true;
            }

            // 5. Contact Number: Required + 11 digits only
            if (string.IsNullOrWhiteSpace(contact))
            {
                errorProvider.SetError(txt_ContactNumber, "Contact Number is required.");
                hasError = true;
            }
            else if (!contact.All(char.IsDigit) || contact.Length != 11)
            {
                errorProvider.SetError(txt_ContactNumber, "Contact Number must be 11 digits (e.g., 09171234567).");
                hasError = true;
            }

            // Show if there's an error
            if (hasError)
            {
                MessageBox.Show("Please fix the highlighted fields before continuing.", "Incomplete or Invalid Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);


            }
            // Show if input is successful
            else
            {
                MessageBox.Show(
                    "PERSONAL INFORMATION\n" +
                    "================================\n\n" +
                    "Full Name       : " + fullname + "\n" +
                    "Program         : " + course + "\n" +
                    "Date of Birth   : " + datebirth + "\n" +
                    "Email Address   : " + email + "\n" +
                    "Contact Number  : " + contact + "\n\n" +
                    "================================\n" +
                    "Information has been successfully saved.",
                    "Personal Information - Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Reset all inputs after successful submission
                ResetFields();
            }
        }

        // Reset all input fields to default
        private void ResetFields()
        {
            txt_FullName.Clear();
            cmb_Program.SelectedIndex = -1;
            dtp_DateBirth.Value = DateTime.Today;
            txt_EmailAddress.Clear();
            txt_ContactNumber.Clear();
            errorProvider.Clear();
            txt_FullName.Focus();
        }
    }
}
