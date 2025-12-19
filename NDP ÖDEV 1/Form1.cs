using static NDP_ÖDEV_1.Form1;

namespace NDP_ÖDEV_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private double toplam = 0;
        private double topkalori = 0;


        private void button1_Click(object sender, EventArgs e)
        {

            try
            {
                Yiyecek yiyecek1 = new Yiyecek();

                Yiyecek yiyecek2 = new Meyve(textBox1.Text, textBox2.Text, Convert.ToDouble(textBox3.Text), Convert.ToDouble(textBox4.Text) , Convert.ToDouble(textBox5.Text));
                Yiyecek yiyecek3 = new Tatli(textBox1.Text, textBox2.Text, Convert.ToDouble(textBox3.Text), Convert.ToDouble(textBox4.Text), Convert.ToDouble(textBox5.Text));
                Yiyecek yiyecek4 = new Salata(textBox1.Text, textBox2.Text, Convert.ToDouble(textBox3.Text), Convert.ToDouble(textBox4.Text), Convert.ToDouble(textBox5.Text));
                Yiyecek yiyecek5 = new İcecek(textBox1.Text, textBox2.Text, Convert.ToDouble(textBox3.Text), Convert.ToDouble(textBox4.Text), Convert.ToDouble(textBox5.Text));

                string girilenDeger = textBox3.Text;
                string girilenDeger2 = textBox5.Text;

                if (int.TryParse(girilenDeger2, out int sayi1))
                {
                    topkalori += sayi1;
                }



                listBox1.Items.Add(yiyecek2);

                if (int.TryParse(girilenDeger, out int sayi))
                {
                    toplam += sayi;
                }
                label9.Text = "TOPLAM : " + toplam.ToString() + " TL";


                

                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
                textBox5.Clear();
            }
            catch (Exception ex) 
            {
          
                MessageBox.Show("Lütfen geçerli değerler giriniz!\n" + ex.Message);
            }
        }



        


    }
}
