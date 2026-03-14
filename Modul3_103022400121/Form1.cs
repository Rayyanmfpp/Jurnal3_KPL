namespace Modul3_103022400121
{
    public partial class Form1 : Form
    {
        private double hasil;

        public Form1()
        {
            InitializeComponent();
        }

        private double operasi(String satuanAwal, double NilaiAwal, String satuanAkhir)
        {
            if (satuanAwal == "reameur")
            {
                NilaiAwal = NilaiAwal * 1.25;
            }
            else if (satuanAwal == "fahrenheit")
            {
                NilaiAwal = (NilaiAwal - 32) * 5 / 9;
            }
            else if (satuanAwal == "kelvin")
            {
                NilaiAwal = NilaiAwal - 273;
            }


            if (satuanAwal == "celcius" && satuanAkhir == "reameur")
            {
                hasil = NilaiAwal * 4 / 5;
            }
            else if (satuanAwal == "celcius" && satuanAkhir == "kelvin")
            {
                hasil = NilaiAwal + 273;
            }
            else if (satuanAwal == "celcius" && satuanAkhir == "fahrenheit")
            {
                hasil = NilaiAwal + 32 * 9 / 5;
            }
            else if (satuanAwal == satuanAkhir)
            {
                hasil = NilaiAwal;
            }
            return hasil;

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            string satuanAwal = comboBox1.Text;
            string satuanAkhir = comboBox2.Text;
            double nilaiAwal = Convert.ToDouble(textBox1.Text);
            
            textBox2.Text = operasi(satuanAwal, nilaiAwal, satuanAkhir).ToString("");
        }
    }
}
