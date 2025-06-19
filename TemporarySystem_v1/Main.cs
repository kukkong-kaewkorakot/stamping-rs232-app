using Read_txt_Tested_v1;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using System.IO;
using System.IO.Ports;
using RS232_Test_v1;

namespace TemporarySystem_v1
{
    public partial class Main : Form
    {
        #region "Declaration"

        // Announce statusCheckTimer object from Timer class
        private Timer statusCheckTimer = new Timer();   // Import Timer class for check open status
        private Timer statusCheckTimer2 = new Timer();
        // Announce comportFunction object from ComPortFunction class
        private ComPortFunction comportFunction = new ComPortFunction();
        //Announce readFunction object from ReadFunction class
        ReadFunction readFunction = new ReadFunction();
        //Announce passwordFunction object from PasswordFunction class
        PasswordFunction passwordFunction = new PasswordFunction();
        //Announce dataFunction object from DataFunction class
        DataFunction dataFunction = new DataFunction();

        //Announce local Date for logging files
        DateTime localDate = DateTime.Now;
        //Announce Culture Information for local time
        CultureInfo thaiCulture = new CultureInfo("th-TH");
        //Announce logging file path
        string logFilePath = @"C:\Program Files\TemSys\Log\";
        //debug path file
        //@"D:\Project\Temporary  System Project\Logging File\";

        //Announce logging string system and user
        StringBuilder systemData = new StringBuilder();
        StringBuilder userData = new StringBuilder();

        public int count = 0;

        // Event declaration
        public event EventHandler PortConnectedAndProcessing;

        //Declaring status variable

        //Announce Change file Status
        private bool changeFileStatus = false;
        //Announce Connection Status variable
        private bool connectionStatus = false;
        //Announce Start Sending Status
        private bool sendingStatus = false;
        //Announce Processing Status status
        private bool processingStatus = false;
        //Anounce to Connect Back triger event
        private bool connectEventTriggered = false;
        //Announce Reset Start SEQ status
        private bool resetStartSEQ = false;

        //Announce file path variable
        private string textPath;
        //Announce Data list to send variable
        private string[] dataLists;
        //Announce Request list 
        private string[] reqLists = new string[8];
        //Announce Current data Index variable
        private int currentIndex;
        //Announce NG Times
        private int NK_times = 0;
        //Announce Message Disconnect status
        private bool alertDisconnect = false;

        //Announce last data is send variable
        public string lastData = "";

        #endregion

        public Main()
        {
            InitializeComponent();

            // Configure the timer
            statusCheckTimer.Interval = 4000; // Check every 1 second
            statusCheckTimer.Tick += StatusCheckTimer_Tick;
            //statusCheckTimer2.Interval = 1000; // Check every 1 second


            // Start the timer when the form loads
            statusCheckTimer.Start();


            // Subscribe to the DataReceived event
            comportFunction.SerialDataReq += ComportFunction_DataReceived;

            //Make DateTime Year to AD
            thaiCulture.DateTimeFormat.Calendar = new GregorianCalendar();

            //Logging System Start up
            systemData.Append(lineData("*** System Start Up ***"));
            userData.Append(lineData("*** System Start Up ***"));

            // Attach the FormClosing event
            this.FormClosing += Main_FormClosing;

            //StatusCheckTimer_Tick();


        }

