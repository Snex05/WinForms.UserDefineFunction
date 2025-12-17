using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinForms.UserDefineFunction
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double height = 0;
            double weight = 0;
            double triangleArea = 0.0;
            if (double.TryParse(textBox1.Text, out height) && double.TryParse(textBox2.Text, out weight))
            {
                triangleArea = CalculateTringleArea(height, weight);
                label5.Text = triangleArea.ToString("F2");
            }

            double radius = 0.0;
            double circleArea = 0.0;   //พื้นที่วงกลม
            double circumference = 0.0; //เส้นรอบวง
            if (double.TryParse(textBox4.Text, out radius))
            {
                circleArea = CalculateCircleArea(radius);
                circumference = CalculateCircumference(radius);
                label8.Text = circleArea.ToString("F2");
                label10.Text = circumference.ToString("F2");
            }
        }

        private double CalculateCircumference(double radius)
        {
            return 2 * Math.PI * radius;
        }

        private double CalculateCircleArea(double radius)
        {
            return Math.PI * radius * radius;
        }

        private double CalculateTringleArea(double height, double weight)
        {
            double area = 0.5 * height * weight;
            return area;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int i = 0;
            if (int.TryParse(textBox3.Text, out i))
            {
                label17.Text = i.ToString();
                label18.Text = RandomNextNumber(ref i).ToString();
                textBox3.Text = i.ToString();
            }
        }

        private object RandomNextNumber(ref int x)
        {
            Random rnd = new Random();
            x += rnd.Next(1, 100);
            return x;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            double sumary = 0.0;
            string[] inputs = textBox5.Lines;  //รับค่าจาก TextBox หลายบรรทัด
            double[] numbers = new double[inputs.Length]; //สร้างอาเรย์เก็บค่าตัวเลข
            //วนรอบเพื่อแปลงค่าจากสตริงเป็นตัวเลข
            for (int i = 0; i < inputs.Length; i++)
            {
                if (!double.TryParse(inputs[i], out numbers[i]))
                {
                    numbers[i] = 0.0; 
                }
            }
            sumary = CalculateSumary(numbers);
            MessageBox.Show("ผลรวม = " + sumary.ToString("F2"));
        }

        private double CalculateSumary(double[] numbers)
        {
            return numbers.Sum();
        }
    }
}
