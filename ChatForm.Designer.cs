namespace ChatSignalRClient {
    partial class ChatClient {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent() {
            this.messageBox = new System.Windows.Forms.TextBox();
            this.sendMessageButton = new System.Windows.Forms.Button();
            this.chatBox = new System.Windows.Forms.TextBox();
            this.enterChatButton = new System.Windows.Forms.Button();
            this.connectButton = new System.Windows.Forms.Button();
            this.chatNumberBox = new System.Windows.Forms.TextBox();
            this.exitChatButton = new System.Windows.Forms.Button();
            this.infoText = new System.Windows.Forms.Label();
            this.serverInfoText = new System.Windows.Forms.Label();
            this.usernameBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.onlineUsersListBox = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // messageBox
            // 
            this.messageBox.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.messageBox.Enabled = false;
            this.messageBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.messageBox.Location = new System.Drawing.Point(131, 151);
            this.messageBox.Margin = new System.Windows.Forms.Padding(4);
            this.messageBox.Multiline = true;
            this.messageBox.Name = "messageBox";
            this.messageBox.Size = new System.Drawing.Size(284, 180);
            this.messageBox.TabIndex = 0;
            this.messageBox.TextChanged += new System.EventHandler(this.messageBox_TextChanged);
            // 
            // sendMessageButton
            // 
            this.sendMessageButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.sendMessageButton.Enabled = false;
            this.sendMessageButton.Location = new System.Drawing.Point(296, 293);
            this.sendMessageButton.Margin = new System.Windows.Forms.Padding(4);
            this.sendMessageButton.Name = "sendMessageButton";
            this.sendMessageButton.Size = new System.Drawing.Size(119, 38);
            this.sendMessageButton.TabIndex = 1;
            this.sendMessageButton.Text = "Send message";
            this.sendMessageButton.UseVisualStyleBackColor = true;
            this.sendMessageButton.Click += new System.EventHandler(this.button1_Click);
            // 
            // chatBox
            // 
            this.chatBox.BackColor = System.Drawing.Color.LightGray;
            this.chatBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.chatBox.Location = new System.Drawing.Point(472, 11);
            this.chatBox.Margin = new System.Windows.Forms.Padding(4);
            this.chatBox.Multiline = true;
            this.chatBox.Name = "chatBox";
            this.chatBox.ReadOnly = true;
            this.chatBox.Size = new System.Drawing.Size(404, 528);
            this.chatBox.TabIndex = 2;
            this.chatBox.TextChanged += new System.EventHandler(this.chatBox_TextChanged);
            // 
            // enterChatButton
            // 
            this.enterChatButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.enterChatButton.Enabled = false;
            this.enterChatButton.Location = new System.Drawing.Point(115, 86);
            this.enterChatButton.Margin = new System.Windows.Forms.Padding(4);
            this.enterChatButton.Name = "enterChatButton";
            this.enterChatButton.Size = new System.Drawing.Size(100, 26);
            this.enterChatButton.TabIndex = 3;
            this.enterChatButton.Text = "Enter Chat";
            this.enterChatButton.UseVisualStyleBackColor = true;
            this.enterChatButton.Click += new System.EventHandler(this.button2_Click);
            // 
            // connectButton
            // 
            this.connectButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.connectButton.Location = new System.Drawing.Point(13, 495);
            this.connectButton.Margin = new System.Windows.Forms.Padding(4);
            this.connectButton.Name = "connectButton";
            this.connectButton.Size = new System.Drawing.Size(186, 44);
            this.connectButton.TabIndex = 4;
            this.connectButton.Text = "Connect To Server";
            this.connectButton.UseVisualStyleBackColor = true;
            this.connectButton.Click += new System.EventHandler(this.button3_Click);
            // 
            // chatNumberBox
            // 
            this.chatNumberBox.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.chatNumberBox.Enabled = false;
            this.chatNumberBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chatNumberBox.Location = new System.Drawing.Point(7, 86);
            this.chatNumberBox.Margin = new System.Windows.Forms.Padding(4);
            this.chatNumberBox.Multiline = true;
            this.chatNumberBox.Name = "chatNumberBox";
            this.chatNumberBox.Size = new System.Drawing.Size(100, 26);
            this.chatNumberBox.TabIndex = 5;
            this.chatNumberBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // exitChatButton
            // 
            this.exitChatButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.exitChatButton.Enabled = false;
            this.exitChatButton.Location = new System.Drawing.Point(223, 86);
            this.exitChatButton.Margin = new System.Windows.Forms.Padding(4);
            this.exitChatButton.Name = "exitChatButton";
            this.exitChatButton.Size = new System.Drawing.Size(100, 26);
            this.exitChatButton.TabIndex = 6;
            this.exitChatButton.Text = "Exit Chat";
            this.exitChatButton.UseVisualStyleBackColor = true;
            this.exitChatButton.Click += new System.EventHandler(this.button4_Click);
            // 
            // infoText
            // 
            this.infoText.AutoSize = true;
            this.infoText.Location = new System.Drawing.Point(36, 66);
            this.infoText.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.infoText.Name = "infoText";
            this.infoText.Size = new System.Drawing.Size(0, 16);
            this.infoText.TabIndex = 7;
            this.infoText.Click += new System.EventHandler(this.label1_Click);
            // 
            // serverInfoText
            // 
            this.serverInfoText.AutoSize = true;
            this.serverInfoText.ForeColor = System.Drawing.Color.Red;
            this.serverInfoText.Location = new System.Drawing.Point(14, 475);
            this.serverInfoText.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.serverInfoText.Name = "serverInfoText";
            this.serverInfoText.Size = new System.Drawing.Size(93, 16);
            this.serverInfoText.TabIndex = 8;
            this.serverInfoText.Text = "Disconnected!";
            // 
            // usernameBox
            // 
            this.usernameBox.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.usernameBox.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.usernameBox.Location = new System.Drawing.Point(113, 12);
            this.usernameBox.Name = "usernameBox";
            this.usernameBox.Size = new System.Drawing.Size(232, 22);
            this.usernameBox.TabIndex = 9;
            this.usernameBox.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Red;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(5, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(102, 23);
            this.label1.TabIndex = 10;
            this.label1.Text = "Username:";
            this.label1.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // onlineUsersListBox
            // 
            this.onlineUsersListBox.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.onlineUsersListBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.onlineUsersListBox.FormattingEnabled = true;
            this.onlineUsersListBox.ItemHeight = 20;
            this.onlineUsersListBox.Location = new System.Drawing.Point(7, 151);
            this.onlineUsersListBox.Name = "onlineUsersListBox";
            this.onlineUsersListBox.Size = new System.Drawing.Size(108, 164);
            this.onlineUsersListBox.TabIndex = 11;
            this.onlineUsersListBox.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // ChatClient
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(889, 552);
            this.Controls.Add(this.onlineUsersListBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.usernameBox);
            this.Controls.Add(this.serverInfoText);
            this.Controls.Add(this.infoText);
            this.Controls.Add(this.exitChatButton);
            this.Controls.Add(this.chatNumberBox);
            this.Controls.Add(this.connectButton);
            this.Controls.Add(this.enterChatButton);
            this.Controls.Add(this.chatBox);
            this.Controls.Add(this.sendMessageButton);
            this.Controls.Add(this.messageBox);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ChatClient";
            this.Text = "Chat";
            this.Load += new System.EventHandler(this.ChatClient_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox messageBox;
        private System.Windows.Forms.Button sendMessageButton;
        private System.Windows.Forms.TextBox chatBox;
        private System.Windows.Forms.Button enterChatButton;
        private System.Windows.Forms.Button connectButton;
        private System.Windows.Forms.TextBox chatNumberBox;
        private System.Windows.Forms.Button exitChatButton;
        private System.Windows.Forms.Label infoText;
        private System.Windows.Forms.Label serverInfoText;
        private System.Windows.Forms.TextBox usernameBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox onlineUsersListBox;
    }
}

