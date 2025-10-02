namespace RestaurantFormsApp
{
    partial class AddForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddForm));
            button1 = new Button();
            label1 = new Label();
            comboBox1 = new ComboBox();
            listBox1 = new ListBox();
            listBox2 = new ListBox();
            button2 = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Font = new Font("Segoe Script", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button1.Location = new Point(826, 527);
            button1.Name = "button1";
            button1.Size = new Size(272, 40);
            button1.TabIndex = 0;
            button1.Text = "Към главното меню";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe Script", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label1.ForeColor = Color.Silver;
            label1.Location = new Point(229, 43);
            label1.Name = "label1";
            label1.Size = new Size(600, 46);
            label1.TabIndex = 1;
            label1.Text = "Изберете вашата опция за добавяне:\r\n";
            label1.Click += label1_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7", "8" });
            comboBox1.Location = new Point(811, 161);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 2;
            // 
            // listBox1
            // 
            listBox1.Font = new Font("Segoe Print", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 26;
            listBox1.Items.AddRange(new object[] { "1.Добавяне на клиенти", "2.Добавяне на служители", "3.Добавяне на маси", "4.Добавяне на поръчки на клиенти", "5.Добавяне на алергени", "6.Добавяне на ястие", "7.Добавяне на меню", "8.Добавяне на любимо ястие на клиент " });
            listBox1.Location = new Point(380, 112);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(352, 212);
            listBox1.TabIndex = 3;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // listBox2
            // 
            listBox2.FormattingEnabled = true;
            listBox2.Location = new Point(32, 327);
            listBox2.Name = "listBox2";
            listBox2.Size = new Size(327, 224);
            listBox2.TabIndex = 4;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe Script", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            button2.Location = new Point(472, 424);
            button2.Name = "button2";
            button2.Size = new Size(178, 40);
            button2.TabIndex = 5;
            button2.Text = "Резултат";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 27);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(152, 126);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // AddForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(79, 13, 0);
            ClientSize = new Size(1129, 595);
            Controls.Add(pictureBox1);
            Controls.Add(button2);
            Controls.Add(listBox2);
            Controls.Add(listBox1);
            Controls.Add(comboBox1);
            Controls.Add(label1);
            Controls.Add(button1);
            Name = "AddForm";
            Text = "AddForm";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private ComboBox comboBox1;
        private ListBox listBox1;
        private ListBox listBox2;
        private Button button2;
        private PictureBox pictureBox1;
    }
}