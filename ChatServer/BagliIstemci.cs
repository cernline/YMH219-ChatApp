using System.Net.Sockets;

namespace ChatServer
{
    public class BagliIstemci
    {
        public TcpClient Client { get; }
        public StreamWriter Writer { get; }
        public string Ad { get; }
        public string Adres { get; }
        public DateTime BaglanmaZamani { get; }

        public BagliIstemci(TcpClient client, string ad)
        {
            Client = client;
            Ad = ad;
            Writer = new StreamWriter(client.GetStream()) { AutoFlush = true };
            Adres = client.Client.RemoteEndPoint?.ToString() ?? "-";
            BaglanmaZamani = DateTime.Now;
        }

        // Sunucudaki listede görünen satır
        public override string ToString()
        {
            return Ad + " - " + Adres + " (" + BaglanmaZamani.ToString("HH:mm") + ")";
        }
    }
}
