using System.Globalization;

namespace ChatApp
{
    public class ChatMessage
    {
        public string Sender { get; }
        public string Text { get; }
        public DateTime Time { get; }

        public ChatMessage(string sender, string text, DateTime time)
        {
            Sender = sender;
            Text = text;
            Time = time;
        }

        // Ağ üzerinden gönderilecek satır: gönderen|saat|metin
        public string ToLine()
        {
            return Sender + "|" + Time.ToString("HH:mm:ss") + "|" + Text;
        }

        public static ChatMessage? FromLine(string line)
        {
            string[] parts = line.Split('|', 3);
            if (parts.Length != 3)
            {
                return null;
            }

            if (!DateTime.TryParseExact(parts[1], "HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime time))
            {
                return null;
            }

            return new ChatMessage(parts[0], parts[2], time);
        }

        public override string ToString()
        {
            return "[" + Time.ToString("HH:mm:ss") + "] " + Sender + ": " + Text;
        }
    }
}
