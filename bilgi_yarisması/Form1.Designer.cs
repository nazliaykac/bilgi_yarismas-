namespace bilgi_yarisması
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            richTextBox1 = new RichTextBox();
            BtnA = new Button();
            BtnB = new Button();
            BtnC = new Button();
            BtnD = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            BtnSonra = new Button();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            Y = new Label();
            D = new Label();
            SruNo = new Label();
            label4 = new Label();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(12, 12);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(484, 258);
            richTextBox1.TabIndex = 0;
            richTextBox1.Text = "";
            // 
            // BtnA
            // 
            BtnA.Location = new Point(12, 276);
            BtnA.Name = "BtnA";
            BtnA.Size = new Size(239, 50);
            BtnA.TabIndex = 1;
            BtnA.Text = "A";
            BtnA.UseVisualStyleBackColor = true;
            BtnA.Click += BtnA_Click;
            // 
            // BtnB
            // 
            BtnB.Location = new Point(257, 276);
            BtnB.Name = "BtnB";
            BtnB.Size = new Size(239, 50);
            BtnB.TabIndex = 2;
            BtnB.Text = "B";
            BtnB.UseVisualStyleBackColor = true;
            BtnB.Click += BtnB_Click;
            // 
            // BtnC
            // 
            BtnC.Location = new Point(12, 332);
            BtnC.Name = "BtnC";
            BtnC.Size = new Size(239, 50);
            BtnC.TabIndex = 3;
            BtnC.Text = "C";
            BtnC.UseVisualStyleBackColor = true;
            BtnC.Click += BtnC_Click;
            // 
            // BtnD
            // 
            BtnD.Location = new Point(257, 332);
            BtnD.Name = "BtnD";
            BtnD.Size = new Size(239, 50);
            BtnD.TabIndex = 4;
            BtnD.Text = "D";
            BtnD.UseVisualStyleBackColor = true;
            BtnD.Click += BtnD_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(536, 28);
            label1.Name = "label1";
            label1.Size = new Size(74, 20);
            label1.TabIndex = 5;
            label1.Text = "Soru No:  ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(536, 76);
            label2.Name = "label2";
            label2.Size = new Size(70, 20);
            label2.TabIndex = 6;
            label2.Text = "Doğru:    ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(536, 115);
            label3.Name = "label3";
            label3.Size = new Size(69, 20);
            label3.TabIndex = 7;
            label3.Text = "Yanlış:     ";
            // 
            // BtnSonra
            // 
            BtnSonra.Location = new Point(536, 181);
            BtnSonra.Name = "BtnSonra";
            BtnSonra.Size = new Size(239, 50);
            BtnSonra.TabIndex = 8;
            BtnSonra.Text = "Sonraki";
            BtnSonra.UseVisualStyleBackColor = true;
            BtnSonra.Click += BtnSonra_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(514, 251);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(128, 122);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            pictureBox1.Visible = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(648, 251);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(128, 122);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 10;
            pictureBox2.TabStop = false;
            pictureBox2.Visible = false;
            // 
            // Y
            // 
            Y.AutoSize = true;
            Y.Location = new Point(616, 125);
            Y.Name = "Y";
            Y.Size = new Size(17, 20);
            Y.TabIndex = 11;
            Y.Text = "0";
            // 
            // D
            // 
            D.AutoSize = true;
            D.Location = new Point(616, 76);
            D.Name = "D";
            D.Size = new Size(17, 20);
            D.TabIndex = 12;
            D.Text = "0";
            // 
            // SruNo
            // 
            SruNo.AutoSize = true;
            SruNo.Location = new Point(616, 28);
            SruNo.Name = "SruNo";
            SruNo.Size = new Size(17, 20);
            SruNo.TabIndex = 13;
            SruNo.Text = "0";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(344, 414);
            label4.Name = "label4";
            label4.Size = new Size(50, 20);
            label4.TabIndex = 14;
            label4.Text = "label4";
            label4.Visible = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(344, 447);
            label5.Name = "label5";
            label5.Size = new Size(50, 20);
            label5.TabIndex = 15;
            label5.Text = "label5";
            label5.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 529);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(SruNo);
            Controls.Add(D);
            Controls.Add(Y);
            Controls.Add(pictureBox2);
            Controls.Add(BtnSonra);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(BtnD);
            Controls.Add(BtnC);
            Controls.Add(BtnB);
            Controls.Add(BtnA);
            Controls.Add(richTextBox1);
            Controls.Add(pictureBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox richTextBox1;
        private Button BtnA;
        private Button BtnB;
        private Button BtnC;
        private Button BtnD;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button BtnSonra;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Label Y;
        private Label D;
        private Label SruNo;
        private Label label4;
        private Label label5;
    }
}
