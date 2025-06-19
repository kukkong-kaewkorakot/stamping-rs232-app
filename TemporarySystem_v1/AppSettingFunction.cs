using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.IO;


namespace TemporarySystem_v1
{
    internal class AppSettingFunction
    {
        public void UpdateAppSetting(string key, string newValue)
        {
            // Get the configuration file
            Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

            // Update the value for the key
            if (config.AppSettings.Settings[key] != null)
            {
                config.AppSettings.Settings[key].Value = newValue;
            }
            else
            {
                MessageBox.Show($"Key {key} not found!");
                return;
            }

            // Save changes and refresh section
            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");
        }

        public void AddAppSetting(string key, string value)
        {
            // Get the configuration file
            Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

            // Check if the key exists
            if (config.AppSettings.Settings[key] == null)
            {
                // Add the new key-value pair
                config.AppSettings.Settings.Add(key, value);
            }
            else
            {
                MessageBox.Show("Key already exists!");
                return;
            }

            // Save changes and refresh section
            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");
        }

        public void ResetToDefaultConfig()
        {
            // Path to the original App.config in the project
            string originalConfigPath = @"..\..\App.config";

            // Path to the runtime configuration file
            string runtimeConfigPath = AppDomain.CurrentDomain.SetupInformation.ConfigurationFile;

            // Replace the runtime config with the original App.config
            if (File.Exists(originalConfigPath))
            {
                File.Copy(originalConfigPath, runtimeConfigPath, overwrite: true);
                ConfigurationManager.RefreshSection("appSettings");
            }
            else
            {
                Console.WriteLine("Original App.config not found.");
            }
        }
    }
}
