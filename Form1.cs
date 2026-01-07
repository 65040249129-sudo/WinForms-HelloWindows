using System.Runtime.CompilerServices;
using System.Security.Cryptography.Xml;

namespace WinForms_HelloWindows
{
    public partial class Form1 : Form
    {
        private bool isLightOn = false;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MessageBox.Show("windows Froms", "Hello");
        }

        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            this.BackColor = Color.YellowGreen;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            MessageBox.Show("goodbye", "Exit");
        }

        private void button1_Click(object sender, EventArgs e)
        {

            Random rand = new Random();
            ((Button)sender).BackColor = Color.FromArgb(
                    rand.Next(256),
                    rand.Next(256),
                    rand.Next(256)
                );
        }


        private void button1_MouseHover(object sender, EventArgs e)
        {
            button1.BackColor = Color.DarkBlue;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            this.Text = textBox1.Text;
            label2.Text = textBox1.Text.Length.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            isLightOn = !isLightOn;

            label3.BackColor = isLightOn ? Color.Yellow : Color.White;
            button2.Text = isLightOn ? "ปิดไฟ" : "เปิดไฟ";
        }

        private void label3_Click(object sender, EventArgs e)
        {

            button2_Click(button2, EventArgs.Empty);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btngo_Click(object sender, EventArgs e)
        {
            double radius = 0.00;
            double area = 0.00;
            double circumference = 0.00;

            if (double.TryParse(txtradians.Text, out radius) && radius >= 0)
            {
                area = Math.PI * Math.Pow(radius, 2);
                circumference = 2 * Math.PI * radius;
                lblresult.Text = string.Format("พื้นที่วงกลม = {0:F2} \nความยาวรอบวงกลม = {1:N2}", area, circumference);
            }
            else
            {
                MessageBox.Show("กรุณาป้อนรัศมีที่ถูกต้อง", "ข้อมูลผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btngo2_Click(object sender, EventArgs e)
        {
            double baseLength = 0.00;
            double height = 0.00;
            double area = 0.00;

            if (double.TryParse(txtbase.Text, out baseLength) && baseLength >= 0 &&
                double.TryParse(texthigh.Text, out height) && height >= 0)
            {
                area = 0.5 * baseLength * height;
                lblresult2.Text = string.Format("พื้นที่สามเหลี่ยม = {0:F2}", area);
            }
            else
            {
                MessageBox.Show("กรุณาป้อนค่าฐานและความสูงที่ถูกต้อง", "ข้อมูลผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
