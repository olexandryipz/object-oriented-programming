namespace lab1oopforms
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
            xtextbox = new TextBox();
            button = new Button();
            label1 = new Label();
            ztextbox = new TextBox();
            rtextbox = new TextBox();
            ytextbox = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // xtextbox
            // 
            xtextbox.BackColor = Color.Tan;
            xtextbox.Location = new Point(98, 32);
            xtextbox.Name = "xtextbox";
            xtextbox.Size = new Size(100, 23);
            xtextbox.TabIndex = 0;
            xtextbox.TextChanged += textBox1_TextChanged;
            // 
            // button
            // 
            button.BackColor = Color.Cyan;
            button.Location = new Point(98, 162);
            button.Name = "button";
            button.Size = new Size(100, 23);
            button.TabIndex = 1;
            button.Text = "Обчислити";
            button.UseVisualStyleBackColor = false;
            button.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(55, 35);
            label1.Name = "label1";
            label1.Size = new Size(24, 15);
            label1.TabIndex = 2;
            label1.Text = "x =";
            // 
            // ztextbox
            // 
            ztextbox.BackColor = Color.Fuchsia;
            ztextbox.Location = new Point(98, 116);
            ztextbox.Name = "ztextbox";
            ztextbox.Size = new Size(100, 23);
            ztextbox.TabIndex = 3;
            // 
            // rtextbox
            // 
            rtextbox.BackColor = Color.PaleVioletRed;
            rtextbox.Location = new Point(98, 213);
            rtextbox.Name = "rtextbox";
            rtextbox.ReadOnly = true;
            rtextbox.Size = new Size(100, 23);
            rtextbox.TabIndex = 4;
            rtextbox.TextChanged += rtextbox_TextChanged;
            // 
            // ytextbox
            // 
            ytextbox.BackColor = Color.SkyBlue;
            ytextbox.Location = new Point(98, 71);
            ytextbox.Name = "ytextbox";
            ytextbox.Size = new Size(100, 23);
            ytextbox.TabIndex = 5;
            ytextbox.TextChanged += ytextbox_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(55, 74);
            label2.Name = "label2";
            label2.Size = new Size(24, 15);
            label2.TabIndex = 6;
            label2.Text = "y =";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(55, 119);
            label3.Name = "label3";
            label3.Size = new Size(23, 15);
            label3.TabIndex = 7;
            label3.Text = "z =";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(55, 216);
            label4.Name = "label4";
            label4.Size = new Size(22, 15);
            label4.TabIndex = 8;
            label4.Text = "r =";
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label5.AutoSize = true;
            label5.Location = new Point(122, 254);
            label5.Name = "label5";
            label5.Size = new Size(128, 15);
            label5.TabIndex = 9;
            label5.Text = "Сушко О. Ю. ІПЗ-23-1";
            label5.TextAlign = ContentAlignment.BottomRight;
            label5.Click += label5_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gold;
            ClientSize = new Size(262, 286);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(ytextbox);
            Controls.Add(rtextbox);
            Controls.Add(ztextbox);
            Controls.Add(label1);
            Controls.Add(button);
            Controls.Add(xtextbox);
            ForeColor = SystemColors.ActiveCaptionText;
            MaximizeBox = false;
            MaximumSize = new Size(560, 457);
            MinimumSize = new Size(208, 324);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Лабораторна робота №1. Завдання 1";
            TransparencyKey = Color.Black;
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox xtextbox;
        private Button button;
        private Label label1;
        private TextBox ztextbox;
        private TextBox rtextbox;
        private TextBox ytextbox;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}