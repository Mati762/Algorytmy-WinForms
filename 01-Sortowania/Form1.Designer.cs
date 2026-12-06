namespace _01_Sortowania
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
            txtLiczby = new TextBox();
            btnSortuj = new Button();
            cmbAlgorytmy = new ComboBox();
            SuspendLayout();
            // 
            // txtLiczby
            // 
            txtLiczby.Location = new Point(67, 90);
            txtLiczby.Name = "txtLiczby";
            txtLiczby.Size = new Size(191, 27);
            txtLiczby.TabIndex = 0;
            // 
            // btnSortuj
            // 
            btnSortuj.Location = new Point(117, 190);
            btnSortuj.Name = "btnSortuj";
            btnSortuj.Size = new Size(94, 29);
            btnSortuj.TabIndex = 1;
            btnSortuj.Text = "Sortuj";
            btnSortuj.UseVisualStyleBackColor = true;
            btnSortuj.Click += btnSortuj_Click;
            // 
            // cmbAlgorytmy
            // 
            cmbAlgorytmy.FormattingEnabled = true;
            cmbAlgorytmy.Items.AddRange(new object[] { "Sortowanie bąbelkowe", "Sortowanie przez wybieranie", "Sortowanie przez wstawianie", "Sortowanie przez scalanie" });
            cmbAlgorytmy.Location = new Point(386, 90);
            cmbAlgorytmy.Name = "cmbAlgorytmy";
            cmbAlgorytmy.Size = new Size(227, 28);
            cmbAlgorytmy.TabIndex = 2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cmbAlgorytmy);
            Controls.Add(btnSortuj);
            Controls.Add(txtLiczby);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtLiczby;
        private Button btnSortuj;
        private ComboBox cmbAlgorytmy;
    }
}
