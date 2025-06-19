using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TemporarySystem_v1
{
    public partial class PasswordForm : Form
    {

        //PasswordFunction class Declaration
        PasswordFunction passwordFunction = new PasswordFunction();

        // Declare lation for other class can using
        public string EnteredPassword { get; private set; }
        public PasswordForm()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            EnteredPassword = txbPassword.Text;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void lblPassword_DoubleClick(object sender, EventArgs e)
        {
            bool changePasswordSuccess = passwordFunction.changePassword(sender, e);
            if (changePasswordSuccess)
            {
                MessageBox.Show("Change Password Successfully","Information",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
            else
            {
                //Just Pass This Condition
            }
        }
    }
}
