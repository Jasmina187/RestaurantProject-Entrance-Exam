namespace RestaurantFormsApp
{
    partial class ShowEverythingInTheTablesForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ShowEverythingInTheTablesForm));
            button1 = new Button();
            button2 = new Button();
            label1 = new Label();
            comboBox1 = new ComboBox();
            listBox1 = new ListBox();
            listBox2 = new ListBox();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Font = new Font("Segoe Print", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            button1.Location = new Point(882, 561);
            button1.Name = "button1";
            button1.Size = new Size(298, 38);
            button1.TabIndex = 0;
            button1.Text = "Към главното меню";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe Print", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            button2.Location = new Point(528, 535);
            button2.Name = "button2";
            button2.Size = new Size(176, 42);
            button2.TabIndex = 1;
            button2.Text = "Резултат";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe Script", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label1.ForeColor = Color.Silver;
            label1.Location = new Point(197, 137);
            label1.Name = "label1";
            label1.Size = new Size(455, 33);
            label1.TabIndex = 2;
            label1.Text = "Изберете вашата опция за извеждане:";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7", "8" });
            comboBox1.Location = new Point(187, 535);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(267, 28);
            comboBox1.TabIndex = 3;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(818, 137);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(532, 324);
            listBox1.TabIndex = 4;
            // 
            // listBox2
            // 
            listBox2.Font = new Font("Segoe Script", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            listBox2.FormattingEnabled = true;
            listBox2.ItemHeight = 25;
            listBox2.Items.AddRange(new object[] { "1.Извеждане на всичко от служители", "2.Извеждане на всичко от клиенти", "3.Извеждане на всичко от маси", "4.Извеждане на всичко от поръчки на клиенти", "5.Извеждане на всичко от алергени", "6.Извеждане на всичко от ястие", "7.Извеждане на всичко от меню", "8.Извеждане на всичко от любимо ястие на клиент" });
            listBox2.Location = new Point(187, 227);
            listBox2.Name = "listBox2";
            listBox2.Size = new Size(536, 204);
            listBox2.TabIndex = 5;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(141, 162);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // ShowEverythingInTheTablesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(79, 9, 13);
            ClientSize = new Size(1406, 644);
            Controls.Add(pictureBox1);
            Controls.Add(listBox2);
            Controls.Add(listBox1);
            Controls.Add(comboBox1);
            Controls.Add(label1);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "ShowEverythingInTheTablesForm";
            Text = "ShowEverythingInTheTablesForm";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Label label1;
        private ComboBox comboBox1;
        private ListBox listBox1;
        private ListBox listBox2;
        private PictureBox pictureBox1;
    }
}