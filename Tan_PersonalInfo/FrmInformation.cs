using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Tan_PersonalInfo
{
    public partial class FrmInformation : Form
    {
        // Initialize ErrorProvider in code (or use the one from your Designer if you dragged it in)
        private ErrorProvider errorProvider = new ErrorProvider();

        public FrmInformation()
        {
            InitializeComponent();
            errorProvider.ContainerControl = this;
        }

        private void btn_CompleteInformation_Click(object sender, EventArgs e)
        {
            // Clear any previous errors first
            errorProvider.Clear();
            bool hasError = false;

            if (string.IsNullOrWhiteSpace(txt_FullName.Text))
            {
                errorProvider.SetError(txt_FullName, "Full Name is required.");
                hasError = true;
            }

            if (string.IsNullOrWhiteSpace(cmb_Program.Text))
            {
                errorProvider.SetError(cmb_Program, "Please select a Program.");
                hasError = true;
            }

            if (dtp_DateBirth.Value.Date == DateTime.Today)
            {
                errorProvider.SetError(dtp_DateBirth, "Please select a valid Date of Birth.");
                hasError = true;
            }

            if (string.IsNullOrWhiteSpace(txt_EmailAddress.Text))
            {
                errorProvider.SetError(txt_EmailAddress, "Email Address is required.");
                hasError = true;
            }

            if (string.IsNullOrWhiteSpace(txt_ContactNumber.Text))
            {
                errorProvider.SetError(txt_ContactNumber, "Contact Number is required.");
                hasError = true;
            }

            if (hasError)
            {
                MessageBox.Show("Please fill in all required fields before continuing.", "Incomplete Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Personal information has been successfully saved.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
