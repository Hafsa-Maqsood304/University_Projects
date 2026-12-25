namespace Packet_Simulator
{
    partial class Form1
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtMessage = new System.Windows.Forms.TextBox();
            this.btnCreatePackets = new System.Windows.Forms.Button();
            this.btnSendPackets = new System.Windows.Forms.Button();
            this.dgvPackets = new System.Windows.Forms.DataGridView();
            this.lblOutput = new System.Windows.Forms.Label();
            this.txtOutput = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPackets)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(62, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(129, 20);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Packet Simulator";
            // 
            // txtMessage
            // 
            this.txtMessage.Location = new System.Drawing.Point(57, 99);
            this.txtMessage.Multiline = true;
            this.txtMessage.Name = "txtMessage";
            this.txtMessage.Size = new System.Drawing.Size(1015, 42);
            this.txtMessage.TabIndex = 1;
            // 
            // btnCreatePackets
            // 
            this.btnCreatePackets.Location = new System.Drawing.Point(57, 166);
            this.btnCreatePackets.Name = "btnCreatePackets";
            this.btnCreatePackets.Size = new System.Drawing.Size(504, 39);
            this.btnCreatePackets.TabIndex = 2;
            this.btnCreatePackets.Text = "Create Packets";
            this.btnCreatePackets.UseVisualStyleBackColor = true;
            this.btnCreatePackets.Click += new System.EventHandler(this.btnCreatePackets_Click);
            // 
            // btnSendPackets
            // 
            this.btnSendPackets.Location = new System.Drawing.Point(592, 166);
            this.btnSendPackets.Name = "btnSendPackets";
            this.btnSendPackets.Size = new System.Drawing.Size(480, 39);
            this.btnSendPackets.TabIndex = 3;
            this.btnSendPackets.Text = "Send Packets";
            this.btnSendPackets.UseVisualStyleBackColor = true;
            this.btnSendPackets.Click += new System.EventHandler(this.btnSendPackets_Click);
            // 
            // dgvPackets
            // 
            this.dgvPackets.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPackets.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPackets.Location = new System.Drawing.Point(57, 260);
            this.dgvPackets.Name = "dgvPackets";
            this.dgvPackets.ReadOnly = true;
            this.dgvPackets.RowHeadersWidth = 62;
            this.dgvPackets.RowTemplate.Height = 28;
            this.dgvPackets.Size = new System.Drawing.Size(1015, 226);
            this.dgvPackets.TabIndex = 4;
            this.dgvPackets.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPackets_CellContentClick);
            // 
            // lblOutput
            // 
            this.lblOutput.AutoSize = true;
            this.lblOutput.Location = new System.Drawing.Point(53, 517);
            this.lblOutput.Name = "lblOutput";
            this.lblOutput.Size = new System.Drawing.Size(187, 20);
            this.lblOutput.TabIndex = 5;
            this.lblOutput.Text = "Reconstructed Message:";
            // 
            // txtOutput
            // 
            this.txtOutput.Location = new System.Drawing.Point(57, 549);
            this.txtOutput.Multiline = true;
            this.txtOutput.Name = "txtOutput";
            this.txtOutput.ReadOnly = true;
            this.txtOutput.Size = new System.Drawing.Size(1015, 46);
            this.txtOutput.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(62, 221);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(143, 20);
            this.label1.TabIndex = 7;
            this.label1.Text = "Packet Information";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(62, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(130, 20);
            this.label2.TabIndex = 8;
            this.label2.Text = "Enter a Message";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1134, 642);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtOutput);
            this.Controls.Add(this.lblOutput);
            this.Controls.Add(this.dgvPackets);
            this.Controls.Add(this.btnSendPackets);
            this.Controls.Add(this.btnCreatePackets);
            this.Controls.Add(this.txtMessage);
            this.Controls.Add(this.lblTitle);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPackets)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtMessage;
        private System.Windows.Forms.Button btnCreatePackets;
        private System.Windows.Forms.Button btnSendPackets;
        private System.Windows.Forms.DataGridView dgvPackets;
        private System.Windows.Forms.Label lblOutput;
        private System.Windows.Forms.TextBox txtOutput;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}

