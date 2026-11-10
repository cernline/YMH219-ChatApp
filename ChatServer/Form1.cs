using System.Net;
using System.Net.Sockets;
using ChatApp;

namespace ChatServer
{
    public partial class Form1 : Form
    {
        private TcpListener? listener;
        private bool calisiyor = false;
        private readonly List<BagliIstemci> istemciler = new List<BagliIstemci>();

        public Form1()
        {
            InitializeComponent();
        }

        private async void btnBaslat_Click(object sender, EventArgs e)
        {
            if (calisiyor)
            {
                Durdur();
                return;
            }

            if (!int.TryParse(txtPort.Text, out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Geçerli bir port girin (1-65535).", "Hata");
                return;
            }

            try
            {
                listener = new TcpListener(IPAddress.Any, port);
                listener.Start();
            }
            catch (SocketException ex)
            {
                MessageBox.Show("Sunucu başlatılamadı: " + ex.Message, "Hata");
                return;
            }

            calisiyor = true;
            btnBaslat.Text = "Sunucuyu Durdur";
            txtPort.Enabled = false;
            lblDurum.Text = "Durum: Dinleniyor";
            LogYaz("Sunucu " + port + " portunda başlatıldı.");

            await BaglantilariBekle();
        }

        private async Task BaglantilariBekle()
        {
            while (calisiyor)
            {
                try
                {
                    TcpClient tcp = await listener!.AcceptTcpClientAsync();
                    _ = IstemciyiDinle(tcp);
                }
                catch (Exception ex) when (ex is SocketException || ex is ObjectDisposedException)
                {
                    // Durdur çağrıldığında dinleme bu hatayla biter.
                    break;
                }
            }
        }

        private async Task IstemciyiDinle(TcpClient tcp)
        {
            BagliIstemci? istemci = null;
            try
            {
                StreamReader reader = new StreamReader(tcp.GetStream());

                // İstemci bağlanınca ilk satırda kullanıcı adını gönderiyor.
                string? ad = await reader.ReadLineAsync();
                if (string.IsNullOrWhiteSpace(ad))
                {
                    return;
                }

                istemci = new BagliIstemci(tcp, ad.Trim());
                istemciler.Add(istemci);
                lstIstemciler.Items.Add(istemci);
                LogYaz(istemci.Ad + " bağlandı.");

                string? satir;
                while ((satir = await reader.ReadLineAsync()) != null)
                {
                    ChatMessage? gelen = ChatMessage.FromLine(satir);
                    if (gelen == null)
                    {
                        continue;
                    }

                    // Gönderen adı sunucudaki kayıttan alınıyor.
                    ChatMessage mesaj = new ChatMessage(istemci.Ad, gelen.Text, gelen.Time);
                    lstMesajlar.Items.Add(mesaj.ToString());
                    await Yayinla(mesaj, istemci);
                }
            }
            catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException)
            {
                // Bağlantı koptu.
            }
            finally
            {
                tcp.Close();
                if (istemci != null && !IsDisposed)
                {
                    istemciler.Remove(istemci);
                    lstIstemciler.Items.Remove(istemci);
                    LogYaz(istemci.Ad + " ayrıldı.");
                }
            }
        }

        // Mesaj gönderen dışındaki tüm bağlı istemcilere iletiliyor.
        private async Task Yayinla(ChatMessage mesaj, BagliIstemci gonderen)
        {
            foreach (BagliIstemci istemci in istemciler.ToList())
            {
                if (istemci == gonderen)
                {
                    continue;
                }

                try
                {
                    await istemci.Writer.WriteLineAsync(mesaj.ToLine());
                }
                catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException)
                {
                    // Bu istemcinin bağlantısı kopmuş, kendi döngüsünde listeden çıkarılacak.
                }
            }
        }

        private void Durdur()
        {
            calisiyor = false;
            listener?.Stop();
            foreach (BagliIstemci istemci in istemciler.ToList())
            {
                istemci.Client.Close();
            }
            btnBaslat.Text = "Sunucuyu Başlat";
            txtPort.Enabled = true;
            lblDurum.Text = "Durum: Kapalı";
            LogYaz("Sunucu durduruldu.");
        }

        private void LogYaz(string metin)
        {
            lstMesajlar.Items.Add("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + metin);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (calisiyor)
            {
                Durdur();
            }
        }
    }
}
