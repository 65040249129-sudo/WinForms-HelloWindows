namespace WinForms_HelloWindows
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
            button1 = new Button();
            textBox1 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            button2 = new Button();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            btngo = new Button();
            txtradians = new TextBox();
            lblresult = new Label();
            label5 = new Label();
            label4 = new Label();
            groupBox3 = new GroupBox();
            btngo2 = new Button();
            lblresult2 = new Label();
            texthigh = new TextBox();
            txtbase = new TextBox();
            label7 = new Label();
            label6 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(293, 176);
            button1.Margin = new Padding(4);
            button1.Name = "button1";
            button1.Size = new Size(129, 41);
            button1.TabIndex = 0;
            button1.Text = "ทดสอบ";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            button1.MouseHover += button1_MouseHover;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(197, 15);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ScrollBars = ScrollBars.Vertical;
            textBox1.Size = new Size(360, 154);
            textBox1.TabIndex = 1;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(59, 40);
            label1.Name = "label1";
            label1.Size = new Size(0, 28);
            label1.TabIndex = 2;
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(317, 221);
            label2.Name = "label2";
            label2.Size = new Size(65, 28);
            label2.TabIndex = 3;
            label2.Text = "label2";
            // 
            // label3
            // 
            label3.BackColor = SystemColors.Control;
            label3.Location = new Point(383, 249);
            label3.Name = "label3";
            label3.Size = new Size(184, 115);
            label3.TabIndex = 4;
            label3.Text = "หลอดไฟ";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            label3.Click += label3_Click;
            // 
            // button2
            // 
            button2.Location = new Point(429, 175);
            button2.Name = "button2";
            button2.Size = new Size(128, 64);
            button2.TabIndex = 5;
            button2.Text = "ปุ่มไฟ";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.ActiveCaption;
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(button1);
            groupBox1.Location = new Point(685, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(598, 379);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "อันแรกทดสอบ";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = SystemColors.ActiveCaption;
            groupBox2.Controls.Add(btngo);
            groupBox2.Controls.Add(txtradians);
            groupBox2.Controls.Add(lblresult);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Location = new Point(355, 18);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(314, 315);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "คำนวณพื้นที่ และเส้นรอบวง";
            // 
            // btngo
            // 
            btngo.BackColor = Color.FromArgb(128, 255, 128);
            btngo.Location = new Point(220, 33);
            btngo.Name = "btngo";
            btngo.Size = new Size(80, 37);
            btngo.TabIndex = 8;
            btngo.Text = "Go";
            btngo.UseVisualStyleBackColor = false;
            btngo.Click += btngo_Click;
            // 
            // txtradians
            // 
            txtradians.Location = new Point(15, 79);
            txtradians.Name = "txtradians";
            txtradians.Size = new Size(190, 34);
            txtradians.TabIndex = 3;
            // 
            // lblresult
            // 
            lblresult.BackColor = Color.FromArgb(255, 224, 192);
            lblresult.Location = new Point(4, 139);
            lblresult.Name = "lblresult";
            lblresult.Size = new Size(304, 135);
            lblresult.TabIndex = 2;
            lblresult.Text = "ผลลัพธ์";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(224, 82);
            label5.Name = "label5";
            label5.Size = new Size(90, 28);
            label5.TabIndex = 1;
            label5.Text = "เซนติเมตร";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(4, 41);
            label4.Name = "label4";
            label4.Size = new Size(94, 28);
            label4.TabIndex = 0;
            label4.Text = "รัศมีวงกลม";
            // 
            // groupBox3
            // 
            groupBox3.BackColor = SystemColors.ActiveCaption;
            groupBox3.Controls.Add(btngo2);
            groupBox3.Controls.Add(lblresult2);
            groupBox3.Controls.Add(texthigh);
            groupBox3.Controls.Add(txtbase);
            groupBox3.Controls.Add(label7);
            groupBox3.Controls.Add(label6);
            groupBox3.Location = new Point(8, 12);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(341, 345);
            groupBox3.TabIndex = 8;
            groupBox3.TabStop = false;
            groupBox3.Text = "คำนวณสามเหลี่ยม";
            // 
            // btngo2
            // 
            btngo2.BackColor = Color.FromArgb(128, 255, 128);
            btngo2.Location = new Point(251, 74);
            btngo2.Name = "btngo2";
            btngo2.Size = new Size(80, 37);
            btngo2.TabIndex = 9;
            btngo2.Text = "Go";
            btngo2.UseVisualStyleBackColor = false;
            btngo2.Click += btngo2_Click;
            // 
            // lblresult2
            // 
            lblresult2.BackColor = Color.FromArgb(255, 224, 192);
            lblresult2.Location = new Point(6, 169);
            lblresult2.Name = "lblresult2";
            lblresult2.Size = new Size(304, 135);
            lblresult2.TabIndex = 6;
            lblresult2.Text = "ผลลัพธ์";
            // 
            // texthigh
            // 
            texthigh.Location = new Point(55, 100);
            texthigh.Name = "texthigh";
            texthigh.Size = new Size(190, 34);
            texthigh.TabIndex = 5;
            // 
            // txtbase
            // 
            txtbase.Location = new Point(55, 48);
            txtbase.Name = "txtbase";
            txtbase.Size = new Size(190, 34);
            txtbase.TabIndex = 4;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 90);
            label7.Name = "label7";
            label7.Size = new Size(31, 28);
            label7.TabIndex = 2;
            label7.Text = "สูง";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 48);
            label6.Name = "label6";
            label6.Size = new Size(43, 28);
            label6.TabIndex = 1;
            label6.Text = "ฐาน";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1315, 624);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Suphakon";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private TextBox textBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button button2;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Button btngo;
        private TextBox txtradians;
        private Label lblresult;
        private Label label5;
        private Label label4;
        private GroupBox groupBox3;
        private Label label7;
        private Label label6;
        private Button btngo2;
        private Label lblresult2;
        private TextBox texthigh;
        private TextBox txtbase;
    }
}
