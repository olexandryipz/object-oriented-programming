namespace GlazedForm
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
            label4 = new Label();
            label1 = new Label();
            label5 = new Label();
            widthbox = new TextBox();
            heightbox = new TextBox();
            label2 = new Label();
            materialcombo = new ComboBox();
            label3 = new Label();
            singleradio = new RadioButton();
            doubleradio = new RadioButton();
            check = new CheckBox();
            costlabel = new Label();
            calculate = new Button();
            linkLabel1 = new LinkLabel();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point);
            label4.Location = new Point(18, 19);
            label4.Name = "label4";
            label4.Size = new Size(130, 25);
            label4.TabIndex = 3;
            label4.Text = "Розмір вікна";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(15, 52);
            label1.Name = "label1";
            label1.Size = new Size(122, 25);
            label1.TabIndex = 4;
            label1.Text = "Ширина(см):";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(18, 89);
            label5.Name = "label5";
            label5.Size = new Size(110, 25);
            label5.TabIndex = 5;
            label5.Text = "Висота(см):";
            // 
            // widthbox
            // 
            widthbox.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            widthbox.Location = new Point(134, 50);
            widthbox.Margin = new Padding(3, 2, 3, 2);
            widthbox.Name = "widthbox";
            widthbox.Size = new Size(110, 32);
            widthbox.TabIndex = 7;
            widthbox.TextChanged += widthbox_TextChanged;
            // 
            // heightbox
            // 
            heightbox.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            heightbox.Location = new Point(134, 87);
            heightbox.Margin = new Padding(3, 2, 3, 2);
            heightbox.Name = "heightbox";
            heightbox.Size = new Size(110, 32);
            heightbox.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(35, 126);
            label2.Name = "label2";
            label2.Size = new Size(97, 25);
            label2.TabIndex = 9;
            label2.Text = "Матеріал:";
            // 
            // materialcombo
            // 
            materialcombo.DropDownStyle = ComboBoxStyle.DropDownList;
            materialcombo.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            materialcombo.FormattingEnabled = true;
            materialcombo.Location = new Point(134, 124);
            materialcombo.Margin = new Padding(3, 2, 3, 2);
            materialcombo.Name = "materialcombo";
            materialcombo.Size = new Size(142, 33);
            materialcombo.TabIndex = 10;
            materialcombo.SelectedIndexChanged += materialcombo_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point);
            label3.ImageAlign = ContentAlignment.TopCenter;
            label3.Location = new Point(325, 19);
            label3.Name = "label3";
            label3.Size = new Size(110, 25);
            label3.TabIndex = 11;
            label3.Text = "Склопакет";
            // 
            // singleradio
            // 
            singleradio.AutoSize = true;
            singleradio.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            singleradio.Location = new Point(325, 52);
            singleradio.Margin = new Padding(3, 2, 3, 2);
            singleradio.Name = "singleradio";
            singleradio.Size = new Size(162, 29);
            singleradio.TabIndex = 12;
            singleradio.TabStop = true;
            singleradio.Text = "Однокамерний";
            singleradio.UseVisualStyleBackColor = true;
            // 
            // doubleradio
            // 
            doubleradio.AutoSize = true;
            doubleradio.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            doubleradio.Location = new Point(325, 89);
            doubleradio.Margin = new Padding(3, 2, 3, 2);
            doubleradio.Name = "doubleradio";
            doubleradio.Size = new Size(150, 29);
            doubleradio.TabIndex = 13;
            doubleradio.TabStop = true;
            doubleradio.Tag = "";
            doubleradio.Text = "Двокамерний";
            doubleradio.UseVisualStyleBackColor = true;
            // 
            // check
            // 
            check.AutoSize = true;
            check.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            check.Location = new Point(325, 125);
            check.Margin = new Padding(3, 2, 3, 2);
            check.Name = "check";
            check.Size = new Size(127, 29);
            check.TabIndex = 14;
            check.Text = "Підвіконня";
            check.UseVisualStyleBackColor = true;
            // 
            // costlabel
            // 
            costlabel.AutoSize = true;
            costlabel.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            costlabel.ForeColor = Color.Red;
            costlabel.Location = new Point(24, 185);
            costlabel.Name = "costlabel";
            costlabel.Size = new Size(88, 25);
            costlabel.TabIndex = 15;
            costlabel.Text = "Вартість:";
            // 
            // calculate
            // 
            calculate.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            calculate.Location = new Point(325, 178);
            calculate.Margin = new Padding(3, 2, 3, 2);
            calculate.Name = "calculate";
            calculate.Size = new Size(160, 36);
            calculate.TabIndex = 16;
            calculate.Text = "Розрахувати";
            calculate.UseVisualStyleBackColor = true;
            calculate.Click += calculate_Click;
            // 
            // linkLabel1
            // 
            linkLabel1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            linkLabel1.AutoSize = true;
            linkLabel1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            linkLabel1.LinkColor = Color.Red;
            linkLabel1.Location = new Point(267, 234);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(226, 25);
            linkLabel1.TabIndex = 17;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Сушко О. Ю. гр. ІПЗ-23-1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            ClientSize = new Size(511, 271);
            Controls.Add(linkLabel1);
            Controls.Add(calculate);
            Controls.Add(costlabel);
            Controls.Add(check);
            Controls.Add(doubleradio);
            Controls.Add(singleradio);
            Controls.Add(label3);
            Controls.Add(materialcombo);
            Controls.Add(label2);
            Controls.Add(heightbox);
            Controls.Add(widthbox);
            Controls.Add(label5);
            Controls.Add(label1);
            Controls.Add(label4);
            Margin = new Padding(3, 2, 3, 2);
            MaximumSize = new Size(1052, 610);
            MinimumSize = new Size(527, 310);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Склопакет";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label4;
        private Label label1;
        private Label label5;
        private TextBox widthbox;
        private TextBox heightbox;
        private Label label2;
        private ComboBox materialcombo;
        private Label label3;
        private RadioButton singleradio;
        private RadioButton doubleradio;
        private CheckBox check;
        internal Label costlabel;
        private Button calculate;
        private LinkLabel linkLabel1;
    }
}