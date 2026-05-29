namespace CyberGuardBot
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.RichTextBox rtbChat;
        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Button btnSaveName;
        private System.Windows.Forms.Label lblStoredName;
        private System.Windows.Forms.Label lblFavouriteTopic;
        private System.Windows.Forms.Label lblLastTopic;
        private System.Windows.Forms.ListBox lstTopics;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            rtbChat = new RichTextBox();
            txtInput = new TextBox();
            btnSend = new Button();
            lblTitle = new Label();
            txtName = new TextBox();
            btnSaveName = new Button();
            lblStoredName = new Label();
            lblFavouriteTopic = new Label();
            lblLastTopic = new Label();
            SuspendLayout();
            // 
            // rtbChat
            // 
            rtbChat.BackColor = Color.Black;
            rtbChat.ForeColor = Color.White;
            rtbChat.Location = new Point(689, 65);
            rtbChat.Margin = new Padding(3, 4, 3, 4);
            rtbChat.Name = "rtbChat";
            rtbChat.ReadOnly = true;
            rtbChat.Size = new Size(740, 436);
            rtbChat.TabIndex = 1;
            rtbChat.Text = "";
            // 
            // txtInput
            // 
            txtInput.Location = new Point(20, 423);
            txtInput.Margin = new Padding(3, 4, 3, 4);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(462, 27);
            txtInput.TabIndex = 2;
            // 
            // btnSend
            // 
            btnSend.BackColor = Color.DarkCyan;
            btnSend.ForeColor = Color.White;
            btnSend.Location = new Point(529, 406);
            btnSend.Margin = new Padding(3, 4, 3, 4);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(120, 44);
            btnSend.TabIndex = 3;
            btnSend.Text = "SEND";
            btnSend.UseVisualStyleBackColor = false;
            btnSend.Click += btnSend_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.Cyan;
            lblTitle.Location = new Point(574, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(265, 41);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "CYBERGUARD 🔐";
            // 
            // txtName
            // 
            txtName.Location = new Point(14, 45);
            txtName.Margin = new Padding(3, 4, 3, 4);
            txtName.Name = "txtName";
            txtName.Size = new Size(136, 27);
            txtName.TabIndex = 4;
            // 
            // btnSaveName
            // 
            btnSaveName.BackColor = Color.Teal;
            btnSaveName.ForeColor = Color.White;
            btnSaveName.Location = new Point(154, 45);
            btnSaveName.Margin = new Padding(3, 4, 3, 4);
            btnSaveName.Name = "btnSaveName";
            btnSaveName.Size = new Size(100, 38);
            btnSaveName.TabIndex = 5;
            btnSaveName.Text = "Save Name";
            btnSaveName.UseVisualStyleBackColor = false;
            btnSaveName.Click += btnSaveName_Click;
            // 
            // lblStoredName
            // 
            lblStoredName.AutoSize = true;
            lblStoredName.ForeColor = Color.White;
            lblStoredName.Location = new Point(20, 115);
            lblStoredName.Name = "lblStoredName";
            lblStoredName.Size = new Size(56, 20);
            lblStoredName.TabIndex = 6;
            lblStoredName.Text = "Name: ";
            // 
            // lblFavouriteTopic
            // 
            lblFavouriteTopic.AutoSize = true;
            lblFavouriteTopic.ForeColor = Color.White;
            lblFavouriteTopic.Location = new Point(20, 160);
            lblFavouriteTopic.Name = "lblFavouriteTopic";
            lblFavouriteTopic.Size = new Size(76, 20);
            lblFavouriteTopic.TabIndex = 7;
            lblFavouriteTopic.Text = "Favourite: ";
            // 
            // lblLastTopic
            // 
            lblLastTopic.AutoSize = true;
            lblLastTopic.ForeColor = Color.White;
            lblLastTopic.Location = new Point(14, 200);
            lblLastTopic.Name = "lblLastTopic";
            lblLastTopic.Size = new Size(82, 20);
            lblLastTopic.TabIndex = 8;
            lblLastTopic.Text = "Last Topic: ";

            // lstTopics
            lstTopics = new System.Windows.Forms.ListBox();
            lstTopics.Location = new Point(20, 240);
            lstTopics.Size = new Size(350, 140);
            lstTopics.Name = "lstTopics";
            lstTopics.BackColor = Color.FromArgb(30, 30, 30);
            lstTopics.ForeColor = Color.White;
            lstTopics.SelectedIndexChanged += (s, e) => { /* handled in code-behind */ };
            lstTopics.DoubleClick += (s, e) => { /* handled in code-behind */ };
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(20, 20, 20);
            ClientSize = new Size(1472, 674);
            Controls.Add(lblTitle);
            Controls.Add(rtbChat);
            Controls.Add(txtInput);
            Controls.Add(btnSend);
            Controls.Add(txtName);
            Controls.Add(btnSaveName);
            Controls.Add(lblStoredName);
            Controls.Add(lblFavouriteTopic);
            Controls.Add(lblLastTopic);
            Controls.Add(lstTopics);
            Margin = new Padding(3, 4, 3, 4);
            Name = "MainForm";
            Text = "CyberGuard Bot";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
