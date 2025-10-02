namespace RestaurantFormsApp
{
    partial class MenuChoiceForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MenuChoiceForm));
            label1 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe Print", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label1.ForeColor = Color.Silver;
            label1.Location = new Point(131, 35);
            label1.Name = "label1";
            label1.Size = new Size(874, 40);
            label1.TabIndex = 0;
            label1.Text = "Изберете възможност , с която искате да работите в ресторанта ";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe Script", 13.8F, FontStyle.Italic, GraphicsUnit.Point, 204);
            button1.ForeColor = Color.DimGray;
            button1.Location = new Point(12, 145);
            button1.Name = "button1";
            button1.Size = new Size(243, 104);
            button1.TabIndex = 1;
            button1.Text = "Добавяне в ресторанта";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe Script", 12F, FontStyle.Italic, GraphicsUnit.Point, 204);
            button2.ForeColor = Color.DimGray;
            button2.Location = new Point(186, 296);
            button2.Name = "button2";
            button2.Size = new Size(310, 77);
            button2.TabIndex = 2;
            button2.Text = "Всички данни,които се намират в ресторанта";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Font = new Font("Segoe Script", 12F, FontStyle.Italic, GraphicsUnit.Point, 204);
            button3.ForeColor = Color.DimGray;
            button3.Location = new Point(546, 174);
            button3.Name = "button3";
            button3.Size = new Size(262, 93);
            button3.TabIndex = 3;
            button3.Text = "Актуализиране и изтриване на данните в ресторанта";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Font = new Font("Segoe Script", 10.8F, FontStyle.Italic, GraphicsUnit.Point, 204);
            button4.ForeColor = Color.DimGray;
            button4.Location = new Point(857, 287);
            button4.Name = "button4";
            button4.Size = new Size(256, 86);
            button4.TabIndex = 4;
            button4.Text = "Извеждане на заявки по зададен параметър";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(113, 115);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // MenuChoiceForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(79, 9, 13);
            ClientSize = new Size(1154, 547);
            Controls.Add(pictureBox1);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label1);
            Name = "MenuChoiceForm";
            Text = "MenuChoiceForm";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private PictureBox pictureBox1;
    }
}