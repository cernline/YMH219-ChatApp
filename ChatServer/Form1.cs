using System.Net;
using System.Net.Sockets;

namespace ChatServer
{
    public partial class Form1 : Form
    {
        private TcpListener? listener;
        private bool calisiyor = false;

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
                    TcpClient istemci = await listener!.AcceptTcpClientAsync();
                    LogYaz("Yeni bağlantı: " + istemci.Client.RemoteEndPoint);
                    istemci.Close();
                }
                catch (Exception ex) when (ex is SocketException || ex is ObjectDisposedException)
                {
                    // Durdur çağrıldığında dinleme bu hatayla biter.
                    break;
                }
            }
        }

        private void Durdur()
        {
            calisiyor = false;
            listener?.Stop();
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
