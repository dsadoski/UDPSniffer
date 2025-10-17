using System.Net.Sockets;
using System.Text;

namespace TCPUDPSniffer
{
    public partial class Form1 : Form
    {
        private UdpClient udpClient;
        private int listenPort = 10110; // change this to your desired UDP port
        private bool listening = false;
        List<MessageString> messageStrings = new List<MessageString>();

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
                        var message = Encoding.ASCII.GetString(result.Buffer);
                        var elements = new List<string>(message.Split(","));
                        var messageType = elements[0];

                        if (message.ToLower().Contains("pgn"))
                        {
                            Invoke(new Action(() =>
                            {
                                textBox1.Text += message + "\r\n";
                            }));
                        }
                        else
                        {

                            var index = messageStrings.FindIndex(m => m.messageType == messageType);
                            if (index != -1)
                            {
                                messageStrings[index].raw = message;
                                messageStrings[index].elements = elements;
                            }
                            else
                            {
                                MessageString messageString = new MessageString()
                                {
                                    raw = message,
                                    elements = elements,
                                    messageType = elements[0]
                                };
                                messageStrings.Add(messageString);
                                messageStrings = messageStrings.OrderBy(m => m.raw).ToList();

                            }

                            // Update UI thread safely
                            Invoke(new Action(() =>
                            {
                                //listBox1.Items.Add($"{message.Trim()}");
                                listBox1.Items.Clear();
                                foreach (var m in messageStrings)
                                {
                                    listBox1.Items.Add(m.raw);
                                }
                                listBox1.TopIndex = listBox1.Items.Count - 1; // auto scroll
                            }));
                        }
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

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
