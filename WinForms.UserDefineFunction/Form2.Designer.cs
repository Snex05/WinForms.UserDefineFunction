namespace WinForms.UserDefineFunction
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            groupBox1 = new GroupBox();
            button1 = new Button();
            groupBox2 = new GroupBox();
            label15 = new Label();
            button2 = new Button();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            textBox4 = new TextBox();
            label13 = new Label();
            label14 = new Label();
            groupBox3 = new GroupBox();
            label20 = new Label();
            label19 = new Label();
            label18 = new Label();
            label17 = new Label();
            button3 = new Button();
            textBox3 = new TextBox();
            label16 = new Label();
            textBox5 = new TextBox();
            label21 = new Label();
            button4 = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(78, 38);
            label1.Name = "label1";
            label1.Size = new Size(54, 20);
            label1.TabIndex = 0;
            label1.Text = "ความสูง";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(43, 87);
            label2.Name = "label2";
            label2.Size = new Size(85, 20);
            label2.TabIndex = 1;
            label2.Text = "ความยาวฐาน";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(134, 38);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 2;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(134, 87);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(265, 41);
            label3.Name = "label3";
            label3.Size = new Size(32, 20);
            label3.TabIndex = 4;
            label3.Text = "cm.";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(265, 90);
            label4.Name = "label4";
            label4.Size = new Size(32, 20);
            label4.TabIndex = 5;
            label4.Text = "cm.";
            // 
            // label5
            // 
            label5.BackColor = Color.MediumSpringGreen;
            label5.Location = new Point(134, 139);
            label5.Name = "label5";
            label5.Size = new Size(125, 46);
            label5.TabIndex = 6;
            label5.Text = "label5";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(31, 152);
            label6.Name = "label6";
            label6.Size = new Size(97, 20);
            label6.TabIndex = 7;
            label6.Text = "พื้นที่สามเหลี่ยม\r\n";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(265, 152);
            label7.Name = "label7";
            label7.Size = new Size(47, 20);
            label7.TabIndex = 8;
            label7.Text = "cm^2";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Wheat;
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(32, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(435, 208);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "คำนวณพื้นที่สามเหลี่ยม";
            // 
            // button1
            // 
            button1.Location = new Point(323, 50);
            button1.Name = "button1";
            button1.Size = new Size(94, 45);
            button1.TabIndex = 9;
            button1.Text = "GO";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = SystemColors.Info;
            groupBox2.Controls.Add(label15);
            groupBox2.Controls.Add(button2);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(label12);
            groupBox2.Controls.Add(textBox4);
            groupBox2.Controls.Add(label13);
            groupBox2.Controls.Add(label14);
            groupBox2.Location = new Point(32, 237);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(435, 208);
            groupBox2.TabIndex = 10;
            groupBox2.TabStop = false;
            groupBox2.Text = "คำนวณพื้นที่วงกลม";
            // 
            // label15
            // 
            label15.BackColor = Color.MediumSpringGreen;
            label15.Location = new Point(127, 73);
            label15.Name = "label15";
            label15.Size = new Size(125, 49);
            label15.TabIndex = 20;
            label15.Text = "label15";
            label15.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button2
            // 
            button2.Location = new Point(316, 43);
            button2.Name = "button2";
            button2.Size = new Size(94, 45);
            button2.TabIndex = 19;
            button2.Text = "GO";
            button2.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(258, 145);
            label8.Name = "label8";
            label8.Size = new Size(47, 20);
            label8.TabIndex = 18;
            label8.Text = "cm^2";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(46, 145);
            label9.Name = "label9";
            label9.Size = new Size(75, 20);
            label9.TabIndex = 17;
            label9.Text = "พื้นที่วงกลม\r\n";
            // 
            // label10
            // 
            label10.BackColor = Color.MediumSpringGreen;
            label10.Location = new Point(127, 132);
            label10.Name = "label10";
            label10.Size = new Size(125, 46);
            label10.TabIndex = 16;
            label10.Text = "label10";
            label10.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(258, 87);
            label11.Name = "label11";
            label11.Size = new Size(32, 20);
            label11.TabIndex = 15;
            label11.Text = "cm.";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(258, 34);
            label12.Name = "label12";
            label12.Size = new Size(32, 20);
            label12.TabIndex = 14;
            label12.Text = "cm.";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(127, 31);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(125, 27);
            textBox4.TabIndex = 12;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(46, 87);
            label13.Name = "label13";
            label13.Size = new Size(66, 20);
            label13.TabIndex = 11;
            label13.Text = "เส้นรอบวง";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(51, 34);
            label14.Name = "label14";
            label14.Size = new Size(70, 20);
            label14.TabIndex = 10;
            label14.Text = "รัศมีวงกลม";
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.LightCoral;
            groupBox3.Controls.Add(label20);
            groupBox3.Controls.Add(label19);
            groupBox3.Controls.Add(label18);
            groupBox3.Controls.Add(label17);
            groupBox3.Controls.Add(button3);
            groupBox3.Controls.Add(textBox3);
            groupBox3.Controls.Add(label16);
            groupBox3.Location = new Point(520, 12);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(435, 214);
            groupBox3.TabIndex = 11;
            groupBox3.TabStop = false;
            groupBox3.Text = "ทดสอบ Reference Parameter";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(95, 151);
            label20.Name = "label20";
            label20.Size = new Size(48, 20);
            label20.TabIndex = 6;
            label20.Text = "ค่าใหม่";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(95, 101);
            label19.Name = "label19";
            label19.Size = new Size(46, 20);
            label19.TabIndex = 5;
            label19.Text = "ค่าเดิม";
            // 
            // label18
            // 
            label18.BackColor = Color.WhiteSmoke;
            label18.Location = new Point(174, 139);
            label18.Name = "label18";
            label18.Size = new Size(86, 45);
            label18.TabIndex = 4;
            label18.Text = "label18";
            label18.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label17
            // 
            label17.BackColor = Color.WhiteSmoke;
            label17.Location = new Point(174, 87);
            label17.Name = "label17";
            label17.Size = new Size(86, 46);
            label17.TabIndex = 3;
            label17.Text = "label17";
            label17.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button3
            // 
            button3.Location = new Point(281, 34);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 2;
            button3.Text = "เพิ่มค่า";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(150, 35);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(125, 27);
            textBox3.TabIndex = 1;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(62, 38);
            label16.Name = "label16";
            label16.Size = new Size(82, 20);
            label16.TabIndex = 0;
            label16.Text = "ตัวเลขเริ่มต้น";
            // 
            // textBox5
            // 
            textBox5.BackColor = SystemColors.GradientInactiveCaption;
            textBox5.Location = new Point(639, 232);
            textBox5.Multiline = true;
            textBox5.Name = "textBox5";
            textBox5.ScrollBars = ScrollBars.Vertical;
            textBox5.Size = new Size(177, 238);
            textBox5.TabIndex = 12;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Location = new Point(520, 251);
            label21.Name = "label21";
            label21.Size = new Size(108, 20);
            label21.TabIndex = 13;
            label21.Text = "โปรดกรอกตัวเลข";
            // 
            // button4
            // 
            button4.Location = new Point(534, 287);
            button4.Name = "button4";
            button4.Size = new Size(94, 72);
            button4.TabIndex = 14;
            button4.Text = "ผลรวม";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(983, 482);
            Controls.Add(button4);
            Controls.Add(label21);
            Controls.Add(textBox5);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form2";
            Text = "Form2";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox textBox1;
        private TextBox textBox2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private GroupBox groupBox1;
        private Button button1;
        private GroupBox groupBox2;
        private Label label15;
        private Button button2;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
        private TextBox textBox4;
        private Label label13;
        private Label label14;
        private GroupBox groupBox3;
        private Label label20;
        private Label label19;
        private Label label18;
        private Label label17;
        private Button button3;
        private TextBox textBox3;
        private Label label16;
        private TextBox textBox5;
        private Label label21;
        private Button button4;
    }
}