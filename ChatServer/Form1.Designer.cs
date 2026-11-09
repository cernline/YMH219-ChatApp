namespace ChatServer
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
            lblPort = new Label();
            txtPort = new TextBox();
            btnBaslat = new Button();
            lblDurum = new Label();
            lblIstemciler = new Label();
            lstIstemciler = new ListBox();
            lblMesajlar = new Label();
            lstMesajlar = new ListBox();
            SuspendLayout();
            //
            // lblPort
            //
            lblPort.AutoSize = true;
            lblPort.Location = new Point(12, 15);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(38, 20);
            lblPort.TabIndex = 0;
            lblPort.Text = "Port:";
            //
            // txtPort
            //
            txtPort.Location = new Point(56, 12);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(70, 27);
            txtPort.TabIndex = 1;
            txtPort.Text = "5000";
            //
            // btnBaslat
            //
            btnBaslat.Location = new Point(140, 11);
            btnBaslat.Name = "btnBaslat";
            btnBaslat.Size = new Size(140, 29);
            btnBaslat.TabIndex = 2;
            btnBaslat.Text = "Sunucuyu Başlat";
            btnBaslat.UseVisualStyleBackColor = true;
            btnBaslat.Click += btnBaslat_Click;
            //
            // lblDurum
            //
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(295, 15);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(100, 20);
            lblDurum.TabIndex = 3;
            lblDurum.Text = "Durum: Kapalı";
            //
            // lblIstemciler
            //
            lblIstemciler.AutoSize = true;
            lblIstemciler.Location = new Point(12, 50);
            lblIstemciler.Name = "lblIstemciler";
            lblIstemciler.Size = new Size(116, 20);
            lblIstemciler.TabIndex = 4;
            lblIstemciler.Text = "Bağlı İstemciler";
            //
            // lstIstemciler
            //
            lstIstemciler.FormattingEnabled = true;
            lstIstemciler.Location = new Point(12, 73);
            lstIstemciler.Name = "lstIstemciler";
            lstIstemciler.Size = new Size(200, 344);
            lstIstemciler.TabIndex = 5;
            //
            // lblMesajlar
            //
            lblMesajlar.AutoSize = true;
            lblMesajlar.Location = new Point(225, 50);
            lblMesajlar.Name = "lblMesajlar";
            lblMesajlar.Size = new Size(65, 20);
            lblMesajlar.TabIndex = 6;
            lblMesajlar.Text = "Mesajlar";
            //
            // lstMesajlar
            //
            lstMesajlar.FormattingEnabled = true;
            lstMesajlar.Location = new Point(225, 73);
            lstMesajlar.Name = "lstMesajlar";
            lstMesajlar.Size = new Size(403, 344);
            lstMesajlar.TabIndex = 7;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(640, 430);
            Controls.Add(lstMesajlar);
            Controls.Add(lblMesajlar);
            Controls.Add(lstIstemciler);
            Controls.Add(lblIstemciler);
            Controls.Add(lblDurum);
            Controls.Add(btnBaslat);
            Controls.Add(txtPort);
            Controls.Add(lblPort);
            Name = "Form1";
            Text = "Sohbet Sunucusu";
            FormClosing += Form1_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPort;
        private TextBox txtPort;
        private Button btnBaslat;
        private Label lblDurum;
        private Label lblIstemciler;
        private ListBox lstIstemciler;
        private Label lblMesajlar;
        private ListBox lstMesajlar;
    }
}
