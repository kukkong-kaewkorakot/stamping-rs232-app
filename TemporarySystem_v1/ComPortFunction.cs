using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TemporarySystem_v1
{
    internal class ComPortFunction
    {
        public SerialPort ComPort = new SerialPort();  // Import SerialPort class and declare object name ComPort
        public string inputData = "";
        private const char STX = (char)0x2; // Start of Text (STX)
        private const char ETX = (char)0x3; // End of Text (ETX)
        //private const string STX = "\x02"; // Start of Text (STX)
        //private const string ETX = "\x03"; // End of Text (ETX)


        // Define an event for when data is received
        public event EventHandler<string> SerialDataReq;


        //Open com. port Function
        public void openPort()
        {


            string portName = ConfigurationManager.AppSettings["PortName"].ToString();
            int baudRate = Int32.Parse(ConfigurationManager.AppSettings["BaudRate"]);
            int dataBits = Int32.Parse(ConfigurationManager.AppSettings["DataBits"]);
            int stopBits = Int32.Parse(ConfigurationManager.AppSettings["StopBits"]);
            int handShake = Int32.Parse(ConfigurationManager.AppSettings["HandShake"]);
            int parity = Int32.Parse(ConfigurationManager.AppSettings["Parity"]);
            int dataReceieve = int.Parse(ConfigurationManager.AppSettings["ReceiveBytes"]);
            bool rts = bool.Parse(ConfigurationManager.AppSettings["RTS"]);
            bool dtr = bool.Parse(ConfigurationManager.AppSettings["DTR"]);

            //Comport setting
            ComPort.PortName = portName;
            ComPort.BaudRate = baudRate;
            ComPort.DataBits = dataBits;
            ComPort.StopBits = returnStopBits(stopBits);
            ComPort.Handshake = returnHandshake(handShake);
            ComPort.Parity = returnParity(parity);
            ComPort.RtsEnable = rts;
            ComPort.DtrEnable = dtr;


            //// Spare Code
            //int dataReceieve = 1;

            //ComPort.PortName = "COM7";
            //ComPort.BaudRate = 2400;
            //ComPort.DataBits = 7;
            //ComPort.StopBits = StopBits.One;
            //ComPort.Handshake = Handshake.RequestToSend;
            //ComPort.Parity = Parity.Even;
            //ComPort.RtsEnable = true;
            //ComPort.DtrEnable = true;

            //Add event when data receive
            ComPort.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(port_DataReceived_1);


            //Trigger event for [1,2] byte received that get from setting configuration
            ComPort.ReceivedBytesThreshold = dataReceieve;

            //Add event pin change
            ComPort.PinChanged += SerialPort_PinChanged;

            try
            {
                ComPort.Open();
            }
            catch (Exception err)
            {
                //MessageBox.Show(err.Message);
            }
            //Debuging comport status
            //if (!(ComPort.IsOpen)) { Console.WriteLine("Comport still close"); }
            //else { Console.WriteLine("Comport is open"); }

            
        }

        public void closePort()
        {
            ComPort.Close();
        }

        public bool isOpen() { 
            return ComPort.IsOpen;
        }

        // Define buffer data
        private string buffer = "";
        private bool bufferState = false;

        //Event Trigger function when data receive
        private void port_DataReceived_1(object sender, SerialDataReceivedEventArgs e)
        {
            
            try
            {
                // Get the received byte data 
                int byteReceiveData = ComPort.ReadByte();

                // Debugging
                Console.WriteLine($"Receive: {byteReceiveData}");

                // Handle buffer data
                bufferHandle(byteReceiveData);

                // Check buffer state condition
                
                // End data and buffer is complete (bufferState = false)
                if (byteReceiveData == 3 && bufferState == false) 
                { 
                    // Convert buffer data to request data
                    string reqData = bufferToRequestData();

                    // Raise the reqData event and pass the receiveData to other class
                    SerialDataReq?.Invoke(this, reqData);

                    //Console.WriteLine("-----------------------------");
                    //Console.WriteLine("Buffer is complete");
                    //Console.WriteLine($"Completed Buffer Data: {buffer}");
                    //Console.WriteLine("-----------------------------");
                }
                else
                {
                    //Console.WriteLine("-----------------------------");
                    //Console.WriteLine("Buffer is not complete");
                    //Console.WriteLine($"Completed Buffer Data: {buffer}");
                    //Console.WriteLine("-----------------------------");
                }

                



                //string receiveData = ""; // getReceiveData()

                ////Debugging
                //Console.WriteLine(receiveData);
                //if (!string.IsNullOrEmpty(receiveData))
                //{
                //    // Raise the DataReceived event and pass the receiveData to other class
                //    DataReceived?.Invoke(this, receiveData); 
                //}
                //else
                //{
                //    Console.WriteLine("Data Not Recieve");
                //}
                //Debuging Receive is triggered
                //Console.WriteLine("Recieve Data Function is triggered");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading data: {ex.Message}");
            }
        }

        // Handle buffer data when data receive function
        private void bufferHandle(int receiveData)
        {
            // Start Text
            if (receiveData == 2)
            {
                buffer = "";
                bufferState = true;
            }
            // End Text
            else if (receiveData == 3)
            {
                bufferState = false;
            }
            // Add data to buffer
            else
            {
                // If Buffer is not complete, add data to buffer
                if (bufferState) { buffer += receiveData.ToString(); }

            }
        }

        // Convert buffer data to request data
        private string bufferToRequestData()
        {
            if (buffer == "555")
            {
                return "EQ";
            }
            else if (buffer == "6")
            {
                return "AK";
            }
            else if (buffer == "21")
            {
                return "NK";
            }
            else
            {
                return buffer;
            }
        }

        public void clearBuffer()
        {
            buffer = "";
        }


        private string getReceiveData()
        {
            int receiveBytes = int.Parse(ConfigurationManager.AppSettings["ReceiveBytes"]);
            if (receiveBytes == 2)
            {
                // Read incoming data
                return ComPort.ReadExisting();
            }
            else
            {
                

                //Return string data that be convert from byte data
                return convertReqData(ComPort.ReadByte());
            }
        }

        private string convertReqData(int req)
        {
            switch (req)
            {
                case 5:
                    return "EQ";
                case 6:
                    return "AK";
                case 21:
                    return "NK";
                default:
                    //MessageBox.Show(req.ToString());
                    //return "ER";
                    throw new ArgumentException("Invalid request type");
            }
        } 

        //Send data in Serial Comport
        public void sendData(string data)
        {
            if (!(ComPort.IsOpen))
            {
                //MessageBox.Show("Comport is not open. Open comport before sending a date");
            }
            else
            {
                string sendData = STX + data + ETX;
                byte[] byteData = Encoding.ASCII.GetBytes(sendData);
                ComPort.Write(sendData);
                Console.WriteLine($"Send: {STX + data + ETX}");
                checkByte(byteData);
            }
        }

        public void checkByte(byte[] data)
        {
            // Debug: Print byte values
            Console.WriteLine("Sending bytes:");
            foreach (byte b in data)
            {
                Console.Write($"{b:X2} "); // Print in hexadecimal format
            }
            Console.WriteLine(); // New line after printing byte values
        }

        //Return Comport Connectrion Status
        public bool checkComportStatus()
        {
            if (ComPort.IsOpen) {return true;}
            else { return false; }
        }

        //Return Hardware connectionstatus
        public bool isHardwareConnect()
        {
            
            if (ComPort.CDHolding || ComPort.DsrHolding)
            {
                //Console.WriteLine("Hardware is connected");
                return true;
            }
            else
            {
                //Console.WriteLine("Hardware isn't connected");
                return false;
            }
        }

        //Trigger Function when Serial Port Pin Change
        private void SerialPort_PinChanged(object sender, SerialPinChangedEventArgs e)
        {
            try
            {
                if (e.EventType == SerialPinChange.CDChanged ||
                    e.EventType == SerialPinChange.CtsChanged ||
                    e.EventType == SerialPinChange.DsrChanged)
                {
                    bool isCTS = ComPort.CtsHolding;
                    bool isDSR = ComPort.DsrHolding;

                    if (!isCTS && !isDSR)
                    {
                        Console.WriteLine("Hardware disconnected!");
                    }
                }
                if (e.EventType == SerialPinChange.CDChanged)
                {
                    Console.WriteLine("CD Change Trigger");
                }
                else if (e.EventType == SerialPinChange.CtsChanged)
                {
                    Console.WriteLine("CTS Change Trigger");
                }
                else if (e.EventType == SerialPinChange.DsrChanged)
                {
                    Console.WriteLine("DSR Change Trigger");
                }
            }
            catch (Exception ex) { 
                Console.WriteLine(ex.ToString());
            }
        }

        //Return Data Bits Enum
        public StopBits returnStopBits(int stopbit)
        {
            switch (stopbit) {
                case 0:
                    return StopBits.None;
                case 1:
                    return StopBits.One;
                case 2:
                    return StopBits.Two;
                case 3:
                    return StopBits.OnePointFive;
                default:
                    return StopBits.One;

            }
        }
        //Return Handshake Enum
        public Handshake returnHandshake(int handshake)
        {
            switch (handshake)
            {
                case 0:
                    return Handshake.None;
                case 1:
                    return Handshake.XOnXOff;
                case 2:
                    return Handshake.RequestToSend;
                case 3:
                    return Handshake.RequestToSendXOnXOff;
                default:
                    return Handshake.None;

            }
        }

        public Parity returnParity(int parity) {

            switch (parity)
            {
                case 0:
                    return Parity.None;
                case 1:
                    return Parity.Odd;
                case 2:
                    return Parity.Even;
                case 3:
                    return Parity.Mark;
                case 4:
                    return Parity.Space;
                default:
                    return Parity.Odd;

            }
        }

    }
}
