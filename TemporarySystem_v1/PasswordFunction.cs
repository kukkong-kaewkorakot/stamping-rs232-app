using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TemporarySystem_v1
{
    internal class PasswordFunction
    {
        AppSettingFunction appSettingFunction = new AppSettingFunction();

        //Check this fuunction in Main.cs
        public bool checkPassword(object sender, EventArgs e)
        {

            //Declare passwordFrom object from PasswordForm Class
            using (PasswordForm passwordForm = new PasswordForm())
            {
                if (passwordForm.ShowDialog() == DialogResult.OK)
                {
                    string password = ConfigurationManager.AppSettings["Password"];
                    if (passwordForm.EnteredPassword == password)
                    {
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Unmatch password was input","Failed Password",MessageBoxButtons.OK,MessageBoxIcon.Error);
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
        }

        //Check this function in PasswordForm.cs
        public bool changePassword(object sender, EventArgs e)
        {
            //Declare passwordFrom object from PasswordForm Class
            using (ChangePasswordForm changePasswordForm = new ChangePasswordForm())
            {
                string password = ConfigurationManager.AppSettings["Password"];
                //Check Dialog Result from ChangePasswordForm
                if (changePasswordForm.ShowDialog() == DialogResult.OK)
                {
                    //Receive password from text box to this class
                    string newPassword = changePasswordForm.NewPassword;
                    //Cehc condition password is correct
                    if (changePasswordForm.OldPassword == password)
                    {
                        //Change password in app.config in bin
                        appSettingFunction.UpdateAppSetting("Password",newPassword);
                        return true;
                    }
                    else
                    {
                        //Show Message when input incorrect password
                        MessageBox.Show("Unmatch password was input", "Failed Password", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
        }
    }
}
