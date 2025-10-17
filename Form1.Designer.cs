namespace marshrytizazya_hw_winforms_client
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblStatus = new Label();
            btnConnect = new Button();
            btnDisconnect = new Button();
            lstMessages = new ListBox();
            lblInfo = new Label();
            lblSub = new Label();
            cmbSubscription = new ComboBox();
            btnClear = new Button();
            SuspendLayout();
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(10, 10);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(179, 25);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "Стан: не підключено";
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(281, 33);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(137, 38);
            btnConnect.TabIndex = 1;
            btnConnect.Text = "Підключитись";
            btnConnect.UseVisualStyleBackColor = true;
            // 
            // btnDisconnect
            // 
            btnDisconnect.Location = new Point(424, 33);
            btnDisconnect.Name = "btnDisconnect";
            btnDisconnect.Size = new Size(137, 38);
            btnDisconnect.TabIndex = 2;
            btnDisconnect.Text = "Відключитись";
            btnDisconnect.UseVisualStyleBackColor = true;
            // 
            // lstMessages
            // 
            lstMessages.FormattingEnabled = true;
            lstMessages.ItemHeight = 25;
            lstMessages.Location = new Point(12, 98);
            lstMessages.Name = "lstMessages";
            lstMessages.Size = new Size(460, 229);
            lstMessages.TabIndex = 3;
            // 
            // lblInfo
            // 
            lblInfo.AutoSize = true;
            lblInfo.Location = new Point(10, 70);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(225, 25);
            lblInfo.TabIndex = 4;
            lblInfo.Text = "Отриманні повідомлення:";
            // 
            // lblSub
            // 
            lblSub.AutoSize = true;
            lblSub.Location = new Point(10, 40);
            lblSub.Name = "lblSub";
            lblSub.Size = new Size(89, 25);
            lblSub.TabIndex = 5;
            lblSub.Text = "Підписка:";
            // 
            // cmbSubscription
            // 
            cmbSubscription.FormattingEnabled = true;
            cmbSubscription.Location = new Point(95, 37);
            cmbSubscription.Name = "cmbSubscription";
            cmbSubscription.Size = new Size(180, 33);
            cmbSubscription.TabIndex = 6;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(10, 330);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 30);
            btnClear.TabIndex = 7;
            btnClear.Text = "Очистити";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(564, 366);
            Controls.Add(btnClear);
            Controls.Add(cmbSubscription);
            Controls.Add(lblSub);
            Controls.Add(lblInfo);
            Controls.Add(lstMessages);
            Controls.Add(btnDisconnect);
            Controls.Add(btnConnect);
            Controls.Add(lblStatus);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout() ;
        }

        #endregion

        private Label lblStatus;
        private Button btnConnect;
        private Button btnDisconnect;
        private ListBox lstMessages;
        private Label lblInfo;
        private Label lblSub;
        private ComboBox cmbSubscription;
        private Button btnClear;
    }
}
