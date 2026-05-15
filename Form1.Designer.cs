namespace Form_Validation_Test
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            groupBox1 = new GroupBox();
            label10 = new Label();
            label8 = new Label();
            label9 = new Label();
            statusMiddleNameUA = new Label();
            statusNameUA = new Label();
            statusSurnameUA = new Label();
            txtMiddleNameEN = new TextBox();
            txtMiddleNameUA = new TextBox();
            label3 = new Label();
            label2 = new Label();
            txtNameEN = new TextBox();
            txtNameUA = new TextBox();
            label4 = new Label();
            txtSurnameEN = new TextBox();
            label1 = new Label();
            label5 = new Label();
            txtSurnameUA = new TextBox();
            label7 = new Label();
            groupBox2 = new GroupBox();
            txtPhone = new MaskedTextBox();
            label13 = new Label();
            label101 = new Label();
            textBox11 = new TextBox();
            label11 = new Label();
            label12 = new Label();
            pictureBox1 = new PictureBox();
            btnSaveToBuffer = new Button();
            button2 = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(statusMiddleNameUA);
            groupBox1.Controls.Add(statusNameUA);
            groupBox1.Controls.Add(statusSurnameUA);
            groupBox1.Controls.Add(txtMiddleNameEN);
            groupBox1.Controls.Add(txtMiddleNameUA);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtNameEN);
            groupBox1.Controls.Add(txtNameUA);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtSurnameEN);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtSurnameUA);
            groupBox1.Controls.Add(label7);
            groupBox1.Font = new Font("Segoe UI", 14F);
            groupBox1.ForeColor = SystemColors.ControlDarkDark;
            groupBox1.Location = new Point(19, 126);
            groupBox1.Margin = new Padding(10);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(10);
            groupBox1.Size = new Size(1151, 265);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "КОНТАКТНА ІНФОРМАЦІЯ";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10F);
            label10.Location = new Point(780, 224);
            label10.Name = "label10";
            label10.Size = new Size(141, 23);
            label10.TabIndex = 17;
            label10.Text = "статус перевірки";
            label10.Visible = false;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10F);
            label8.Location = new Point(396, 224);
            label8.Name = "label8";
            label8.Size = new Size(141, 23);
            label8.TabIndex = 16;
            label8.Text = "статус перевірки";
            label8.Visible = false;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10F);
            label9.Location = new Point(13, 224);
            label9.Name = "label9";
            label9.Size = new Size(141, 23);
            label9.TabIndex = 15;
            label9.Text = "статус перевірки";
            label9.Visible = false;
            // 
            // statusMiddleNameUA
            // 
            statusMiddleNameUA.AutoSize = true;
            statusMiddleNameUA.Font = new Font("Segoe UI", 10F);
            statusMiddleNameUA.Location = new Point(780, 108);
            statusMiddleNameUA.Name = "statusMiddleNameUA";
            statusMiddleNameUA.Size = new Size(141, 23);
            statusMiddleNameUA.TabIndex = 14;
            statusMiddleNameUA.Text = "статус перевірки";
            statusMiddleNameUA.Visible = false;
            // 
            // statusNameUA
            // 
            statusNameUA.AutoSize = true;
            statusNameUA.Font = new Font("Segoe UI", 10F);
            statusNameUA.Location = new Point(396, 108);
            statusNameUA.Name = "statusNameUA";
            statusNameUA.Size = new Size(141, 23);
            statusNameUA.TabIndex = 13;
            statusNameUA.Text = "статус перевірки";
            statusNameUA.Visible = false;
            // 
            // statusSurnameUA
            // 
            statusSurnameUA.AutoSize = true;
            statusSurnameUA.Font = new Font("Segoe UI", 10F);
            statusSurnameUA.Location = new Point(13, 108);
            statusSurnameUA.Name = "statusSurnameUA";
            statusSurnameUA.Size = new Size(141, 23);
            statusSurnameUA.TabIndex = 12;
            statusSurnameUA.Text = "статус перевірки";
            statusSurnameUA.Visible = false;
            // 
            // txtMiddleNameEN
            // 
            txtMiddleNameEN.Font = new Font("Arial", 14F);
            txtMiddleNameEN.Location = new Point(780, 187);
            txtMiddleNameEN.Margin = new Padding(3, 3, 0, 3);
            txtMiddleNameEN.Name = "txtMiddleNameEN";
            txtMiddleNameEN.PlaceholderText = "Введіть по-батькові (eng)";
            txtMiddleNameEN.Size = new Size(360, 34);
            txtMiddleNameEN.TabIndex = 11;
            txtMiddleNameEN.Leave += txtMiddleNameENG_Leave;
            // 
            // txtMiddleNameUA
            // 
            txtMiddleNameUA.Font = new Font("Arial", 14F);
            txtMiddleNameUA.Location = new Point(780, 71);
            txtMiddleNameUA.Margin = new Padding(3, 3, 0, 3);
            txtMiddleNameUA.Name = "txtMiddleNameUA";
            txtMiddleNameUA.PlaceholderText = "Введіть по-батькові (Укр)";
            txtMiddleNameUA.Size = new Size(360, 34);
            txtMiddleNameUA.TabIndex = 5;
            txtMiddleNameUA.Leave += txtMiddleNameUA_Leave;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = SystemColors.ActiveCaptionText;
            label3.Location = new Point(780, 156);
            label3.Name = "label3";
            label3.RightToLeft = RightToLeft.No;
            label3.Size = new Size(136, 28);
            label3.TabIndex = 10;
            label3.Text = "Middle name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(780, 40);
            label2.Name = "label2";
            label2.RightToLeft = RightToLeft.No;
            label2.Size = new Size(131, 28);
            label2.TabIndex = 4;
            label2.Text = "По-батькові";
            // 
            // txtNameEN
            // 
            txtNameEN.Font = new Font("Arial", 14F);
            txtNameEN.Location = new Point(396, 187);
            txtNameEN.Margin = new Padding(3, 3, 20, 3);
            txtNameEN.Name = "txtNameEN";
            txtNameEN.PlaceholderText = "Введіть ім'я (eng)";
            txtNameEN.Size = new Size(360, 34);
            txtNameEN.TabIndex = 9;
            txtNameEN.Leave += txtNameENG_Leave;
            // 
            // txtNameUA
            // 
            txtNameUA.Font = new Font("Arial", 14F);
            txtNameUA.Location = new Point(396, 71);
            txtNameUA.Margin = new Padding(3, 3, 20, 3);
            txtNameUA.Name = "txtNameUA";
            txtNameUA.PlaceholderText = "Введіть ім'я (укр)";
            txtNameUA.Size = new Size(360, 34);
            txtNameUA.TabIndex = 3;
            txtNameUA.Leave += txtNameUA_Leave;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = SystemColors.ActiveCaptionText;
            label4.Location = new Point(396, 156);
            label4.Name = "label4";
            label4.RightToLeft = RightToLeft.No;
            label4.Size = new Size(68, 28);
            label4.TabIndex = 8;
            label4.Text = "Name";
            // 
            // txtSurnameEN
            // 
            txtSurnameEN.Font = new Font("Arial", 14F);
            txtSurnameEN.Location = new Point(13, 187);
            txtSurnameEN.Margin = new Padding(3, 3, 20, 3);
            txtSurnameEN.Name = "txtSurnameEN";
            txtSurnameEN.PlaceholderText = "Введіть призвіще (eng)";
            txtSurnameEN.Size = new Size(360, 34);
            txtSurnameEN.TabIndex = 7;
            txtSurnameEN.Leave += txtSurnameENG_Leave;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(396, 40);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.No;
            label1.Size = new Size(51, 28);
            label1.TabIndex = 2;
            label1.Text = "Ім'я";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.ForeColor = SystemColors.ActiveCaptionText;
            label5.Location = new Point(13, 156);
            label5.Name = "label5";
            label5.RightToLeft = RightToLeft.No;
            label5.Size = new Size(95, 28);
            label5.TabIndex = 6;
            label5.Text = "Surname";
            // 
            // txtSurnameUA
            // 
            txtSurnameUA.Font = new Font("Arial", 14F);
            txtSurnameUA.Location = new Point(13, 71);
            txtSurnameUA.Margin = new Padding(3, 3, 20, 3);
            txtSurnameUA.Name = "txtSurnameUA";
            txtSurnameUA.PlaceholderText = "Введіть призвіще (укр)";
            txtSurnameUA.Size = new Size(360, 34);
            txtSurnameUA.TabIndex = 1;
            txtSurnameUA.Leave += txtSurnameUA_Leave;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label7.ForeColor = SystemColors.ActiveCaptionText;
            label7.Location = new Point(13, 40);
            label7.Name = "label7";
            label7.RightToLeft = RightToLeft.No;
            label7.Size = new Size(109, 28);
            label7.TabIndex = 0;
            label7.Text = "Прізвище";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtPhone);
            groupBox2.Controls.Add(label13);
            groupBox2.Controls.Add(label101);
            groupBox2.Controls.Add(textBox11);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(label12);
            groupBox2.Font = new Font("Segoe UI", 14F);
            groupBox2.ForeColor = SystemColors.ControlDarkDark;
            groupBox2.Location = new Point(19, 404);
            groupBox2.Margin = new Padding(10);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(10);
            groupBox2.Size = new Size(1151, 273);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "КОНТАКТНА ІНФОРМАЦІЯ";
            // 
            // txtPhone
            // 
            txtPhone.Font = new Font("Arial", 14F);
            txtPhone.Location = new Point(13, 190);
            txtPhone.Mask = "+380 00 000 00 00";
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(360, 34);
            txtPhone.TabIndex = 18;
            txtPhone.Leave += txtPhone_Leave;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 10F);
            label13.Location = new Point(13, 110);
            label13.Name = "label13";
            label13.Size = new Size(141, 23);
            label13.TabIndex = 17;
            label13.Text = "статус перевірки";
            label13.Visible = false;
            // 
            // label101
            // 
            label101.AutoSize = true;
            label101.Font = new Font("Segoe UI", 10F);
            label101.Location = new Point(13, 227);
            label101.Name = "label101";
            label101.Size = new Size(141, 23);
            label101.TabIndex = 16;
            label101.Text = "статус перевірки";
            label101.Visible = false;
            // 
            // textBox11
            // 
            textBox11.Font = new Font("Arial", 14F);
            textBox11.Location = new Point(13, 73);
            textBox11.Margin = new Padding(3, 3, 20, 3);
            textBox11.Name = "textBox11";
            textBox11.Size = new Size(743, 34);
            textBox11.TabIndex = 7;
            textBox11.TextChanged += textBox11_TextChanged;
            textBox11.Leave += textBox11_Leave;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label11.ForeColor = SystemColors.ActiveCaptionText;
            label11.Location = new Point(13, 42);
            label11.Name = "label11";
            label11.RightToLeft = RightToLeft.No;
            label11.Size = new Size(72, 28);
            label11.TabIndex = 6;
            label11.Text = "E-mail";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label12.ForeColor = SystemColors.ActiveCaptionText;
            label12.Location = new Point(13, 159);
            label12.Name = "label12";
            label12.RightToLeft = RightToLeft.No;
            label12.Size = new Size(124, 28);
            label12.TabIndex = 0;
            label12.Text = "Моб номер";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.freeden_logo;
            pictureBox1.Location = new Point(18, 25);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1152, 88);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // btnSaveToBuffer
            // 
            btnSaveToBuffer.Font = new Font("Segoe UI", 12F);
            btnSaveToBuffer.Location = new Point(19, 690);
            btnSaveToBuffer.Margin = new Padding(3, 3, 15, 3);
            btnSaveToBuffer.Name = "btnSaveToBuffer";
            btnSaveToBuffer.Size = new Size(250, 50);
            btnSaveToBuffer.TabIndex = 3;
            btnSaveToBuffer.Text = "Зберегти в буфер";
            btnSaveToBuffer.UseVisualStyleBackColor = true;
            btnSaveToBuffer.Click += btnSaveToBuffer_Click_1;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 12F);
            button2.Location = new Point(285, 690);
            button2.Margin = new Padding(0, 3, 3, 3);
            button2.Name = "button2";
            button2.Size = new Size(250, 50);
            button2.TabIndex = 4;
            button2.Text = "Очистити";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1192, 756);
            Controls.Add(button2);
            Controls.Add(btnSaveToBuffer);
            Controls.Add(pictureBox1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Перевірка коректності введених даних";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtSurnameUA;
        private Label label7;
        private TextBox txtMiddleNameUA;
        private Label label2;
        private TextBox txtNameUA;
        private Label label1;
        private TextBox txtMiddleNameEN;
        private Label label3;
        private TextBox txtNameEN;
        private Label label4;
        private TextBox txtSurnameEN;
        private Label label5;
        private GroupBox groupBox2;
        private TextBox textBox11;
        private Label label11;
        private Label label12;
        private PictureBox pictureBox1;
        private Button btnSaveToBuffer;
        private Button button2;
        private Label statusSurnameUA;
        private Label statusNameUA;
        private Label statusMiddleNameUA;
        private Label label10;
        private Label label8;
        private Label label9;
        private Label label101;
        private Label label13;
        private MaskedTextBox txtPhone;
    }
}
