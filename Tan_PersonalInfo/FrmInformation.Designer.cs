namespace Tan_PersonalInfo
{
    partial class FrmInformation
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmInformation));
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            txt_FullName = new TextBox();
            txt_EmailAddress = new TextBox();
            txt_ContactNumber = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            btn_CompleteInformation = new Button();
            cmb_Program = new ComboBox();
            dtp_DateBirth = new DateTimePicker();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(15, 53, 106);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(514, 625);
            panel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 209);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(514, 200);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // txt_FullName
            // 
            txt_FullName.Font = new Font("Segoe UI", 16F);
            txt_FullName.Location = new Point(596, 152);
            txt_FullName.Name = "txt_FullName";
            txt_FullName.Size = new Size(370, 36);
            txt_FullName.TabIndex = 1;
            // 
            // txt_EmailAddress
            // 
            txt_EmailAddress.Font = new Font("Segoe UI", 16F);
            txt_EmailAddress.Location = new Point(596, 370);
            txt_EmailAddress.Name = "txt_EmailAddress";
            txt_EmailAddress.Size = new Size(370, 36);
            txt_EmailAddress.TabIndex = 4;
            // 
            // txt_ContactNumber
            // 
            txt_ContactNumber.Font = new Font("Segoe UI", 16F);
            txt_ContactNumber.Location = new Point(596, 440);
            txt_ContactNumber.Name = "txt_ContactNumber";
            txt_ContactNumber.Size = new Size(370, 36);
            txt_ContactNumber.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(596, 128);
            label1.Name = "label1";
            label1.Size = new Size(81, 21);
            label1.TabIndex = 6;
            label1.Text = "Full Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(596, 203);
            label2.Name = "label2";
            label2.Size = new Size(71, 21);
            label2.TabIndex = 7;
            label2.Text = "Program";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(596, 276);
            label3.Name = "label3";
            label3.Size = new Size(79, 21);
            label3.TabIndex = 8;
            label3.Text = "Date Birth";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(596, 348);
            label4.Name = "label4";
            label4.Size = new Size(108, 21);
            label4.TabIndex = 9;
            label4.Text = "Email Address";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(596, 417);
            label5.Name = "label5";
            label5.Size = new Size(125, 21);
            label5.TabIndex = 10;
            label5.Text = "Contact Number";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(687, 65);
            label6.Name = "label6";
            label6.Size = new Size(184, 32);
            label6.TabIndex = 11;
            label6.Text = "My Information";
            // 
            // btn_CompleteInformation
            // 
            btn_CompleteInformation.BackColor = Color.FromArgb(15, 53, 106);
            btn_CompleteInformation.FlatStyle = FlatStyle.Popup;
            btn_CompleteInformation.Font = new Font("Segoe UI", 10F);
            btn_CompleteInformation.ForeColor = SystemColors.Control;
            btn_CompleteInformation.Location = new Point(596, 499);
            btn_CompleteInformation.Name = "btn_CompleteInformation";
            btn_CompleteInformation.Size = new Size(370, 41);
            btn_CompleteInformation.TabIndex = 12;
            btn_CompleteInformation.Text = "Complete Information";
            btn_CompleteInformation.UseVisualStyleBackColor = false;
            btn_CompleteInformation.Click += btn_CompleteInformation_Click;
            // 
            // cmb_Program
            // 
            cmb_Program.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_Program.Font = new Font("Segoe UI", 16F);
            cmb_Program.FormattingEnabled = true;
            cmb_Program.Items.AddRange(new object[] { "BS IT", "BS CS", "BS IS", "BS CPE" });
            cmb_Program.Location = new Point(596, 228);
            cmb_Program.Name = "cmb_Program";
            cmb_Program.Size = new Size(370, 38);
            cmb_Program.TabIndex = 13;
            // 
            // dtp_DateBirth
            // 
            dtp_DateBirth.Font = new Font("Segoe UI Semilight", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtp_DateBirth.Format = DateTimePickerFormat.Short;
            dtp_DateBirth.Location = new Point(596, 298);
            dtp_DateBirth.Name = "dtp_DateBirth";
            dtp_DateBirth.Size = new Size(370, 35);
            dtp_DateBirth.TabIndex = 14;
            // 
            // FrmInformation
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1047, 625);
            Controls.Add(dtp_DateBirth);
            Controls.Add(cmb_Program);
            Controls.Add(btn_CompleteInformation);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txt_ContactNumber);
            Controls.Add(txt_EmailAddress);
            Controls.Add(txt_FullName);
            Controls.Add(panel1);
            Name = "FrmInformation";
            Text = "FrmInformation";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private TextBox txt_FullName;
        private TextBox txt_EmailAddress;
        private TextBox txt_ContactNumber;
        private Label label1;
        private PictureBox pictureBox1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button btn_CompleteInformation;
        private ComboBox cmb_Program;
        private DateTimePicker dtp_DateBirth;
    }
}