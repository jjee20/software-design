namespace lab2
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
            textBoxInput = new TextBox();
            buttonSolve = new Button();
            labelResult = new Label();
            label1 = new Label();
            textArrayInput = new TextBox();
            buttonCalculateSum = new Button();
            label2 = new Label();
            labelSumResult = new Label();
            button1 = new Button();
            label3 = new Label();
            textBoxFibonacci = new TextBox();
            labelResultFibonacci = new Label();
            label4 = new Label();
            textBoxBase = new TextBox();
            textBoxExponent = new TextBox();
            label5 = new Label();
            label6 = new Label();
            buttonPowerSolve = new Button();
            labelResultPower = new Label();
            SuspendLayout();
            // 
            // textBoxInput
            // 
            textBoxInput.Location = new Point(42, 85);
            textBoxInput.Name = "textBoxInput";
            textBoxInput.Size = new Size(104, 23);
            textBoxInput.TabIndex = 0;
            // 
            // buttonSolve
            // 
            buttonSolve.Location = new Point(57, 114);
            buttonSolve.Name = "buttonSolve";
            buttonSolve.Size = new Size(75, 23);
            buttonSolve.TabIndex = 1;
            buttonSolve.Text = "Solve";
            buttonSolve.UseVisualStyleBackColor = true;
            buttonSolve.Click += button1_Click;
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Location = new Point(177, 88);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(42, 15);
            labelResult.TabIndex = 2;
            labelResult.Text = "Result:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 38);
            label1.Name = "label1";
            label1.Size = new Size(107, 15);
            label1.TabIndex = 3;
            label1.Text = "Recursion Factorial";
            // 
            // textArrayInput
            // 
            textArrayInput.Location = new Point(272, 81);
            textArrayInput.Name = "textArrayInput";
            textArrayInput.Size = new Size(100, 23);
            textArrayInput.TabIndex = 4;
            // 
            // buttonCalculateSum
            // 
            buttonCalculateSum.Location = new Point(281, 110);
            buttonCalculateSum.Name = "buttonCalculateSum";
            buttonCalculateSum.RightToLeft = RightToLeft.No;
            buttonCalculateSum.Size = new Size(75, 23);
            buttonCalculateSum.TabIndex = 5;
            buttonCalculateSum.Text = "Solve";
            buttonCalculateSum.UseVisualStyleBackColor = true;
            buttonCalculateSum.Click += button2_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(272, 38);
            label2.Name = "label2";
            label2.Size = new Size(84, 15);
            label2.TabIndex = 6;
            label2.Text = "Recursive Sum";
            // 
            // labelSumResult
            // 
            labelSumResult.AutoSize = true;
            labelSumResult.Location = new Point(395, 85);
            labelSumResult.Name = "labelSumResult";
            labelSumResult.Size = new Size(42, 15);
            labelSumResult.TabIndex = 7;
            labelSumResult.Text = "Result:";
            // 
            // button1
            // 
            button1.Location = new Point(509, 106);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 8;
            button1.Text = "Solve";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button3_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(495, 38);
            label3.Name = "label3";
            label3.Size = new Size(111, 15);
            label3.TabIndex = 9;
            label3.Text = "Recursive Fibonacci";
            // 
            // textBoxFibonacci
            // 
            textBoxFibonacci.Location = new Point(495, 77);
            textBoxFibonacci.Name = "textBoxFibonacci";
            textBoxFibonacci.Size = new Size(100, 23);
            textBoxFibonacci.TabIndex = 10;
            // 
            // labelResultFibonacci
            // 
            labelResultFibonacci.AutoSize = true;
            labelResultFibonacci.Location = new Point(621, 84);
            labelResultFibonacci.Name = "labelResultFibonacci";
            labelResultFibonacci.Size = new Size(42, 15);
            labelResultFibonacci.TabIndex = 11;
            labelResultFibonacci.Text = "Result:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(27, 189);
            label4.Name = "label4";
            label4.Size = new Size(93, 15);
            label4.TabIndex = 12;
            label4.Text = "Recursive Power";
            // 
            // textBoxBase
            // 
            textBoxBase.Location = new Point(27, 236);
            textBoxBase.Name = "textBoxBase";
            textBoxBase.Size = new Size(50, 23);
            textBoxBase.TabIndex = 13;
            // 
            // textBoxExponent
            // 
            textBoxExponent.Location = new Point(96, 236);
            textBoxExponent.Name = "textBoxExponent";
            textBoxExponent.Size = new Size(50, 23);
            textBoxExponent.TabIndex = 14;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(27, 218);
            label5.Name = "label5";
            label5.Size = new Size(31, 15);
            label5.TabIndex = 15;
            label5.Text = "Base";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(96, 218);
            label6.Name = "label6";
            label6.Size = new Size(56, 15);
            label6.TabIndex = 16;
            label6.Text = "Exponent";
            // 
            // buttonPowerSolve
            // 
            buttonPowerSolve.Location = new Point(45, 281);
            buttonPowerSolve.Name = "buttonPowerSolve";
            buttonPowerSolve.Size = new Size(75, 23);
            buttonPowerSolve.TabIndex = 17;
            buttonPowerSolve.Text = "Solve";
            buttonPowerSolve.UseVisualStyleBackColor = true;
            buttonPowerSolve.Click += button4_Click;
            // 
            // labelResultPower
            // 
            labelResultPower.AutoSize = true;
            labelResultPower.Location = new Point(184, 261);
            labelResultPower.Name = "labelResultPower";
            labelResultPower.Size = new Size(42, 15);
            labelResultPower.TabIndex = 18;
            labelResultPower.Text = "Result:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelResultPower);
            Controls.Add(buttonPowerSolve);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(textBoxExponent);
            Controls.Add(textBoxBase);
            Controls.Add(label4);
            Controls.Add(labelResultFibonacci);
            Controls.Add(textBoxFibonacci);
            Controls.Add(label3);
            Controls.Add(button1);
            Controls.Add(labelSumResult);
            Controls.Add(label2);
            Controls.Add(buttonCalculateSum);
            Controls.Add(textArrayInput);
            Controls.Add(label1);
            Controls.Add(labelResult);
            Controls.Add(buttonSolve);
            Controls.Add(textBoxInput);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxInput;
        private Button buttonSolve;
        private Label labelResult;
        private Label label1;
        private TextBox textArrayInput;
        private Button buttonCalculateSum;
        private Label label2;
        private Label labelSumResult;
        private Button button1;
        private Label label3;
        private TextBox textBoxFibonacci;
        private Label labelResultFibonacci;
        private Label label4;
        private TextBox textBoxBase;
        private TextBox textBoxExponent;
        private Label label5;
        private Label label6;
        private Button buttonPowerSolve;
        private Label labelResultPower;
    }
}
