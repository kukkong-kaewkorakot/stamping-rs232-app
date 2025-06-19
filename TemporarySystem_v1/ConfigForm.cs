using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO.Ports;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using TemporarySystem_v1;
using System.Configuration;

namespace RS232_Test_v1
{
    public partial class ConfigForm : Form
    {
        private SerialPort ComPort = new SerialPort();  // Import SerialPort class and declare object name ComPort

        internal delegate void SerialPinChangedEventHandlerDelegate(object sender, SerialPinChangedEventArgs e);
        private SerialPinChangedEventHandler SerialPinChangedEventHandler1;
        delegate void SetTextCallback(string text);     // 
        string InputData = String.Empty;                // Declare variable for show data that recieve from serial port
        private Timer statusCheckTimer = new Timer();   // Import Timer class for check open status
        private AppSettingFunction appSettingFunction = new AppSettingFunction();

        public ConfigForm()
        {
            InitializeComponent();


        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        //Get Serial Commu. Setting
        private void btngetSerialPorts_Click(object sender, EventArgs e)
        {
            string[] ArrayComPortsNames = null;
            int index = -1;
            string ComPortName = null;

            //Get data in app.config
            string portname = ConfigurationManager.AppSettings["PortName"];
            string baudrate = ConfigurationManager.AppSettings["BaudRate"];
            string databits = ConfigurationManager.AppSettings["DataBits"];
            string stopbits = ConfigurationManager.AppSettings["StopBits"];
            string parity = ConfigurationManager.AppSettings["Parity"];
            string handshaking = ConfigurationManager.AppSettings["HandShake"];
            string recievebytes = ConfigurationManager.AppSettings["ReceiveBytes"];
            string RTS = ConfigurationManager.AppSettings["RTS"];
            string DTR = ConfigurationManager.AppSettings["DTR"];

            //Com Ports
            ArrayComPortsNames = SerialPort.GetPortNames();

            // Clear the ComboBox and the RichTextBox before adding new data
            cboPorts.Items.Clear();
            do
            {
                index += 1;
            }
            while (!((ArrayComPortsNames[index] == ComPortName) ||
                                (index == ArrayComPortsNames.GetUpperBound(0))));
            Array.Sort(ArrayComPortsNames);

            // Populate the ComboBox with the COM port names
            cboPorts.Items.AddRange(ArrayComPortsNames);

            //want to get first out
            if (index == ArrayComPortsNames.GetUpperBound(0))
            {
                //ComPortName = ArrayComPortsNames[0]; //Set Initial Comport
            }
            //cboPorts.Text = ArrayComPortsNames[0]; //Set Initial Comport
            cboPorts.Text = portname;

//Baud Rate
            cboBaudRate.Items.Clear();
            cboBaudRate.Items.Add(300.ToString());
            cboBaudRate.Items.Add(600.ToString());
            cboBaudRate.Items.Add(1200.ToString());
            cboBaudRate.Items.Add(2400.ToString());
            cboBaudRate.Items.Add(9600.ToString());
            cboBaudRate.Items.Add(14400.ToString());
            cboBaudRate.Items.Add(19200.ToString());
            cboBaudRate.Items.Add(38400.ToString());
            cboBaudRate.Items.Add(57600.ToString());
            cboBaudRate.Items.Add(115200.ToString());
            //cboBaudRate.Items.ToString();
            //get first item print in text
            //cboBaudRate.Text = cboBaudRate.Items[4].ToString(); // Set Baud rate 9600
            cboBaudRate.Text = baudrate;

            //Data Bits
            cboDataBits.Items.Clear();
            cboDataBits.Items.Add(7.ToString());
            cboDataBits.Items.Add(8.ToString());
            cboDataBits.Items.ToString();
            //cboDataBits.Text = cboDataBits.Items[1].ToString(); // Set Data bits = 8
            cboDataBits.Text = databits;
            //Stop Bits
            cboStopBits.Items.Clear();
            cboStopBits.Items.Add("None");
            cboStopBits.Items.Add("One");
            cboStopBits.Items.Add("OnePointFive");
            cboStopBits.Items.Add("Two");
            //get the first item print in the text
            //cboStopBits.Text = cboStopBits.Items[1].ToString(); // Set Stop bit = 1
            cboStopBits.Text = stopbits;

//Parity
            cboParity.Items.Clear();
            cboParity.Items.Add("None");
            cboParity.Items.Add("Even");
            cboParity.Items.Add("Odd");
            cboParity.Items.Add("Mark");
            cboParity.Items.Add("Space");
            //get the first item print in the text
            //cboParity.Text = cboParity.Items[3].ToString(); // Set Parity = Odd
            cboParity.Text = parity;

//Handshake
            cboHandShaking.Items.Clear();
            cboHandShaking.Items.Add("None");
            cboHandShaking.Items.Add("XOnXOff");
            cboHandShaking.Items.Add("RTS");
            cboHandShaking.Items.Add("RTS/XOnXOff");
            cboHandShaking.Text = cboHandShaking.Items[0].ToString();
            cboHandShaking.Text = handshaking;

//Recieve Bytes
            cboRecieveBytes.Items.Clear();
            cboRecieveBytes.Items.Add("1");
            cboRecieveBytes.Items.Add("2");
            cboRecieveBytes.Text = recievebytes;

//RTS
            cbRTS.Checked = (RTS == "true") ? true : false;

//DTR
            cbDTR.Checked = (DTR == "true") ? true : false;
        }

        //Change Serial Communication Configuration Button
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            //Check Null data is availble
            if (cboPorts.Text == "" || cboBaudRate.Text == "" || cboDataBits.Text == "" || cboStopBits.Text == ""|| cboParity.Text == "" || cboHandShaking.Text == "" || cboRecieveBytes.Text == "")
            {
                MessageBox.Show("Some data is not input. Check Again");
            }
            else
            {
                //Updating in app.config in bin
                appSettingFunction.UpdateAppSetting("PortName", cboPorts.Text);
                appSettingFunction.UpdateAppSetting("BaudRate", cboBaudRate.Text);
                appSettingFunction.UpdateAppSetting("DataBits", cboDataBits.Text);
                appSettingFunction.UpdateAppSetting("StopBits", convertStopBit(cboStopBits.Text));
                appSettingFunction.UpdateAppSetting("Parity", convertParity(cboParity.Text));
                appSettingFunction.UpdateAppSetting("Handshake", convertHandShaking(cboHandShaking.Text));
                appSettingFunction.UpdateAppSetting("ReceiveBytes", cboRecieveBytes.Text);
                appSettingFunction.UpdateAppSetting("RTS", convertCheckbox(cbRTS.Checked));
                appSettingFunction.UpdateAppSetting("DTR", convertCheckbox(cbDTR.Checked));

                DialogResult = DialogResult.OK;
                this.Close();
            }
            
        }

        private string convertStopBit(string stopbit)
        {
            if (stopbit == "None" || stopbit == "0"){ return "0"; }
            else if (stopbit == "One" || stopbit == "1") { return "1"; }
            else if(stopbit == "Two" || stopbit ==  "2") { return "2"; }
            else { return "3"; }
        }

        private string convertParity(string parity)
        {
            if (parity == "None" || parity == "0") { return "0"; }
            else if (parity == "Odd" || parity == "1") { return "1"; }
            else if (parity == "Even" || parity == "2") { return "2"; }
            else if (parity == "Mark" || parity == "3") { return "3"; }
            else { return "4"; }
        }
        
        private string convertHandShaking(string handshaking)
        {
            if (handshaking == "None" || handshaking == "0") { return "0"; }
            else if (handshaking == "XOnXOff" || handshaking == "1") { return "1"; }
            else if (handshaking == "RTS" || handshaking == "2") { return "2"; }
            else { return "3"; }
        }

        private string convertCheckbox(bool check)
        {
            if (check) { return "true"; }
            else { return "false"; }
        }
    }
}
