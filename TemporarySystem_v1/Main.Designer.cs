namespace TemporarySystem_v1
{
    partial class Main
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
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txbNextFrameNo = new System.Windows.Forms.TextBox();
            this.txbNextVin = new System.Windows.Forms.TextBox();
            this.txbNextStatus = new System.Windows.Forms.TextBox();
            this.txbNextType = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txbNextFrameCode = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txbNextSeqNo = new System.Windows.Forms.TextBox();
            this.txbSendData = new System.Windows.Forms.TextBox();
            this.txbStartSEQ = new System.Windows.Forms.TextBox();
            this.txbPath = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnStartSend = new System.Windows.Forms.Button();
            this.btnACK = new System.Windows.Forms.Button();
            this.btnRefer = new System.Windows.Forms.Button();
            this.lblStamping2 = new System.Windows.Forms.Label();
            this.lblStamping1 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.txbFrameNo = new System.Windows.Forms.TextBox();
            this.txbVin = new System.Windows.Forms.TextBox();
            this.txbSeqNo = new System.Windows.Forms.TextBox();
            this.txbStatus = new System.Windows.Forms.TextBox();
            this.txbFrameCode = new System.Windows.Forms.TextBox();
            this.txbLineCode = new System.Windows.Forms.TextBox();
            this.txbType = new System.Windows.Forms.TextBox();
            this.lbConnectStatus = new System.Windows.Forms.Label();
            this.btnStopSend = new System.Windows.Forms.Button();
            this.btnENQ = new System.Windows.Forms.Button();
            this.txbNextLineCode = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.btnConfig = new System.Windows.Forms.Button();
            this.lblReceive1 = new System.Windows.Forms.Label();
            this.lblReceive2 = new System.Windows.Forms.Label();
            this.lblReceive3 = new System.Windows.Forms.Label();
            this.lblReceive4 = new System.Windows.Forms.Label();
            this.lblReceive5 = new System.Windows.Forms.Label();
            this.lblReceive6 = new System.Windows.Forms.Label();
            this.lblReceive7 = new System.Windows.Forms.Label();
            this.lblReceive8 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label1.Location = new System.Drawing.Point(189, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(148, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "File For Stamp Machine";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label2.Location = new System.Drawing.Point(189, 78);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(109, 16);
            this.label2.TabIndex = 0;
            this.label2.Text = "Start HMMT SEQ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label3.Location = new System.Drawing.Point(189, 126);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 16);
            this.label3.TabIndex = 0;
            this.label3.Text = "Receive";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Cursor = System.Windows.Forms.Cursors.Default;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label4.Location = new System.Drawing.Point(189, 166);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(71, 16);
            this.label4.TabIndex = 0;
            this.label4.Text = "Send Data";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Cursor = System.Windows.Forms.Cursors.Default;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label5.Location = new System.Drawing.Point(247, 225);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 16);
            this.label5.TabIndex = 0;
            this.label5.Text = "Seq No";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Cursor = System.Windows.Forms.Cursors.Default;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(232, 198);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(68, 12);
            this.label6.TabIndex = 0;
            this.label6.Text = "Next Send data";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Cursor = System.Windows.Forms.Cursors.Default;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label7.Location = new System.Drawing.Point(247, 265);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(83, 16);
            this.label7.TabIndex = 0;
            this.label7.Text = "Vin condition";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Cursor = System.Windows.Forms.Cursors.Default;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label8.Location = new System.Drawing.Point(247, 305);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(86, 16);
            this.label8.TabIndex = 0;
            this.label8.Text = "Stamp Status";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Cursor = System.Windows.Forms.Cursors.Default;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label9.Location = new System.Drawing.Point(247, 345);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(81, 16);
            this.label9.TabIndex = 0;
            this.label9.Text = "Stamp Type";
            // 
            // txbNextFrameNo
            // 
            this.txbNextFrameNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbNextFrameNo.Enabled = false;
            this.txbNextFrameNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txbNextFrameNo.Location = new System.Drawing.Point(548, 219);
            this.txbNextFrameNo.Name = "txbNextFrameNo";
            this.txbNextFrameNo.ReadOnly = true;
            this.txbNextFrameNo.Size = new System.Drawing.Size(198, 22);
            this.txbNextFrameNo.TabIndex = 1;
            this.txbNextFrameNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txbNextVin
            // 
            this.txbNextVin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbNextVin.Enabled = false;
            this.txbNextVin.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txbNextVin.Location = new System.Drawing.Point(371, 263);
            this.txbNextVin.Name = "txbNextVin";
            this.txbNextVin.ReadOnly = true;
            this.txbNextVin.Size = new System.Drawing.Size(100, 22);
            this.txbNextVin.TabIndex = 1;
            this.txbNextVin.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txbNextStatus
            // 
            this.txbNextStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbNextStatus.Enabled = false;
            this.txbNextStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txbNextStatus.Location = new System.Drawing.Point(371, 303);
            this.txbNextStatus.Name = "txbNextStatus";
            this.txbNextStatus.ReadOnly = true;
            this.txbNextStatus.Size = new System.Drawing.Size(100, 22);
            this.txbNextStatus.TabIndex = 1;
            this.txbNextStatus.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txbNextType
            // 
            this.txbNextType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbNextType.Enabled = false;
            this.txbNextType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txbNextType.Location = new System.Drawing.Point(371, 339);
            this.txbNextType.Name = "txbNextType";
            this.txbNextType.ReadOnly = true;
            this.txbNextType.Size = new System.Drawing.Size(100, 22);
            this.txbNextType.TabIndex = 1;
            this.txbNextType.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Cursor = System.Windows.Forms.Cursors.Default;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label10.Location = new System.Drawing.Point(513, 265);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(109, 16);
            this.label10.TabIndex = 0;
            this.label10.Text = "Frame Part Code";
            // 
            // txbNextFrameCode
            // 
            this.txbNextFrameCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbNextFrameCode.Enabled = false;
            this.txbNextFrameCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txbNextFrameCode.Location = new System.Drawing.Point(646, 262);
            this.txbNextFrameCode.Name = "txbNextFrameCode";
            this.txbNextFrameCode.ReadOnly = true;
            this.txbNextFrameCode.Size = new System.Drawing.Size(100, 22);
            this.txbNextFrameCode.TabIndex = 1;
            this.txbNextFrameCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Cursor = System.Windows.Forms.Cursors.Default;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label12.Location = new System.Drawing.Point(454, 225);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(67, 16);
            this.label12.TabIndex = 0;
            this.label12.Text = "Frame No";
            // 
            // txbNextSeqNo
            // 
            this.txbNextSeqNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbNextSeqNo.Enabled = false;
            this.txbNextSeqNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txbNextSeqNo.Location = new System.Drawing.Point(322, 223);
            this.txbNextSeqNo.Name = "txbNextSeqNo";
            this.txbNextSeqNo.ReadOnly = true;
            this.txbNextSeqNo.Size = new System.Drawing.Size(100, 22);
            this.txbNextSeqNo.TabIndex = 1;
            this.txbNextSeqNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txbSendData
            // 
            this.txbSendData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbSendData.Enabled = false;
            this.txbSendData.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.txbSendData.Location = new System.Drawing.Point(348, 160);
            this.txbSendData.Name = "txbSendData";
            this.txbSendData.ReadOnly = true;
            this.txbSendData.Size = new System.Drawing.Size(320, 26);
            this.txbSendData.TabIndex = 1;
            this.txbSendData.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txbStartSEQ
            // 
            this.txbStartSEQ.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbStartSEQ.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txbStartSEQ.Location = new System.Drawing.Point(348, 76);
            this.txbStartSEQ.Name = "txbStartSEQ";
            this.txbStartSEQ.Size = new System.Drawing.Size(127, 22);
            this.txbStartSEQ.TabIndex = 2;
            this.txbStartSEQ.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txbPath
            // 
            this.txbPath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbPath.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txbPath.Location = new System.Drawing.Point(348, 44);
            this.txbPath.Name = "txbPath";
            this.txbPath.Size = new System.Drawing.Size(320, 22);
            this.txbPath.TabIndex = 100;
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Location = new System.Drawing.Point(221, 205);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(563, 168);
            this.panel1.TabIndex = 2;
            // 
            // btnStartSend
            // 
            this.btnStartSend.Enabled = false;
            this.btnStartSend.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStartSend.Location = new System.Drawing.Point(588, 575);
            this.btnStartSend.Name = "btnStartSend";
            this.btnStartSend.Size = new System.Drawing.Size(80, 50);
            this.btnStartSend.TabIndex = 3;
            this.btnStartSend.Text = "Start Sending";
            this.btnStartSend.UseVisualStyleBackColor = true;
            this.btnStartSend.Click += new System.EventHandler(this.btnStartSend_Click);
            // 
            // btnACK
            // 
            this.btnACK.Enabled = false;
            this.btnACK.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnACK.Location = new System.Drawing.Point(752, 156);
            this.btnACK.Name = "btnACK";
            this.btnACK.Size = new System.Drawing.Size(70, 30);
            this.btnACK.TabIndex = 4;
            this.btnACK.Text = "ACK";
            this.btnACK.UseVisualStyleBackColor = true;
            this.btnACK.Click += new System.EventHandler(this.btnACK_Click);
            // 
            // btnRefer
            // 
            this.btnRefer.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefer.Location = new System.Drawing.Point(752, 38);
            this.btnRefer.Name = "btnRefer";
            this.btnRefer.Size = new System.Drawing.Size(70, 30);
            this.btnRefer.TabIndex = 0;
            this.btnRefer.Text = "Refer";
            this.btnRefer.UseVisualStyleBackColor = true;
            this.btnRefer.Click += new System.EventHandler(this.btnRefer_Click);
            // 
            // lblStamping2
            // 
            this.lblStamping2.AutoSize = true;
            this.lblStamping2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStamping2.ForeColor = System.Drawing.Color.Red;
            this.lblStamping2.Location = new System.Drawing.Point(301, 142);
            this.lblStamping2.Name = "lblStamping2";
            this.lblStamping2.Size = new System.Drawing.Size(223, 20);
            this.lblStamping2.TabIndex = 0;
            this.lblStamping2.Text = "The stamp completion waitting";
            this.lblStamping2.Visible = false;
            // 
            // lblStamping1
            // 
            this.lblStamping1.AutoSize = true;
            this.lblStamping1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStamping1.ForeColor = System.Drawing.Color.Red;
            this.lblStamping1.Location = new System.Drawing.Point(457, 383);
            this.lblStamping1.Name = "lblStamping1";
            this.lblStamping1.Size = new System.Drawing.Size(77, 20);
            this.lblStamping1.TabIndex = 0;
            this.lblStamping1.Text = "Stamping";
            this.lblStamping1.Visible = false;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Cursor = System.Windows.Forms.Cursors.Default;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label13.Location = new System.Drawing.Point(247, 415);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(53, 16);
            this.label13.TabIndex = 0;
            this.label13.Text = "Seq No";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Cursor = System.Windows.Forms.Cursors.Default;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label14.Location = new System.Drawing.Point(247, 455);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(83, 16);
            this.label14.TabIndex = 0;
            this.label14.Text = "Vin condition";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Cursor = System.Windows.Forms.Cursors.Default;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label15.Location = new System.Drawing.Point(513, 455);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(109, 16);
            this.label15.TabIndex = 0;
            this.label15.Text = "Frame Part Code";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Cursor = System.Windows.Forms.Cursors.Default;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label16.Location = new System.Drawing.Point(454, 415);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(67, 16);
            this.label16.TabIndex = 0;
            this.label16.Text = "Frame No";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Cursor = System.Windows.Forms.Cursors.Default;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label17.Location = new System.Drawing.Point(513, 495);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(68, 16);
            this.label17.TabIndex = 0;
            this.label17.Text = "Line Code";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Cursor = System.Windows.Forms.Cursors.Default;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label18.Location = new System.Drawing.Point(246, 495);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(86, 16);
            this.label18.TabIndex = 0;
            this.label18.Text = "Stamp Status";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Cursor = System.Windows.Forms.Cursors.Default;
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label19.Location = new System.Drawing.Point(247, 535);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(81, 16);
            this.label19.TabIndex = 0;
            this.label19.Text = "Stamp Type";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Cursor = System.Windows.Forms.Cursors.Default;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.ForeColor = System.Drawing.Color.Black;
            this.label20.Location = new System.Drawing.Point(232, 387);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(46, 12);
            this.label20.TabIndex = 0;
            this.label20.Text = "Sent Data";
            // 
            // txbFrameNo
            // 
            this.txbFrameNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbFrameNo.Enabled = false;
            this.txbFrameNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txbFrameNo.Location = new System.Drawing.Point(548, 409);
            this.txbFrameNo.Name = "txbFrameNo";
            this.txbFrameNo.ReadOnly = true;
            this.txbFrameNo.Size = new System.Drawing.Size(198, 22);
            this.txbFrameNo.TabIndex = 1;
            this.txbFrameNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txbVin
            // 
            this.txbVin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbVin.Enabled = false;
            this.txbVin.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txbVin.Location = new System.Drawing.Point(371, 453);
            this.txbVin.Name = "txbVin";
            this.txbVin.ReadOnly = true;
            this.txbVin.Size = new System.Drawing.Size(100, 22);
            this.txbVin.TabIndex = 1;
            this.txbVin.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txbSeqNo
            // 
            this.txbSeqNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbSeqNo.Enabled = false;
            this.txbSeqNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txbSeqNo.Location = new System.Drawing.Point(322, 409);
            this.txbSeqNo.Name = "txbSeqNo";
            this.txbSeqNo.ReadOnly = true;
            this.txbSeqNo.Size = new System.Drawing.Size(100, 22);
            this.txbSeqNo.TabIndex = 1;
            this.txbSeqNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txbStatus
            // 
            this.txbStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbStatus.Enabled = false;
            this.txbStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txbStatus.Location = new System.Drawing.Point(371, 493);
            this.txbStatus.Name = "txbStatus";
            this.txbStatus.ReadOnly = true;
            this.txbStatus.Size = new System.Drawing.Size(100, 22);
            this.txbStatus.TabIndex = 1;
            this.txbStatus.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txbFrameCode
            // 
            this.txbFrameCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbFrameCode.Enabled = false;
            this.txbFrameCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txbFrameCode.Location = new System.Drawing.Point(646, 453);
            this.txbFrameCode.Name = "txbFrameCode";
            this.txbFrameCode.ReadOnly = true;
            this.txbFrameCode.Size = new System.Drawing.Size(100, 22);
            this.txbFrameCode.TabIndex = 1;
            this.txbFrameCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txbLineCode
            // 
            this.txbLineCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbLineCode.Enabled = false;
            this.txbLineCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txbLineCode.Location = new System.Drawing.Point(646, 493);
            this.txbLineCode.Name = "txbLineCode";
            this.txbLineCode.ReadOnly = true;
            this.txbLineCode.Size = new System.Drawing.Size(100, 22);
            this.txbLineCode.TabIndex = 1;
            this.txbLineCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txbType
            // 
            this.txbType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbType.Enabled = false;
            this.txbType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txbType.Location = new System.Drawing.Point(371, 529);
            this.txbType.Name = "txbType";
            this.txbType.ReadOnly = true;
            this.txbType.Size = new System.Drawing.Size(100, 22);
            this.txbType.TabIndex = 1;
            this.txbType.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbConnectStatus
            // 
            this.lbConnectStatus.BackColor = System.Drawing.Color.OrangeRed;
            this.lbConnectStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbConnectStatus.Location = new System.Drawing.Point(216, 589);
            this.lbConnectStatus.Name = "lbConnectStatus";
            this.lbConnectStatus.Size = new System.Drawing.Size(292, 25);
            this.lbConnectStatus.TabIndex = 12;
            this.lbConnectStatus.Text = "Connection NG";
            this.lbConnectStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnStopSend
            // 
            this.btnStopSend.Enabled = false;
            this.btnStopSend.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStopSend.Location = new System.Drawing.Point(704, 575);
            this.btnStopSend.Name = "btnStopSend";
            this.btnStopSend.Size = new System.Drawing.Size(80, 50);
            this.btnStopSend.TabIndex = 3;
            this.btnStopSend.Text = "Stop Sending";
            this.btnStopSend.UseVisualStyleBackColor = true;
            this.btnStopSend.Click += new System.EventHandler(this.btnStopSend_Click);
            // 
            // btnENQ
            // 
            this.btnENQ.Enabled = false;
            this.btnENQ.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnENQ.Location = new System.Drawing.Point(676, 158);
            this.btnENQ.Name = "btnENQ";
            this.btnENQ.Size = new System.Drawing.Size(70, 30);
            this.btnENQ.TabIndex = 4;
            this.btnENQ.Text = "ENQ";
            this.btnENQ.UseVisualStyleBackColor = true;
            this.btnENQ.Click += new System.EventHandler(this.btnENQ_Click);
            // 
            // txbNextLineCode
            // 
            this.txbNextLineCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbNextLineCode.Enabled = false;
            this.txbNextLineCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txbNextLineCode.Location = new System.Drawing.Point(646, 302);
            this.txbNextLineCode.Name = "txbNextLineCode";
            this.txbNextLineCode.ReadOnly = true;
            this.txbNextLineCode.Size = new System.Drawing.Size(100, 22);
            this.txbNextLineCode.TabIndex = 1;
            this.txbNextLineCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Cursor = System.Windows.Forms.Cursors.Default;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label11.Location = new System.Drawing.Point(513, 305);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(68, 16);
            this.label11.TabIndex = 0;
            this.label11.Text = "Line Code";
            // 
            // btnConfig
            // 
            this.btnConfig.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfig.Location = new System.Drawing.Point(752, 70);
            this.btnConfig.Name = "btnConfig";
            this.btnConfig.Size = new System.Drawing.Size(70, 30);
            this.btnConfig.TabIndex = 1;
            this.btnConfig.Text = "Commu.";
            this.btnConfig.UseVisualStyleBackColor = true;
            this.btnConfig.Click += new System.EventHandler(this.btnConfig_Click);
            // 
            // lblReceive1
            // 
            this.lblReceive1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblReceive1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReceive1.Location = new System.Drawing.Point(348, 121);
            this.lblReceive1.Name = "lblReceive1";
            this.lblReceive1.Size = new System.Drawing.Size(40, 25);
            this.lblReceive1.TabIndex = 13;
            this.lblReceive1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblReceive2
            // 
            this.lblReceive2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblReceive2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReceive2.Location = new System.Drawing.Point(388, 121);
            this.lblReceive2.Name = "lblReceive2";
            this.lblReceive2.Size = new System.Drawing.Size(40, 25);
            this.lblReceive2.TabIndex = 14;
            this.lblReceive2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblReceive3
            // 
            this.lblReceive3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblReceive3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReceive3.Location = new System.Drawing.Point(428, 121);
            this.lblReceive3.Name = "lblReceive3";
            this.lblReceive3.Size = new System.Drawing.Size(40, 25);
            this.lblReceive3.TabIndex = 15;
            this.lblReceive3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblReceive4
            // 
            this.lblReceive4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblReceive4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReceive4.Location = new System.Drawing.Point(468, 121);
            this.lblReceive4.Name = "lblReceive4";
            this.lblReceive4.Size = new System.Drawing.Size(40, 25);
            this.lblReceive4.TabIndex = 16;
            this.lblReceive4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblReceive5
            // 
            this.lblReceive5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblReceive5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReceive5.Location = new System.Drawing.Point(508, 121);
            this.lblReceive5.Name = "lblReceive5";
            this.lblReceive5.Size = new System.Drawing.Size(40, 25);
            this.lblReceive5.TabIndex = 17;
            this.lblReceive5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblReceive6
            // 
            this.lblReceive6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblReceive6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReceive6.Location = new System.Drawing.Point(548, 121);
            this.lblReceive6.Name = "lblReceive6";
            this.lblReceive6.Size = new System.Drawing.Size(40, 25);
            this.lblReceive6.TabIndex = 18;
            this.lblReceive6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblReceive7
            // 
            this.lblReceive7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblReceive7.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReceive7.Location = new System.Drawing.Point(588, 121);
            this.lblReceive7.Name = "lblReceive7";
            this.lblReceive7.Size = new System.Drawing.Size(40, 25);
            this.lblReceive7.TabIndex = 19;
            this.lblReceive7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblReceive8
            // 
            this.lblReceive8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblReceive8.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReceive8.Location = new System.Drawing.Point(628, 121);
            this.lblReceive8.Name = "lblReceive8";
            this.lblReceive8.Size = new System.Drawing.Size(40, 25);
            this.lblReceive8.TabIndex = 20;
            this.lblReceive8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.lblStamping2);
            this.panel2.Location = new System.Drawing.Point(221, 393);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(563, 168);
            this.panel2.TabIndex = 21;
            // 
            // panel3
            // 
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Location = new System.Drawing.Point(123, 12);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(761, 628);
            this.panel3.TabIndex = 101;
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(984, 661);
            this.Controls.Add(this.lblReceive8);
            this.Controls.Add(this.lblStamping1);
            this.Controls.Add(this.lblReceive7);
            this.Controls.Add(this.lblReceive6);
            this.Controls.Add(this.lblReceive5);
            this.Controls.Add(this.lblReceive4);
            this.Controls.Add(this.lblReceive3);
            this.Controls.Add(this.lblReceive2);
            this.Controls.Add(this.lblReceive1);
            this.Controls.Add(this.lbConnectStatus);
            this.Controls.Add(this.btnConfig);
            this.Controls.Add(this.btnRefer);
            this.Controls.Add(this.btnENQ);
            this.Controls.Add(this.btnACK);
            this.Controls.Add(this.btnStopSend);
            this.Controls.Add(this.btnStartSend);
            this.Controls.Add(this.txbType);
            this.Controls.Add(this.txbNextType);
            this.Controls.Add(this.txbLineCode);
            this.Controls.Add(this.txbFrameCode);
            this.Controls.Add(this.txbNextLineCode);
            this.Controls.Add(this.txbStatus);
            this.Controls.Add(this.txbNextFrameCode);
            this.Controls.Add(this.txbNextStatus);
            this.Controls.Add(this.txbSeqNo);
            this.Controls.Add(this.txbVin);
            this.Controls.Add(this.txbNextSeqNo);
            this.Controls.Add(this.txbNextVin);
            this.Controls.Add(this.txbPath);
            this.Controls.Add(this.txbStartSEQ);
            this.Controls.Add(this.txbFrameNo);
            this.Controls.Add(this.txbSendData);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.txbNextFrameNo);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel3);
            this.MaximizeBox = false;
            this.Name = "Main";
            this.Text = "Stamp Machine Comm";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txbNextFrameNo;
        private System.Windows.Forms.TextBox txbNextVin;
        private System.Windows.Forms.TextBox txbNextStatus;
        private System.Windows.Forms.TextBox txbNextType;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txbNextFrameCode;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txbNextSeqNo;
        private System.Windows.Forms.TextBox txbSendData;
        private System.Windows.Forms.TextBox txbStartSEQ;
        private System.Windows.Forms.TextBox txbPath;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnStartSend;
        private System.Windows.Forms.Button btnACK;
        private System.Windows.Forms.Button btnRefer;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox txbFrameNo;
        private System.Windows.Forms.TextBox txbVin;
        private System.Windows.Forms.TextBox txbSeqNo;
        private System.Windows.Forms.TextBox txbStatus;
        private System.Windows.Forms.TextBox txbFrameCode;
        private System.Windows.Forms.TextBox txbLineCode;
        private System.Windows.Forms.TextBox txbType;
        private System.Windows.Forms.Label lbConnectStatus;
        private System.Windows.Forms.Button btnStopSend;
        private System.Windows.Forms.Button btnENQ;
        private System.Windows.Forms.TextBox txbNextLineCode;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lblStamping1;
        private System.Windows.Forms.Label lblStamping2;
        private System.Windows.Forms.Button btnConfig;
        private System.Windows.Forms.Label lblReceive1;
        private System.Windows.Forms.Label lblReceive2;
        private System.Windows.Forms.Label lblReceive3;
        private System.Windows.Forms.Label lblReceive4;
        private System.Windows.Forms.Label lblReceive5;
        private System.Windows.Forms.Label lblReceive6;
        private System.Windows.Forms.Label lblReceive7;
        private System.Windows.Forms.Label lblReceive8;
        private System.Windows.Forms.Panel panel2;
        private System.IO.Ports.SerialPort serialPort1;
        private System.Windows.Forms.Panel panel3;
    }
}

