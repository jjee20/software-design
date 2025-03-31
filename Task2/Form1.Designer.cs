namespace Task2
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
            labelSumResult = new Label();
            textArrayInput = new TextBox();
            buttonCalculateSum = new Button();
            SuspendLayout();
            // 
            // labelSumResult
            // 
            labelSumResult.AutoSize = true;
            labelSumResult.Location = new Point(401, 193);
            labelSumResult.Name = "labelSumResult";
            labelSumResult.Size = new Size(39, 15);
            labelSumResult.TabIndex = 0;
            labelSumResult.Text = "Result";
            // 
            // textArrayInput
            // 
            textArrayInput.Location = new Point(159, 185);
            textArrayInput.Name = "textArrayInput";
            textArrayInput.Size = new Size(100, 23);
            textArrayInput.TabIndex = 1;
            // 
            // buttonCalculateSum
            // 
            buttonCalculateSum.Location = new Point(171, 214);
            buttonCalculateSum.Name = "buttonCalculateSum";
            buttonCalculateSum.Size = new Size(75, 23);
            buttonCalculateSum.TabIndex = 2;
            buttonCalculateSum.Text = "solve";
            buttonCalculateSum.UseVisualStyleBackColor = true;
            buttonCalculateSum.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonCalculateSum);
            Controls.Add(textArrayInput);
            Controls.Add(labelSumResult);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelSumResult;
        private TextBox textArrayInput;
        private Button buttonCalculateSum;
    }
}
