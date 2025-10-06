namespace bilgi_yarisması
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        int soruNo, yanlis, Dogru = 0;
        private void BtnSonra_Click(object sender, EventArgs e)
        {
            BtnA.Enabled = true;
            BtnB.Enabled = true;
            BtnC.Enabled = true;
            BtnD.Enabled = true;
            BtnSonra.Enabled = false;
            pictureBox1.Visible = false;
            pictureBox2.Visible = false;
            soruNo++;
            SruNo.Text = soruNo.ToString();//soru numarasını + arrttırıp labela yazma işlemi
            if (soruNo == 1)
            {
                richTextBox1.Text = "Cumhuriyet Kaç Yılında İlan Edilmiştir?";
                BtnA.Text = "1923";
                BtnB.Text = "1950";
                BtnC.Text = "1930";
                BtnD.Text = "1920";
                label4.Text = "1923";
            }
            if (soruNo == 2)
            {
                richTextBox1.Text = "Hangi şehir ege bölgesinde bulunmaz";
                BtnA.Text = "İzmir";
                BtnB.Text = "Balıkesir";
                BtnC.Text = "Aydın";
                BtnD.Text = "Manisa";
                label4.Text = "Balıkesir";
            }
            if (soruNo == 3)
            {
                richTextBox1.Text = "Son Kuşlar kitabı hangi yazara aittir.";
                BtnA.Text = "Sait Faik";
                BtnB.Text = "Cemal Süreya";
                BtnC.Text = "Atilla İlhan";
                BtnD.Text = "Reşat Nuri";
                label4.Text = "Sait Faik";
                BtnSonra.Text = "Sonuçla";

            }
            if (soruNo == 4) {

                BtnA.Enabled = false;
                BtnB.Enabled = false;
                BtnC.Enabled = false;
                BtnD.Enabled = false;
                MessageBox.Show  ("Doğru:"+Dogru+ "\n"+"Yanlış:" +yanlis);

            }



        }

        private void BtnA_Click(object sender, EventArgs e)
        {
            BtnA.Enabled = false;
            BtnB.Enabled = false;
            BtnC.Enabled = false;
            BtnD.Enabled = false;
            BtnSonra.Enabled = true;
            label5.Text = BtnA.Text;
            if (label4.Text == label5.Text)
            {
                Dogru++;
                D.Text = Dogru.ToString();
                pictureBox1.Visible = true;
            }
            else
            {
                yanlis++;
                Y.Text = yanlis.ToString();
                pictureBox2.Visible = true;
            }

        }

        private void BtnB_Click(object sender, EventArgs e)
        {
            BtnA.Enabled = false;
            BtnB.Enabled = false;
            BtnC.Enabled = false;
            BtnD.Enabled = false;
            BtnSonra.Enabled = true;
            label5.Text = BtnB.Text;
            if (label4.Text == label5.Text)
            {
                Dogru++;
                D.Text = Dogru.ToString();
                pictureBox1.Visible = true;
            }
            else
            {
                yanlis++;
                Y.Text = yanlis.ToString();
                pictureBox2.Visible = true;
            }
        }

        private void BtnC_Click(object sender, EventArgs e)
        {
            BtnA.Enabled = false;
            BtnB.Enabled = false;
            BtnC.Enabled = false;
            BtnD.Enabled = false;
            BtnSonra.Enabled = true;
            label5.Text = BtnC.Text;
            if (label4.Text == label5.Text)
            {
                Dogru++;
                D.Text = Dogru.ToString();
                pictureBox1.Visible = true;
            }
            else
            {
                yanlis++;
                Y.Text = yanlis.ToString();
                pictureBox2.Visible = true;
            }

        }

        private void BtnD_Click(object sender, EventArgs e)
        {
            BtnA.Enabled = false;
            BtnB.Enabled = false;
            BtnC.Enabled = false;
            BtnD.Enabled = false;
            BtnSonra.Enabled = true;
            label5.Text = BtnD.Text;
            if (label4.Text == label5.Text)
            {
                Dogru++;
                D.Text = Dogru.ToString();
                pictureBox1.Visible = true;
            }
            else
            {
                yanlis++;
                Y.Text = yanlis.ToString();
                pictureBox2.Visible = true;
            }
        }
    }
}
