namespace oooooooooo2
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
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            inputTxtfileToolStripMenuItem = new ToolStripMenuItem();
            saveAsTxtFileToolStripMenuItem = new ToolStripMenuItem();
            editToolStripMenuItem = new ToolStripMenuItem();
            viewToolStripMenuItem = new ToolStripMenuItem();
            sortToolStripMenuItem = new ToolStripMenuItem();
            aTOZToolStripMenuItem = new ToolStripMenuItem();
            zToAToolStripMenuItem = new ToolStripMenuItem();
            dataGridView1 = new DataGridView();
            comboBox1 = new ComboBox();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, editToolStripMenuItem, viewToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { inputTxtfileToolStripMenuItem, saveAsTxtFileToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "File";
            // 
            // inputTxtfileToolStripMenuItem
            // 
            inputTxtfileToolStripMenuItem.Name = "inputTxtfileToolStripMenuItem";
            inputTxtfileToolStripMenuItem.Size = new Size(180, 22);
            inputTxtfileToolStripMenuItem.Text = "Import Text File";
            inputTxtfileToolStripMenuItem.TextImageRelation = TextImageRelation.Overlay;
            inputTxtfileToolStripMenuItem.Click += inputTxtfileToolStripMenuItem_Click;
            // 
            // saveAsTxtFileToolStripMenuItem
            // 
            saveAsTxtFileToolStripMenuItem.Name = "saveAsTxtFileToolStripMenuItem";
            saveAsTxtFileToolStripMenuItem.Size = new Size(180, 22);
            saveAsTxtFileToolStripMenuItem.Text = "Save As Text File";
            saveAsTxtFileToolStripMenuItem.Click += saveAsTxtFileToolStripMenuItem_Click;
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Size = new Size(39, 20);
            editToolStripMenuItem.Text = "Edit";
            // 
            // viewToolStripMenuItem
            // 
            viewToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { sortToolStripMenuItem });
            viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            viewToolStripMenuItem.Size = new Size(44, 20);
            viewToolStripMenuItem.Text = "View";
            // 
            // sortToolStripMenuItem
            // 
            sortToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { aTOZToolStripMenuItem, zToAToolStripMenuItem });
            sortToolStripMenuItem.Name = "sortToolStripMenuItem";
            sortToolStripMenuItem.Size = new Size(95, 22);
            sortToolStripMenuItem.Text = "Sort";
            // 
            // aTOZToolStripMenuItem
            // 
            aTOZToolStripMenuItem.Name = "aTOZToolStripMenuItem";
            aTOZToolStripMenuItem.Size = new Size(107, 22);
            aTOZToolStripMenuItem.Text = "A To Z";
            // 
            // zToAToolStripMenuItem
            // 
            zToAToolStripMenuItem.Name = "zToAToolStripMenuItem";
            zToAToolStripMenuItem.Size = new Size(107, 22);
            zToAToolStripMenuItem.Text = "Z To A";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 97);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(636, 316);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(36, 49);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(203, 23);
            comboBox1.TabIndex = 2;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(comboBox1);
            Controls.Add(dataGridView1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem inputTxtfileToolStripMenuItem;
        private ToolStripMenuItem saveAsTxtFileToolStripMenuItem;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripMenuItem viewToolStripMenuItem;
        private ToolStripMenuItem sortToolStripMenuItem;
        private ToolStripMenuItem aTOZToolStripMenuItem;
        private ToolStripMenuItem zToAToolStripMenuItem;
        private DataGridView dataGridView1;
        private ComboBox comboBox1;
    }
}
