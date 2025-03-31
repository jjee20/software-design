namespace Task4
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
            btnSortClick = new Button();
            listBoxSort = new ListBox();
            SuspendLayout();
            // 
            // btnSortClick
            // 
            btnSortClick.Location = new Point(92, 199);
            btnSortClick.Name = "btnSortClick";
            btnSortClick.Size = new Size(75, 23);
            btnSortClick.TabIndex = 0;
            btnSortClick.Text = "Sort";
            btnSortClick.UseVisualStyleBackColor = true;
            btnSortClick.Click += btnSort_Click;
            // 
            // listBoxSort
            // 
            listBoxSort.FormattingEnabled = true;
            listBoxSort.ItemHeight = 15;
            listBoxSort.Location = new Point(249, 23);
            listBoxSort.Name = "listBoxSort";
            listBoxSort.Size = new Size(539, 409);
            listBoxSort.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(listBoxSort);
            Controls.Add(btnSortClick);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btnSortClick;
        private ListBox listBoxSort;
    }
}
