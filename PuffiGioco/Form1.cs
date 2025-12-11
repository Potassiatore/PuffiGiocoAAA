namespace PuffiGioco
{
    public partial class Form1 : Form
    {
        private PictureBox[,] ArenaDiGioco = new PictureBox[10, 10];
        private Random r = new();
        int TurnoCheGioca = 1;
        private Puffo puffo;
        private Gargamella gargamella;
        private Giocatore giocatoreCorrente;





        public Form1()
        {
            InitializeComponent();
            PopolaTableLayoutConPictureBox();
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;

            puffo = new Puffo(r.Next(1, 10), r.Next(1, 10));
            puffo.Immagine = Image.FromFile("puffo.png");

            gargamella = new Gargamella(r.Next(1, 10), r.Next(1, 10));
            gargamella.Immagine = Image.FromFile("gargamella.png");

            InserisciGiocatore(puffo);
            InserisciGiocatore(gargamella);

            // Prima il Puffo
            giocatoreCorrente = puffo;

            // Collegamento unico handler
            SuButton.Tag = "SU";
            GiuButton.Tag = "GIU";
            DestraButton.Tag = "DESTRA";
            SinistraButton.Tag = "SINISTRA";

            SuButton.Click += Movimento_Click;
            GiuButton.Click += Movimento_Click;
            DestraButton.Click += Movimento_Click;
            SinistraButton.Click += Movimento_Click;
        }

        private void Movimento_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            string direzione = btn.Tag.ToString();

            int dx = 0, dy = 0;

            switch (direzione)
            {
                case "SU": dy = -1; break;
                case "GIU": dy = 1; break;
                case "DESTRA": dx = 1; break;
                case "SINISTRA": dx = -1; break;
            }

            // Provo a muovere il giocatore attuale
            bool mosso = MuoviGiocatore(giocatoreCorrente, dx, dy);

            if (!mosso)
                return;

            // Cambio turno
            if (giocatoreCorrente == puffo)
            {
                giocatoreCorrente = gargamella;
            }
            else
            {
                giocatoreCorrente = puffo;
            }
        }

        private bool MuoviGiocatore(Giocatore g, int dx, int dy)
        {
            pictureBox1.Image = giocatoreCorrente.Immagine;
            int oldX = (int)g.Posizione.X;
            int oldY = (int)g.Posizione.Y;

            int newX = oldX + dx;
            int newY = oldY + dy;

            // Controllo confini
            if (newX < 0 || newX >= 10 || newY < 0 || newY >= 10)
                return false;

            // Controllo collisione con altro giocatore
            if ((g == puffo && newX == gargamella.Posizione.X && newY == gargamella.Posizione.Y) ||
                (g == gargamella && newX == puffo.Posizione.X && newY == puffo.Posizione.Y))
            {
                MessageBox.Show("Collisione! Hai trovato l'altro giocatore!");
                return false;
            }

            // Pulisco la cella precedente
            ArenaDiGioco[oldY, oldX].Image = null;
            ArenaDiGioco[oldY, oldX].BackColor = Color.LightGreen;

            // Aggiorno posizione
            g.Posizione = new Giocatore.Punto(newX, newY);

            // Inserisco nella nuova cella
            InserisciGiocatore(g);
            return true;
        }

        public void InserisciGiocatore(Giocatore g)
        {
            int x = (int)g.Posizione.X;
            int y = (int)g.Posizione.Y;

            PictureBox cella = ArenaDiGioco[y, x];

            if (g.Immagine != null)
                cella.Image = g.Immagine;
            else
                cella.BackColor = Color.Blue;
        }
        private void PopolaTableLayoutConPictureBox()
        {
            for (int r = 0; r < 10; r++)
            {
                for (int c = 0; c < 10; c++)
                {
                    PictureBox pb = new PictureBox();
                    pb.Dock = DockStyle.Fill;
                    pb.SizeMode = PictureBoxSizeMode.StretchImage;
                    pb.BackColor = Color.LightGreen;
                    ArenaDiGioco[r, c] = pb;
                    tableLayoutPanel2.Controls.Add(pb, c, r);
                }
            }
        }
        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void GiuButton_Click(object sender, EventArgs e)
        {

        }

        private void SuButton_Click(object sender, EventArgs e)
        {

        }

        private void DestraButton_Click(object sender, EventArgs e)
        {

        }

        private void SinistraButton_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}