        //Check comport status and coonnect it automaticly
        private void StatusCheckTimer_Tick(object sender, EventArgs e)
        {
            //Get comport connection status
            bool comportStatus = comportFunction.checkComportStatus();
            //Get Hardware connection status (CD and DSR are true?)
            bool hardwareStatus = false;

            //check comport status 
            if (comportStatus)
            {
                // Get Hardware Status (CD and DSR) # Can check if comport is open
                hardwareStatus = comportFunction.isHardwareConnect();
                //Pass hardwareStatus to connectionStatus
                connectionStatus = hardwareStatus;
            }
            else { connectionStatus = false; }


            //// Debugging
            //Console.WriteLine("Check Trick");
            //if (hardwareStatus) { Console.WriteLine("CD & DSR are opened"); }
            //else { Console.WriteLine("CD & DSR are closed"); }


            //Check Connection is available
            if (connectionStatus)
            {

                //Change UI
                lbConnectStatus.BackColor = Color.SeaGreen;
                lbConnectStatus.Text = "Connection Normal";

                //for comport is connected but not still press start sending button
                if (processingStatus == false) {
                    btnStartSend.Enabled = true;
                    txbStartSEQ.Enabled = true;
                }
                //for comport is connected and have already press start sending button
                else
                {
                    //check trick event status
                    if (connectEventTriggered == true) {
                        //Trick event
                        OnPortConnectedAndProcessing(sender, e);
                        //Reset event tricker
                        connectEventTriggered = false;
                    }
                    //Blinking Request Label
                    blinkLastReq();
                }

                //Reset alertDiconnect status
                alertDisconnect = false;
            }
            //Condition whhen Connection is not available
            else
            {
                //for disconnect in abnomal situation
                if (processingStatus == true) {
                    //Change event tricker status
                    connectEventTriggered = true;
                    //Reset Start SEQ for Disconnecting and desire to change start seq
                    resetStartSEQ = true;
                    //If Disconnecting Message box have been shown, just show now
                    if (!alertDisconnect) {
                        alertDisconnect = true;
                        MessageBox.Show("Stamp Machine cant't be confirm -DR off", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }
                //Change UI
                lbConnectStatus.BackColor = Color.OrangeRed;
                lbConnectStatus.Text = "Connection NG";
                btnACK.Enabled = false;
                btnENQ.Enabled = false;
                btnRefer.Enabled = true;
                btnConfig.Enabled = true;
                txbStartSEQ.Enabled = true;
                txbPath.Enabled = true;
                btnStartSend.Enabled = false;
                btnStopSend.Enabled = false;
                lblStamping1.Visible = false;
                lblStamping2.Visible = false;

                //Reset processing status after disconnecting
                processingStatus = false;


                //Check comport is connect
                if (!comportStatus)
                {
                    //Connect Comport Again
                    comportFunction.openPort();

                    // Debugging
                    Console.WriteLine("Attemping Connect Comport");
                }
            }
        }

        // For check buffer data is contain in this format 
        private string[] checkReqLists = new string[] {"EQ", "AK", "NK"};

        // Handle the DataReceived event
        private void ComportFunction_DataReceived(object sender, string req)
        {
            // Use Invoke to update the UI from another thread
            this.Invoke((MethodInvoker)delegate
            {
                //Use For Updating UI
                //txbReceivedData.Text = data; // Update UI safely
            });
            Console.WriteLine($"Data updated in UI: {req}");

            if (processingStatus)
            {
                bool checkReq = checkReqLists.Contains(req);
                // Pass Double EQ request
                if (reqLists[0] == "EQ" && req == reqLists[0]) { }
                else if (!checkReq) { MessageBox.Show($"Error Request: {req}", "Messge Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                else
                {
                    Task.Delay(2000);

                    //Shifting the element in array to the right and update first element
                    dataFunction.updateReqLists(reqLists, req);

                    // Debug reqLists
                    PrintRequest();

                    //Updating UI request Label
                    updateReqLabel(reqLists);

                    //Active when receive a data
                    Console.WriteLine($"Request: {req}");
                    processSendData(req, dataLists[currentIndex]);
                    //Console.WriteLine($"Current Index: {currentIndex}");

                }
            }

            Console.WriteLine($"Function Trick");

        }


        // Check Request List
        private void PrintRequest()
        {
            string list = String.Join(", ", reqLists.ToArray());
            Console.WriteLine(list);
        }

        //Updated Request UI Function 
        private void updateReqLabel(string[] requestLists)
        {
            this.Invoke((MethodInvoker)delegate
            {
                //Use For Updating UI
                lblReceive1.Text = requestLists[0];
                lblReceive2.Text = requestLists[1];
                lblReceive3.Text = requestLists[2];
                lblReceive4.Text = requestLists[3];
                lblReceive5.Text = requestLists[4];
                lblReceive6.Text = requestLists[5];
                lblReceive7.Text = requestLists[6];
                lblReceive8.Text = requestLists[7];
            });
        }

        //Blinking Last Request Label UI Function
        private void blinkLastReq()
        {
            // Use Invoke to update the UI from another thread
            this.Invoke((MethodInvoker)delegate
            {
                //Use For Updating UI

                //Check a request is valid
                if (lblReceive1.Text != "")
                {
                    //Blinking label
                    if (lblReceive1.BackColor == Color.White) { lblReceive1.BackColor = Color.Gray; }
                    else { lblReceive1.BackColor = Color.White; }
                }
            });
        }

        //After Connecting Comport Tricker Event
        private void OnPortConnectedAndProcessing(object sender, EventArgs e)
        {
            //if for having pressed start button already but still btnStartSend.Enabled = true 
            if (processingStatus == false)
            {
                btnStartSend.Enabled = true;
            }
            //Reset event tricker after event is tricked
            
            connectEventTriggered = false;
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }


        #region "Event Function"

        //Open file path function
        private void btnRefer_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                // Allow only .txt files or show all files
                Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
                //Filter = "Text Files (*.txt)|*.txt",
                Title = "Select a Text File"
            };
            DialogResult dialogResult = openFileDialog.ShowDialog();

            //Check is file exist
            if (dialogResult == DialogResult.OK)
            {
                // import path to global string variable 
                textPath = openFileDialog.FileName;
                // show path to UI
                txbPath.Text = textPath;
                // debug file path
                Console.WriteLine(textPath);
                txbSendData.Clear();
                // Get content in rich text box
                string displayContent = readFunction.getFileContent(textPath);
                Console.WriteLine(displayContent);

                //Update Data lists in Files
                dataLists = readFunction.getTextList(textPath);

                //Update change file status
                changeFileStatus = true;

                //Logging
                systemData.Append(lineData("MSG : Input the data file name"));

            }
        }

        private int findCurrentIndex(string startSEQ, string[] lists)
        {
            //Announce Start Index variable
            int currentIndex = 0;

            //Check Updating file
            if (changeFileStatus)
            {
                //Select index from start seq
                currentIndex = dataFunction.findIndexData(startSEQ, lists);
                changeFileStatus = false;
                return currentIndex;
            }
            else
            {
                //For pressing start button again without changing file
                if (lastData == "")
                {
                    //Select index from start seq
                    currentIndex = dataFunction.findIndexData(startSEQ, lists);
                }
                else
                {
                    //Select next index from last data that send successfully when file dont change and dont resetStartSEQ
                    currentIndex = dataFunction.findIndexData(lastData.Substring(0, 4), lists);
                    currentIndex++;
                }
            }

            if (resetStartSEQ)
            {
                currentIndex = dataFunction.findIndexData(startSEQ, lists);
                resetStartSEQ = false;
            }
            return currentIndex;
        }

        //private checkIn


        //Press start sending button function
        private void btnStartSend_Click(object sender, EventArgs e)
        {
            int abnomalIndex = dataFunction.findAbnormalDataDigit(dataLists);
            //Check Is there abnomal data digit
            bool findAbnomalIndex = abnomalIndex != -1;
            //Check HMMT seq no. is blank
            bool startSEQ_Blank = txbStartSEQ.Text == "";
            string startSEQ = txbStartSEQ.Text;
            //Announce startIndex for checkking condition
            int startIndex = dataFunction.findIndexData(startSEQ,dataLists);
            
            
            try
            {
                //Unexpect Condition
                if (findAbnomalIndex || startSEQ_Blank || startIndex == -1)
                {
                    //Alert not key Start HMMT seq no.
                    if (startSEQ_Blank) { MessageBox.Show("Must key input start HMMT seq no.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                    //Alert There is Abnomal Data Digit 
                    else if (findAbnomalIndex) { MessageBox.Show($"Abnormal data digit in data files on Line{abnomalIndex + 1}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                    //For condition that Start SEQ is input but dont select file | Message Box is alert in findIndexData function from dataFunction object
                    else if (startIndex == -1){MessageBox.Show("Please Select Exsited HMMT seq no.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);}
                    else { MessageBox.Show("Unexpect Error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
                else
                {
                    //Check Password
                    bool checkPassword = passwordFunction.checkPassword(sender, e);
                    if (checkPassword)
                    {

                        //Reset NAK
                        NK_times = 0;

                        //Check Confirmation
                        DialogResult confirm = MessageBox.Show($"The output begins seq no. {startSEQ}", "Confirm", MessageBoxButtons.YesNo);
                        if (confirm == DialogResult.Yes)
                        {
                            // Clear buffer in comport
                            comportFunction.clearBuffer();
                            
                            //Debuging show initial index
                            Console.WriteLine($"Initial index: {startIndex}");

                            if (startIndex >= 0)
                            {
                                //Debuging show all data in text
                                foreach (string data in dataLists)
                                {
                                    Console.WriteLine(data);
                                }

                                //Change UI 

                                //Enable
                                btnRefer.Enabled = false;
                                txbStartSEQ.Enabled = false;
                                btnStartSend.Enabled = false;
                                txbPath.Enabled = false;
                                btnStopSend.Enabled = true;
                                btnACK.Enabled = true;
                                btnENQ.Enabled = true;
                                btnConfig.Enabled = false;

                                //Variable
                                processingStatus = true;

                                //Update Cuurent Index
                                currentIndex = findCurrentIndex(startSEQ, dataLists);
                                

                                //debugging current index
                                Console.WriteLine($"Next Data: {dataLists[currentIndex]}");
                                Console.WriteLine($"Current Index: {currentIndex}");

                                //Text
                                //Update Next Send Data Detail
                                updateNextSendData(dataLists,currentIndex);

                                //Check Detail Data is something wrong
                                checkSendData();

                                //Logging
                                systemData.Append(lineData("#Start Sending Button"));
                                systemData.Append(lineData($"MSG : The output begins seq. no. {startSEQ}"));
                                systemData.Append(lineData("Start"));

                            }
                            else
                            {
                                MessageBox.Show("There is no startHMMT seq no in this data files.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            
                        }
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine($"Error occur: {ex}"); }
        }


        //Press stop sending button function
        private void btnStopSend_Click(object sender, EventArgs e)
        {
            //Show Confirmation form
            DialogResult confirm = MessageBox.Show("Stop Sending?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                //Change UI
                processingStatus = false;
                txbStartSEQ.Enabled = true;
                btnRefer.Enabled = true;
                btnStartSend.Enabled = true;
                txbPath.Enabled = true;
                btnStopSend.Enabled = false;
                btnACK.Enabled = false;
                btnENQ.Enabled = false;
                btnConfig.Enabled = true;

                //Logging
                systemData.Append(lineData("#Stop Sending Button"));
                systemData.Append(lineData("Stop"));

                //Change resetStartSEQ for select new start seq follow UI
                resetStartSEQ = true;
            }
        }

        //Press EQ button function
        private void btnENQ_Click(object sender, EventArgs e)
        {
            //Shifting the element in array to the right and update first element
            dataFunction.updateReqLists(reqLists, "EQ");
            //Updating UI request Label
            updateReqLabel(reqLists);

            processSendData("EQ", dataLists[currentIndex]);
        }

        //Press AK button function
        private void btnACK_Click(object sender, EventArgs e)
        {
            //Shifting the element in array to the right and update first element
            dataFunction.updateReqLists(reqLists, "AK");
            //Updating UI request Label
            updateReqLabel(reqLists);

            processSendData("AK", dataLists[currentIndex]);
        }

        private void btnConfig_Click(object sender, EventArgs e)
        {
            using (ConfigForm configForm = new ConfigForm())
            {
                //Close connection when input new configuration
                if (configForm.ShowDialog() == DialogResult.OK)
                {
                    comportFunction.closePort();
                }
            }
        }

        #endregion


        #region "Backend Logic"

        //Update Next Send Data Detail
        private void updateNextSendData(string[] lists,int index)
        {
            try
            {
                this.Invoke((MethodInvoker)delegate
                {
                    string nextData = lists[index];
                    //Use For Updating UI
                    txbNextSeqNo.Text = nextData.Substring(0, 4);
                    txbNextFrameNo.Text = nextData.Substring(4, 17);
                    txbNextVin.Text = nextData.Substring(21, 1);
                    txbNextFrameCode.Text = nextData.Substring(22, 3);
                    txbNextStatus.Text = nextData.Substring(25, 1);
                    txbNextLineCode.Text = nextData.Substring(26, 2);
                    txbNextType.Text = nextData.Substring(28, 1);
                });
            }
            catch (Exception err) { }
            
        }

        //Update Next Send Data Detail
        private void updateSendData(string[] lists,int index)
        {
            this.Invoke((MethodInvoker)delegate
            {
                string Data = dataLists[index];
                //Use For Updating UI
                txbSeqNo.Text = Data.Substring(0, 4);
                txbFrameNo.Text = Data.Substring(4, 17);
                txbVin.Text = Data.Substring(21, 1);
                txbFrameCode.Text = Data.Substring(22, 3);
                txbStatus.Text = Data.Substring(25, 1);
                txbLineCode.Text = Data.Substring(26, 2);
                txbType.Text = Data.Substring(28, 1);
                txbSendData.Text = Data;
            });
        }

        //Processing Function
        private void processSendData(string request, string data)
        {

            //Consider request
            
            //ENQ Request
            if (request == "EQ") {
                //reset NK request
                NK_times = 0;
                //Send data
                comportFunction.sendData(data);

                this.Invoke((MethodInvoker)delegate
                {
                    //Change UI
                    lblStamping1.Visible = true;
                    lblStamping2.Visible = true;

                    //Logging
                    systemData.Append(lineData("ENQ"));
                    if (reqLists[1] == "EQ" && request == "EQ") { }
                    else { systemData.Append(lineData(data)); }
                    

                    updateSendData(dataLists, currentIndex);
                });
                
            }
            //ACK Request
            else if (request == "AK")
            {
                //reset NK request
                NK_times = 0;
                //Update data that be send completly
                lastData = data;
                
                bool stampStatus = stampingStatus();

                // Dont shift send data when last request is AK 
                if (stampStatus) {
                    updateSendData(dataLists, currentIndex);
                    currentIndex++;
                    if (currentIndex < dataLists.Length)
                    {
                        updateNextSendData(dataLists, currentIndex);

                        // Update
                        this.Invoke((MethodInvoker)delegate // use this.invoke cause this function dont have object argument
                        {
                            // Change UI safely
                            lblStamping1.Visible = false;
                            lblStamping2.Visible = false;

                            //Logging
                            systemData.Append(lineData("ACK"));
                            userData.Append(lineData(data));

                        });
                    }
                }
            }
            //NK Request
            else
            {
                bool stampStatus = stampingStatus();
                if(stampStatus) { comportFunction.sendData(data); }
                
                NK_times++;

                this.Invoke((MethodInvoker)delegate
                {
                    //Logging
                    systemData.Append(lineData("NAK"));
                    systemData.Append(lineData(data));
                });
                
            }
            checkToStopProcess();
        }
        // check stamping status from request list [Using when AK is received]
        private bool stampingStatus()
        {
            for (int i = 1; i < reqLists.Length; i++)
            {
                if (reqLists[i] == "EQ") { return true; }
                else if (reqLists[i] == "AK") { return false; }
            }
            return false;
        }

        private void checkToStopProcess()
        {
            Console.WriteLine($"Current Index: {currentIndex}, Max Index: {dataLists.Length}");
            //Send All Data Complete Condition
            if (currentIndex > dataLists.Length-1)
            {
                processingStatus = false;
                // Use Invoke to update the UI from another thread
                this.Invoke((MethodInvoker)delegate
                {
                    //Use For Updating UI
                    MessageBox.Show("All data transmision were complete", "Confirm",MessageBoxButtons.OK,MessageBoxIcon.Information);
                    stopProcessing();
                    //For send all data complete and send again in same file
                    resetStartSEQ = true;
                    //changeFileStatus = true;  
                });
            }
            //Send Same Data 3 times Condition
            else if (NK_times == 3)
            {
                this.Invoke((MethodInvoker)delegate
                {
                    //Use For Updating UI
                    MessageBox.Show("Abnomal, Receive NK 3 times ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    stopProcessing();
                    //For send data fail and desire send again in same file
                    resetStartSEQ = true;
                    //changeFileStatus = true;
                });
            }
            checkSendData();
        }

        //Check Stamp Type Detail Function
        private void checkSendData()
        {
            this.Invoke((MethodInvoker)delegate
            {
                string[] checkText = { txbNextSeqNo.Text.Trim(), txbNextFrameNo.Text.Trim(), txbNextVin.Text.Trim(), txbNextFrameCode.Text.Trim(), txbNextStatus.Text.Trim(), txbNextLineCode.Text.Trim(), txbNextType.Text.Trim()};
                int abnormalIndex = -1;
                //Find abnomal in next send data
                for(int i = 0; i < checkText.Length; i++)
                {
                    if (checkText[i] == "")
                    {
                        abnormalIndex = i;
                        break;
                    }
                }
                //Check is there abnormal in Next Send Data
                if (abnormalIndex != -1) {
                    //stopProcessing();
                    //Alert which abnormal
                    switch (abnormalIndex)
                    {
                        case 0:
                            MessageBox.Show("Seq No. not Setting", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            stopProcessing();
                            break;
                        case 1:
                            //MessageBox.Show("Frame No. not Setting", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                        case 2:
                            MessageBox.Show("Vin condition not Setting", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            stopProcessing();
                            break;
                        case 3:
                            MessageBox.Show("Frame Part Code not Setting", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            stopProcessing();
                            break;
                        case 4:
                            MessageBox.Show("Stamp Status not Setting", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            stopProcessing();
                            break;
                        case 5:
                            MessageBox.Show("Line Code not Setting", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            stopProcessing();
                            break;
                        case 6:
                            MessageBox.Show("Stamp Type not Setting", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            stopProcessing();
                            break;
                        default:
                            break;
                    }
                }
                
                //if (checkText[0] == "")
                //{
                //    stopProcessing();
                //    MessageBox.Show("Stamp Type not Setting", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //}
            });
        }

        //Changing status and UI for stoping processing send data function
        private void stopProcessing()
        {
            this.Invoke((MethodInvoker)delegate
            {
                //Change UI
                processingStatus = false;
                btnStartSend.Enabled = true;
                btnStopSend.Enabled = false;
                btnRefer.Enabled = true;
                txbPath.Enabled = true;
                btnConfig.Enabled = true;
                lblStamping1.Visible = false;
                lblStamping2.Visible = false;

                btnACK.Enabled = false;
                btnENQ.Enabled = false;
                systemData.Append(lineData("Stop"));
            });
        }

        //Event function for record logging after click close program
        private void Main_FormClosing(object sender, FormClosingEventArgs e)
        {
            //string[] fileEntries = Directory.GetFiles(logFilePath);
            string[] filePathes = makeFilePathes();
            try
            {
                //Debugging
                systemData.Append(lineData("*** System Close ***"));
                userData.Append(lineData("*** System Close ***"));
                //Create System log
                File.AppendAllText(filePathes[0], systemData.ToString());
                //Create User log
                File.AppendAllText(filePathes[1], userData.ToString());

                //Debugging
                Console.WriteLine(systemData.ToString());
                MessageBox.Show("Save Logging Successfully", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Error saving log: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        //Get System and User file pathes
        private string[] makeFilePathes()
        {
            //Define initial version
            int version = 1;
            //Define array to store file path
            string[] filePathes = new string[2];
            //Make Year be AD
            thaiCulture.DateTimeFormat.Calendar = new GregorianCalendar();
            while(true)
            {
                //Create file name
                string formatSysFileName = $"{localDate.ToString("dd-MM-yyyy", thaiCulture)}_{version}_SYS.txt";
                string formatUserFileName = $"{localDate.ToString("dd-MM-yyyy", thaiCulture)}_{version}_USER.txt";

                //Create file path
                string sysPath = $"{logFilePath}{formatSysFileName}";
                string userPath = $"{logFilePath}{formatUserFileName}";

                //File path dont exist then return
                if (!File.Exists(sysPath) && !File.Exists(userPath))
                {
                    filePathes[0] = sysPath;
                    filePathes[1] = userPath;

                    //Debugging
                    Console.WriteLine(sysPath);
                    Console.WriteLine(userPath);
                    return filePathes;
                }
                version++;
            }
            return filePathes;
        }

        //Concat Datetime to log data line
        private string lineData(string data)
        {
            localDate = DateTime.Now;
            return localDate.ToString(thaiCulture) + ", " + data + "\n";
        }

        #endregion

        
    }
}
