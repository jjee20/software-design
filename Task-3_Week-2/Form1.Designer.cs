namespace Task_3_Week_2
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
            inputtextBox1 = new TextBox();
            button1 = new Button();
            groupBox1 = new GroupBox();
            button2 = new Button();
            groupBox2 = new GroupBox();
            label2 = new Label();
            label1 = new Label();
            PowertextBox3 = new TextBox();
            FIbtextBox2 = new TextBox();
            groupBox3 = new GroupBox();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // inputtextBox1
            // 
            inputtextBox1.Location = new Point(23, 147);
            inputtextBox1.Name = "inputtextBox1";
            inputtextBox1.Size = new Size(125, 27);
            inputtextBox1.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(34, 203);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 1;
            button1.Text = "Fibonaci ";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(inputtextBox1);
            groupBox1.Controls.Add(button1);
            groupBox1.Location = new Point(29, 40);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(178, 359);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "CALCULATE FIBONACI";
            // 
            // button2
            // 
            button2.Location = new Point(57, 227);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 2;
            button2.Text = "Power";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(PowertextBox3);
            groupBox2.Controls.Add(FIbtextBox2);
            groupBox2.Location = new Point(448, 93);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(250, 241);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "RESULT";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(37, 127);
            label2.Name = "label2";
            label2.Size = new Size(101, 20);
            label2.TabIndex = 3;
            label2.Text = "Power Answer";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(27, 55);
            label1.Name = "label1";
            label1.Size = new Size(112, 20);
            label1.TabIndex = 2;
            label1.Text = "Fibinaci Answer";
            // 
            // PowertextBox3
            // 
            PowertextBox3.Location = new Point(37, 150);
            PowertextBox3.Name = "PowertextBox3";
            PowertextBox3.Size = new Size(183, 27);
            PowertextBox3.TabIndex = 1;
            // 
            // FIbtextBox2
            // 
            FIbtextBox2.Location = new Point(37, 78);
            FIbtextBox2.Name = "FIbtextBox2";
            FIbtextBox2.Size = new Size(183, 27);
            FIbtextBox2.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label5);
            groupBox3.Controls.Add(label4);
            groupBox3.Controls.Add(textBox2);
            groupBox3.Controls.Add(textBox1);
            groupBox3.Controls.Add(button2);
            groupBox3.Location = new Point(219, 40);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(207, 359);
            groupBox3.TabIndex = 4;
            groupBox3.TabStop = false;
            groupBox3.Text = "POWER RULE";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(26, 147);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(83, 27);
            textBox1.TabIndex = 3;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(127, 147);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(63, 27);
            textBox2.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(34, 121);
            label3.Name = "label3";
            label3.Size = new Size(109, 20);
            label3.TabIndex = 2;
            label3.Text = "Enter the Term ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(26, 124);
            label4.Name = "label4";
            label4.Size = new Size(63, 20);
            label4.TabIndex = 5;
            label4.Text = "Number";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(140, 124);
            label5.Name = "label5";
            label5.Size = new Size(49, 20);
            label5.TabIndex = 6;
            label5.Text = "Power";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(754, 450);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox inputtextBox1;
        private Button button1;
        private GroupBox groupBox1;
        private Button button2;
        private GroupBox groupBox2;
        private Label label2;
        private Label label1;
        private TextBox PowertextBox3;
        private TextBox FIbtextBox2;
        private GroupBox groupBox3;
        private TextBox textBox1;
        private Label label3;
        private Label label5;
        private Label label4;
        private TextBox textBox2;
    }
}
