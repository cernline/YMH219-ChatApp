using System.Net.Sockets;
using ChatApp;

namespace ChatClient
{
    public partial class Form1 : Form
    {
        private TcpClient? istemci;
        private StreamReader? reader;
        private StreamWriter? writer;
        private string kullaniciAdi = "";

        public Form1()
        {
            InitializeComponent();
        }

        private async void btnBaglan_Click(object sender, EventArgs e)
        {
            string ad = txtKullanici.Text.Trim();
            if (ad == "" || ad.Contains('|'))
            {
                MessageBox.Show("Geçerli bir kullanıcı adı girin (| karakteri kullanılamaz).", "Uyarı");
                return;
            }

            if (!int.TryParse(txtPort.Text, out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Geçerli bir port girin (1-65535).", "Uyarı");
                return;
            }

            if (txtSunucu.Text.Trim() == "")
            {
                MessageBox.Show("Sunucu adresini girin.", "Uyarı");
                return;
            }

            try
            {
                istemci = new TcpClient();
                await istemci.ConnectAsync(txtSunucu.Text.Trim(), port);
                NetworkStream stream = istemci.GetStream();
                reader = new StreamReader(stream);
                writer = new StreamWriter(stream) { AutoFlush = true };

                // İlk satır olarak kullanıcı adı gönderiliyor.
                await writer.WriteLineAsync(ad);
            }
            catch (Exception ex) when (ex is SocketException || ex is IOException)
            {
                istemci?.Close();
                istemci = null;
                MessageBox.Show("Sunucuya bağlanılamadı. Sunucunun açık olduğundan ve adres/port bilgisinin doğru olduğundan emin olun.\n\n" + ex.Message, "Bağlantı Hatası");
                return;
            }

            kullaniciAdi = ad;
            BaglantiDurumu(true);
            MesajYaz("Sunucuya bağlanıldı.");

            await MesajlariDinle(reader);
        }

        // Sunucudan gelen diğer kullanıcıların mesajları
        private async Task MesajlariDinle(StreamReader okuyucu)
        {
            try
            {
                string? satir;
                while ((satir = await okuyucu.ReadLineAsync()) != null)
                {
                    ChatMessage? mesaj = ChatMessage.FromLine(satir);
                    if (mesaj != null)
                    {
                        lstMesajlar.Items.Add(mesaj.ToString());
                    }
                }
            }
            catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException)
            {
                // Bağlantı koptu, aşağıda kullanıcıya bildiriliyor.
            }

            // Bağlantıyı kullanıcı kesmediyse sunucu kapanmış ya da bağlantı kopmuştur.
            if (reader == okuyucu && !IsDisposed)
            {
                BaglantiyiKapat();
                MesajYaz("Sunucu ile bağlantı koptu.");
                MessageBox.Show("Sunucu ile bağlantı koptu.", "Bağlantı Hatası");
            }
        }

        private async void btnGonder_Click(object sender, EventArgs e)
        {
            string metin = txtMesaj.Text.Trim();
            if (metin == "" || writer == null)
            {
                return;
            }

            ChatMessage mesaj = new ChatMessage(kullaniciAdi, metin, DateTime.Now);
            try
            {
                await writer.WriteLineAsync(mesaj.ToLine());
            }
            catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException)
            {
                BaglantiyiKapat();
                MesajYaz("Mesaj gönderilemedi, bağlantı kesildi.");
                MessageBox.Show("Mesaj gönderilemedi. Sunucu ile bağlantı kesildi.", "Bağlantı Hatası");
                return;
            }

            lstMesajlar.Items.Add(mesaj.ToString());
            txtMesaj.Clear();
        }

        private void btnKes_Click(object sender, EventArgs e)
        {
            BaglantiyiKapat();
            MesajYaz("Bağlantı kesildi.");
        }

        private void BaglantiyiKapat()
        {
            istemci?.Close();
            istemci = null;
            reader = null;
            writer = null;
            BaglantiDurumu(false);
        }

        private void BaglantiDurumu(bool bagli)
        {
            btnBaglan.Enabled = !bagli;
            btnKes.Enabled = bagli;
            btnGonder.Enabled = bagli;
            txtSunucu.Enabled = !bagli;
            txtPort.Enabled = !bagli;
            txtKullanici.Enabled = !bagli;
            lblDurum.Text = bagli ? "Durum: Bağlı (" + kullaniciAdi + ")" : "Durum: Bağlı değil";
        }

        private void MesajYaz(string metin)
        {
            lstMesajlar.Items.Add("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + metin);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            istemci?.Close();
        }
    }
}
