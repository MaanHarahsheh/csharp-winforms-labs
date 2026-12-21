namespace WinFormsApp10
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
            button1 = new Button();
            textBox1 = new TextBox();
            button2 = new Button();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            button3 = new Button();
            textBox4 = new TextBox();
            button4 = new Button();
            textBox5 = new TextBox();
            button5 = new Button();
            textBox6 = new TextBox();
            button6 = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(68, 39);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 0;
            button1.Text = "Read Text File";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(212, 39);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(563, 23);
            textBox1.TabIndex = 1;
            // 
            // button2
            // 
            button2.Location = new Point(42, 103);
            button2.Name = "button2";
            button2.Size = new Size(140, 23);
            button2.TabIndex = 2;
            button2.Text = "Number of lines";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(212, 103);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(56, 23);
            textBox2.TabIndex = 3;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(212, 156);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(56, 23);
            textBox3.TabIndex = 5;
            // 
            // button3
            // 
            button3.Location = new Point(42, 156);
            button3.Name = "button3";
            button3.Size = new Size(140, 23);
            button3.TabIndex = 4;
            button3.Text = "Number of Letters";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(212, 207);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(56, 23);
            textBox4.TabIndex = 7;
            // 
            // button4
            // 
            button4.Location = new Point(42, 207);
            button4.Name = "button4";
            button4.Size = new Size(140, 23);
            button4.TabIndex = 6;
            button4.Text = "Number of Upper";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(212, 253);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(56, 23);
            textBox5.TabIndex = 9;
            // 
            // button5
            // 
            button5.Location = new Point(42, 252);
            button5.Name = "button5";
            button5.Size = new Size(140, 23);
            button5.TabIndex = 8;
            button5.Text = "Number of Integer";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(212, 311);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(56, 23);
            textBox6.TabIndex = 11;
            // 
            // button6
            // 
            button6.Location = new Point(42, 310);
            button6.Name = "button6";
            button6.Size = new Size(140, 23);
            button6.TabIndex = 10;
            button6.Text = "Number of Double";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textBox6);
            Controls.Add(button6);
            Controls.Add(textBox5);
            Controls.Add(button5);
            Controls.Add(textBox4);
            Controls.Add(button4);
            Controls.Add(textBox3);
            Controls.Add(button3);
            Controls.Add(textBox2);
            Controls.Add(button2);
            Controls.Add(textBox1);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button button1;
        private TextBox textBox1;
        private Button button2;
        private TextBox textBox2;
        private TextBox textBox3;
        private Button button3;
        private TextBox textBox4;
        private Button button4;
        private TextBox textBox5;
        private Button button5;
        private TextBox textBox6;
        private Button button6;
    }
}
