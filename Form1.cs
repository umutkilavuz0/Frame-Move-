namespace Game
{
    public partial class Form1 : Form
    {
        private Panel kare;

        private int dx = 5;   // X ekseninde hýz (+ saða, - sola)
        private int dy = 5;   // Y ekseni için 0 => sadece yatay; çapraz istersen 5 yap

        public Form1()
        {
            InitializeComponent();

            // Kare (Panel)
            kare = new Panel
            {
                Size = new Size(40, 40),
                BackColor = Color.DodgerBlue,
                Left = 10,
                Top = 50
            };
            Controls.Add(kare);

            // Timer
            t.Tick += T_Tick;
            t.Start();

            // Form yeniden boyutlanýnca sýnýr dýþýna taþmýþsa düzelt
            
            this.Shown += (s, e) =>
            {
                Ortala(kare);    // <-- ORTADAN BAÞLASIN
                t.Start();       // <-- sonra hareket etsin
            };
        }

        private void T_Tick(object sender, EventArgs e)
        {
            // Yeni konum
            kare.Left += dx;
            kare.Top += dy;

            // Sað/sol duvar kontrolü
            if (kare.Left <= 0)
            {
                kare.Left = 0;  // önemli,
                dx = -dx; // yönü ters çevir
            }
            else if (kare.Right >= this.ClientSize.Width)
            {
                kare.Left = this.ClientSize.Width - kare.Width; //önemli
                dx = -dx;
            }

            // Yukarý/aþaðý duvar kontrolü (dy != 0 ise anlamlý)
            if (kare.Top <= 0)
            {
                kare.Top = 0;
                dy = -dy;
            }
            else if (kare.Bottom >= this.ClientSize.Height)
            {
                kare.Top = this.ClientSize.Height - kare.Height;
                dy = -dy;
            }
        }

        // Kare form küçülünce görünür alan içinde kalsýn
        private void ClampToClient()
        {
            kare.Left = Math.Max(0, Math.Min(ClientSize.Width - kare.Width, kare.Left));
            kare.Top = Math.Max(0, Math.Min(ClientSize.Height - kare.Height, kare.Top));
        }
        private void Ortala(Control c)
        {
            c.Left = (this.ClientSize.Width - c.Width) / 2;
            c.Top = (this.ClientSize.Height - c.Height) / 2;
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            ClampToClient();
        }
    }
}
