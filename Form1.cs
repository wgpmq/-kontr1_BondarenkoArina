using Student;

namespace pract11_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void button1_Click(object sender, EventArgs e)
        {

            

            if (textBox1.Text == "")
            {
                MessageBox.Show("������� ���� ���");
                return;
            }
            if (!int.TryParse(numericUpDown1.Value.ToString(), out int rost))
            {
                MessageBox.Show("���� ������ ���� ������");
                return;
            }
            if (!int.TryParse(numericUpDown2.Value.ToString(), out int ves))
            {
                MessageBox.Show("��� ������ ���� ������");
                return;
            }
            if (!int.TryParse(numericUpDown3.Value.ToString(), out int kkal))
            {
                MessageBox.Show("������� �����");
                return;
            }

            if (ves <= 0 || ves > 150)
            {
                MessageBox.Show("������� ���������� ���");
                return;
            }
            if (rost <= 15 || rost > 200)
            {
                MessageBox.Show("������� ���������� ����");
                return;
            }
            if (kkal <= 1 || kkal > 15)
            {
                MessageBox.Show("������� ���-�� ��� �� 1�� �� 15��");
                return;
            }

            pract11_1 stud = new pract11_1();

            stud.name = textBox1.Text;
            stud.rost = rost;
            stud.StartVes(ves);

            double eda;

            stud.SetEat(kkal);
            stud.SetEat(3);

            stud.SetEat(1);

            stud.SetEat(5);


            MessageBox.Show(string.Format("�������: {0} \n����: {1} \n���: {2} \n�������: {3}" , stud.name, stud.rost,stud.GetEat(),kkal));
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }


    }
}