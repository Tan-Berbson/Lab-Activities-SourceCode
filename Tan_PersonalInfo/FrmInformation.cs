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
        public FrmInformation()
        {
            InitializeComponent();
        }

        private void btn_CompleteInformation_Click(object sender, EventArgs e)
        { 
            if (string.IsNullOrWhiteSpace(txt_FullName.Text) || string.IsNullOrWhiteSpace(cmb_Program.Text) || dtp_DateBirth.Value.Date == DateTime.Today || string.IsNullOrWhiteSpace(txt_EmailAddress.Text) || string.IsNullOrWhiteSpace(txt_ContactNumber.Text))

            {
                MessageBox.Show("Fields must complete input","Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Success Complete Information", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }
    }
}
