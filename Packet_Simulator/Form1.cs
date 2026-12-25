using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Packet_Simulator
{
    public partial class Form1 : Form
    {
        Client sender = new Client();
        Host receiver = new Host();
        public Form1()
        {
            InitializeComponent();

            btnCreatePackets.Click += btnCreatePackets_Click;
            btnSendPackets.Click += btnSendPackets_Click;

            btnSendPackets.Enabled = false;

            dgvPackets.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvPackets.ReadOnly = true;
            dgvPackets.AllowUserToAddRows = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dgvPackets_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnCreatePackets_Click(object sender, EventArgs e)
        {
            string message = txtMessage.Text;

            if (string.IsNullOrWhiteSpace(message))
            {
                MessageBox.Show("Please enter a message first!");
                return;
            }

            receiver.ClearReceivedPackets();

            // Create packets
            this.sender.CreatePackets(message);

            // Display packets in DataGridView
            dgvPackets.DataSource = null;
            dgvPackets.DataSource = this.sender.CreatedPackets;

            // Clear previous output
            txtOutput.Clear();

            btnSendPackets.Enabled =
                this.sender.PacketQueue.Count > 0;
        }

        private void btnSendPackets_Click(object sender, EventArgs e)
        {
            // Send packets to receiver
            this.sender.SendPackets(receiver);

            // Reassemble received message
            string result = receiver.ReassembleMessage();

            // Display reconstructed message
            txtOutput.Text = result;

            MessageBox.Show("Transmission completed successfully!");

            btnSendPackets.Enabled = false;
        
    }
    }
}
