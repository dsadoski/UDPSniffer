namespace TCPUDPSniffer
{
    public class MessageString
    {
        public string messageType { get; set; }
        public List<string> elements { get; set; }
        public string raw { get; set; }

        public MessageString()
        {
            messageType = string.Empty;
            elements = new List<string>();
            raw = string.Empty;
        }
    }
}
