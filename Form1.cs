using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TCPUDPSniffer
{
    public partial class Form1 : Form
    {
        private UdpClient udpClient;
        private int listenPort = 10110; // change this to your desired UDP port
        private bool listening = false;
        public Form1()
        {
            InitializeComponent();
            StartListening();
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private async void StartListening()
        {
            udpClient = new UdpClient(listenPort);
            listening = true;
            listBox1.Items.Add($"Listening on UDP port {listenPort}...");



            await Task.Run(async () =>
            {
                while (listening)
                {
                    try
                    {
                        UdpReceiveResult result = await udpClient.ReceiveAsync();
                        string message = Encoding.ASCII.GetString(result.Buffer);

                        // Update UI thread safely
                        Invoke(new Action(() =>
                        {
                            listBox1.Items.Add($"{DateTime.Now:T} | {message.Trim()}");
                            listBox1.TopIndex = listBox1.Items.Count - 1; // auto scroll
                        }));
                    }
                    catch (ObjectDisposedException)
                    {
                        break;
                    }
                    catch (Exception ex)
                    {
                        Invoke(new Action(() =>
                        {
                            listBox1.Items.Add($"Error: {ex.Message}");
                        }));
                    }
                }
            });
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            listening = false;
            udpClient?.Close();
            base.OnFormClosing(e);
        }
    }
}
