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
    public partial class ChangePasswordForm : Form
    {
        //For other class can using this propeties
        public string OldPassword{ get; private set; }
        public string NewPassword { get; private set; }
        public ChangePasswordForm()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            //Go check in Password Function

            //Return Dialog Result
            this.DialogResult = DialogResult.OK;
            //Set Old Passowrd
            OldPassword = txbOldPassword.Text;
            //Set New Password Result
            NewPassword = txbNewPassword.Text;
            //Close Change Password Form
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            //Return Dialog Result
            this.DialogResult = DialogResult.Cancel;
            //Close Change Password Form
            this.Close();
        }
    }
}
