namespace WinForms.UserDefineFunction
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string firstname;
        string lastname;
        string username;
        string password;

        private void checkfirstname()
        {
            firstname = textBox1.Text;
            if (string.IsNullOrWhiteSpace(firstname))
            {
                MessageBox.Show("กำหนดให้ชื่อไม่เป็นที่ว่าง");
                textBox1.Focus();
                return;
            }
            if (firstname.Length < 2)
            {
                MessageBox.Show("กำหนดให้ชื่อต้องมีความยาวอย่างน้อย 2 ตัวอักษร");
                textBox1.Focus();
            }
        }

        private void checklastname()
        {
            firstname = textBox5.Text;
            if (string.IsNullOrWhiteSpace(lastname))
            {
                MessageBox.Show("กำหนดให้นามสกุลไม่เป็นที่ว่าง");
                textBox5.Focus();
                return;
            }
            if (firstname.Length < 2)
            {
                MessageBox.Show("กำหนดให้นามสกุลต้องมีความยาวอย่างน้อย 2 ตัวอักษร");
                textBox5.Focus();
            }
        }

        private void checkusename()
        {
            firstname = textBox2.Text;
            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("กำหนดให้ชื่อผู้ใช้ไม่เป็นที่ว่าง");
                textBox2.Focus();
                return;
            }
            if (firstname.Length > 20)
            {
                MessageBox.Show("กำหนดให้ชื่อผู้ใช้ต้องมีความยาวอย่างน้อย 2 ตัวอักษร");
                textBox2.Focus();
            }
        }

        private void checkName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("กำหนดให้ชื่อต้องไม่เป็นที่ว่าง");
                return;
            }
            if (name.Length < 2)
            {
                MessageBox.Show("กำหนดให้ชื่อต้องมีความยาวอย่างน้อย 2 ตัวอักษร");
            }
        }

        private void checkpassword(TextBox Password, TextBox confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(Password.Text) || string.IsNullOrWhiteSpace(confirmPassword.Text))
            {
                MessageBox.Show("กำหนดให้รหัสผ่านไม่เป็นที่ว่าง");
                return;
            }
            if (Password.Text.Length < 8)
            {
                MessageBox.Show("กำหนดให้รหัสผ่านต้องมีความยาวอย่างน้อย 8 ตัวอักษร");
                return;
            }
            if (Password.Text != confirmPassword.Text)
            {
                MessageBox.Show("รหัสผ่านไม่ตรงกัน");
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            //checkfirstname();
            //checklastname();
            firstname = textBox1.Text;
            lastname = textBox5.Text;
            checkName(firstname);
            checkName(lastname);
            checkusename();
            checkpassword(textBox3, textBox4);
        }
    }
}
