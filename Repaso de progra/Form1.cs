namespace Repaso_de_progra
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double kil_traveled = 0, price_kil = 0, tt_pay = 0;

            bool travelIsNumeric = double.TryParse(txt_kil_traveled.Text, out kil_traveled);

            bool priceIsNumeric = double.TryParse(txt_price_kil.Text, out price_kil);

            if (travelIsNumeric && priceIsNumeric && kil_traveled > 0 && price_kil > 0)
            {
                tt_pay = kil_traveled * price_kil;

                if (checkBox_Night_trip.Checked == true)
                {
                    tt_pay += 15;
                }

                if (checkBox_bring_pets.Checked == true)
                {
                    tt_pay += 10;
                }

                if (checkBox_vip_client.Checked == true)
                {
                    tt_pay -= 5;
                }

                lbl_ttt_pay.Text = "El total es de: " + tt_pay.ToString();
            }
            else
            {
                MessageBox.Show("Favor de ingresar numero de pago correcpondiente");

                return;
            }
        }

        private void txt_kil_traveled_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            txt_kil_traveled.Clear();
            txt_price_kil.Clear();

            checkBox_Night_trip.Checked = false;
            checkBox_bring_pets.Checked = false;
            checkBox_vip_client.Checked = false;

            lbl_ttt_pay.Text = "El total es de: 0";

            txt_kil_traveled.Focus();
        }
    }
}