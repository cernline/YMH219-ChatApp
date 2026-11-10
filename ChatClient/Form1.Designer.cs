namespace ChatClient
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblSunucu = new Label();
            txtSunucu = new TextBox();
            lblPort = new Label();
            txtPort = new TextBox();
            lblKullanici = new Label();
            txtKullanici = new TextBox();
            btnBaglan = new Button();
            btnKes = new Button();
            lblDurum = new Label();
            lstMesajlar = new ListBox();
            txtMesaj = new TextBox();
            btnGonder = new Button();
            SuspendLayout();
            //
            // lblSunucu
            //
            lblSunucu.AutoSize = true;
            lblSunucu.Location = new Point(12, 15);
            lblSunucu.Name = "lblSunucu";
            lblSunucu.Size = new Size(58, 20);
            lblSunucu.TabIndex = 0;
            lblSunucu.Text = "Sunucu:";
            //
            // txtSunucu
            //
            txtSunucu.Location = new Point(76, 12);
            txtSunucu.Name = "txtSunucu";
            txtSunucu.Size = new Size(110, 27);
            txtSunucu.TabIndex = 1;
            txtSunucu.Text = "127.0.0.1";
            //
            // lblPort
            //
            lblPort.AutoSize = true;
            lblPort.Location = new Point(196, 15);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(38, 20);
            lblPort.TabIndex = 2;
            lblPort.Text = "Port:";
            //
            // txtPort
            //
            txtPort.Location = new Point(240, 12);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(60, 27);
            txtPort.TabIndex = 3;
            txtPort.Text = "5000";
            //
            // lblKullanici
            //
            lblKullanici.AutoSize = true;
            lblKullanici.Location = new Point(312, 15);
            lblKullanici.Name = "lblKullanici";
            lblKullanici.Size = new Size(97, 20);
            lblKullanici.TabIndex = 4;
            lblKullanici.Text = "Kullanıcı Adı:";
            //
            // txtKullanici
            //
            txtKullanici.Location = new Point(415, 12);
            txtKullanici.Name = "txtKullanici";
            txtKullanici.Size = new Size(213, 27);
            txtKullanici.TabIndex = 5;
            //
            // btnBaglan
            //
            btnBaglan.Location = new Point(12, 47);
            btnBaglan.Name = "btnBaglan";
            btnBaglan.Size = new Size(100, 29);
            btnBaglan.TabIndex = 6;
            btnBaglan.Text = "Bağlan";
            btnBaglan.UseVisualStyleBackColor = true;
            btnBaglan.Click += btnBaglan_Click;
            //
            // btnKes
            //
            btnKes.Enabled = false;
            btnKes.Location = new Point(120, 47);
            btnKes.Name = "btnKes";
            btnKes.Size = new Size(130, 29);
            btnKes.TabIndex = 7;
            btnKes.Text = "Bağlantıyı Kes";
            btnKes.UseVisualStyleBackColor = true;
            btnKes.Click += btnKes_Click;
            //
            // lblDurum
            //
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(262, 51);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(117, 20);
            lblDurum.TabIndex = 8;
            lblDurum.Text = "Durum: Bağlı değil";
            //
            // lstMesajlar
            //
            lstMesajlar.FormattingEnabled = true;
            lstMesajlar.Location = new Point(12, 84);
            lstMesajlar.Name = "lstMesajlar";
            lstMesajlar.Size = new Size(616, 304);
            lstMesajlar.TabIndex = 9;
            //
            // txtMesaj
            //
            txtMesaj.Location = new Point(12, 400);
            txtMesaj.Name = "txtMesaj";
            txtMesaj.Size = new Size(498, 27);
            txtMesaj.TabIndex = 10;
            //
            // btnGonder
            //
            btnGonder.Enabled = false;
            btnGonder.Location = new Point(518, 399);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(110, 29);
            btnGonder.TabIndex = 11;
            btnGonder.Text = "Mesaj Gönder";
            btnGonder.UseVisualStyleBackColor = true;
            btnGonder.Click += btnGonder_Click;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(640, 440);
            Controls.Add(btnGonder);
            Controls.Add(txtMesaj);
            Controls.Add(lstMesajlar);
            Controls.Add(lblDurum);
            Controls.Add(btnKes);
            Controls.Add(btnBaglan);
            Controls.Add(txtKullanici);
            Controls.Add(lblKullanici);
            Controls.Add(txtPort);
            Controls.Add(lblPort);
            Controls.Add(txtSunucu);
            Controls.Add(lblSunucu);
            Name = "Form1";
            AcceptButton = btnGonder;
            Text = "Sohbet İstemcisi";
            FormClosing += Form1_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSunucu;
        private TextBox txtSunucu;
        private Label lblPort;
        private TextBox txtPort;
        private Label lblKullanici;
        private TextBox txtKullanici;
        private Button btnBaglan;
        private Button btnKes;
        private Label lblDurum;
        private ListBox lstMesajlar;
        private TextBox txtMesaj;
        private Button btnGonder;
    }
}
