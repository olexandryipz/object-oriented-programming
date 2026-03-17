namespace TravelForm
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
            countbox = new NumericUpDown();
            label1 = new Label();
            label2 = new Label();
            countrybox = new ComboBox();
            label3 = new Label();
            label4 = new Label();
            summerbox = new RadioButton();
            winterbox = new RadioButton();
            guide = new CheckBox();
            sdfg = new Label();
            costbox = new Label();
            calculate = new Button();
            daysbox = new NumericUpDown();
            linkLabel1 = new LinkLabel();
            ((System.ComponentModel.ISupportInitialize)countbox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)daysbox).BeginInit();
            SuspendLayout();
            // 
            // countbox
            // 
            countbox.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            countbox.Location = new Point(119, 48);
            countbox.Margin = new Padding(3, 2, 3, 2);
            countbox.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            countbox.Name = "countbox";
            countbox.Size = new Size(96, 32);
            countbox.TabIndex = 1;
            countbox.Value = new decimal(new int[] { 1, 0, 0, 0 });
            countbox.ValueChanged += countbox_ValueChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(27, 19);
            label1.Name = "label1";
            label1.Size = new Size(103, 25);
            label1.TabIndex = 0;
            label1.Text = "Подорож";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(54, 80);
            label2.Name = "label2";
            label2.Size = new Size(55, 25);
            label2.TabIndex = 3;
            label2.Text = "Днів:";
            // 
            // countrybox
            // 
            countrybox.DropDownStyle = ComboBoxStyle.DropDownList;
            countrybox.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            countrybox.FormattingEnabled = true;
            countrybox.Location = new Point(119, 111);
            countrybox.Margin = new Padding(3, 2, 3, 2);
            countrybox.Name = "countrybox";
            countrybox.Size = new Size(133, 33);
            countrybox.TabIndex = 5;
            countrybox.SelectedIndexChanged += countrybox_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(27, 113);
            label3.Name = "label3";
            label3.Size = new Size(74, 25);
            label3.TabIndex = 6;
            label3.Text = "Країна:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point);
            label4.Location = new Point(284, 19);
            label4.Name = "label4";
            label4.Size = new Size(111, 25);
            label4.TabIndex = 7;
            label4.Text = "Пора року";
            // 
            // summerbox
            // 
            summerbox.AutoSize = true;
            summerbox.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            summerbox.Location = new Point(291, 48);
            summerbox.Margin = new Padding(3, 2, 3, 2);
            summerbox.Name = "summerbox";
            summerbox.Size = new Size(67, 29);
            summerbox.TabIndex = 8;
            summerbox.TabStop = true;
            summerbox.Text = "Літо";
            summerbox.UseVisualStyleBackColor = true;
            // 
            // winterbox
            // 
            winterbox.AutoSize = true;
            winterbox.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            winterbox.Location = new Point(291, 79);
            winterbox.Margin = new Padding(3, 2, 3, 2);
            winterbox.Name = "winterbox";
            winterbox.Size = new Size(74, 29);
            winterbox.TabIndex = 9;
            winterbox.TabStop = true;
            winterbox.Text = "Зима";
            winterbox.UseVisualStyleBackColor = true;
            // 
            // guide
            // 
            guide.AutoSize = true;
            guide.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            guide.Location = new Point(291, 112);
            guide.Margin = new Padding(3, 2, 3, 2);
            guide.Name = "guide";
            guide.Size = new Size(123, 29);
            guide.TabIndex = 10;
            guide.Text = "Провідник";
            guide.UseVisualStyleBackColor = true;
            // 
            // sdfg
            // 
            sdfg.AutoSize = true;
            sdfg.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            sdfg.Location = new Point(25, 50);
            sdfg.Name = "sdfg";
            sdfg.Size = new Size(93, 25);
            sdfg.TabIndex = 2;
            sdfg.Text = "Кількість:";
            sdfg.Click += sdfg_Click;
            // 
            // costbox
            // 
            costbox.AutoSize = true;
            costbox.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            costbox.ForeColor = Color.Red;
            costbox.Location = new Point(27, 190);
            costbox.Name = "costbox";
            costbox.Size = new Size(138, 25);
            costbox.TabIndex = 11;
            costbox.Text = "Тотальна ціна:";
            costbox.Click += costbox_Click;
            // 
            // calculate
            // 
            calculate.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            calculate.Location = new Point(333, 157);
            calculate.Margin = new Padding(3, 2, 3, 2);
            calculate.Name = "calculate";
            calculate.Size = new Size(141, 32);
            calculate.TabIndex = 12;
            calculate.Text = "Розрахувати";
            calculate.UseVisualStyleBackColor = true;
            calculate.Click += calculate_Click;
            // 
            // daysbox
            // 
            daysbox.BorderStyle = BorderStyle.None;
            daysbox.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            daysbox.Location = new Point(119, 81);
            daysbox.Margin = new Padding(3, 2, 3, 2);
            daysbox.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            daysbox.Name = "daysbox";
            daysbox.Size = new Size(96, 28);
            daysbox.TabIndex = 4;
            daysbox.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // linkLabel1
            // 
            linkLabel1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            linkLabel1.AutoSize = true;
            linkLabel1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            linkLabel1.LinkColor = Color.Red;
            linkLabel1.Location = new Point(297, 204);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(226, 25);
            linkLabel1.TabIndex = 13;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Сушко О. Ю. гр. ІПЗ-23-1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            ClientSize = new Size(535, 238);
            Controls.Add(linkLabel1);
            Controls.Add(calculate);
            Controls.Add(costbox);
            Controls.Add(guide);
            Controls.Add(winterbox);
            Controls.Add(summerbox);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(countrybox);
            Controls.Add(daysbox);
            Controls.Add(label2);
            Controls.Add(sdfg);
            Controls.Add(countbox);
            Controls.Add(label1);
            Margin = new Padding(3, 2, 3, 2);
            MaximumSize = new Size(1052, 610);
            MinimumSize = new Size(551, 277);
            Name = "Form1";
            Text = "Подорож";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)countbox).EndInit();
            ((System.ComponentModel.ISupportInitialize)daysbox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private NumericUpDown countbox;
        private Label label1;
        private Label label2;
        private ComboBox countrybox;
        private Label label3;
        private Label label4;
        private RadioButton summerbox;
        private RadioButton winterbox;
        private CheckBox guide;
        private Label sdfg;
        private Label costbox;
        private Button calculate;
        private NumericUpDown daysbox;
        private LinkLabel linkLabel1;
    }
}