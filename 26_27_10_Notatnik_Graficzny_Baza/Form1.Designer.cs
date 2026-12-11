namespace _26_27_10_Notatnik_Graficzny_Baza
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.lbPages = new System.Windows.Forms.ListBox();
            this.btAddPage = new System.Windows.Forms.Button();
            this.tbTitle = new System.Windows.Forms.TextBox();
            this.bColor = new System.Windows.Forms.Button();
            this.pbVisualization = new System.Windows.Forms.PictureBox();
            this.bDeletePage = new System.Windows.Forms.Button();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.wyczyśćToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.pbVisualization)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbPages
            // 
            this.lbPages.FormattingEnabled = true;
            this.lbPages.ItemHeight = 16;
            this.lbPages.Location = new System.Drawing.Point(12, 41);
            this.lbPages.Name = "lbPages";
            this.lbPages.Size = new System.Drawing.Size(130, 372);
            this.lbPages.TabIndex = 0;
            this.lbPages.SelectedIndexChanged += new System.EventHandler(this.lbPages_SelectedIndexChanged);
            // 
            // btAddPage
            // 
            this.btAddPage.Location = new System.Drawing.Point(12, 12);
            this.btAddPage.Name = "btAddPage";
            this.btAddPage.Size = new System.Drawing.Size(130, 23);
            this.btAddPage.TabIndex = 1;
            this.btAddPage.Text = "Nowa strona";
            this.btAddPage.UseVisualStyleBackColor = true;
            this.btAddPage.Click += new System.EventHandler(this.btAddPage_Click);
            // 
            // tbTitle
            // 
            this.tbTitle.Location = new System.Drawing.Point(170, 13);
            this.tbTitle.Name = "tbTitle";
            this.tbTitle.Size = new System.Drawing.Size(537, 22);
            this.tbTitle.TabIndex = 2;
            this.tbTitle.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // bColor
            // 
            this.bColor.Location = new System.Drawing.Point(713, 11);
            this.bColor.Name = "bColor";
            this.bColor.Size = new System.Drawing.Size(75, 23);
            this.bColor.TabIndex = 3;
            this.bColor.UseVisualStyleBackColor = true;
            this.bColor.Click += new System.EventHandler(this.bColor_Click);
            // 
            // pbVisualization
            // 
            this.pbVisualization.ContextMenuStrip = this.contextMenuStrip1;
            this.pbVisualization.Location = new System.Drawing.Point(170, 41);
            this.pbVisualization.Name = "pbVisualization";
            this.pbVisualization.Size = new System.Drawing.Size(618, 397);
            this.pbVisualization.TabIndex = 4;
            this.pbVisualization.TabStop = false;
            this.pbVisualization.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pbVisualization_MouseDown);
            this.pbVisualization.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pbVisualization_MouseMove);
            // 
            // bDeletePage
            // 
            this.bDeletePage.Location = new System.Drawing.Point(12, 415);
            this.bDeletePage.Name = "bDeletePage";
            this.bDeletePage.Size = new System.Drawing.Size(130, 23);
            this.bDeletePage.TabIndex = 5;
            this.bDeletePage.Text = "Usuń stronę";
            this.bDeletePage.UseVisualStyleBackColor = true;
            this.bDeletePage.Click += new System.EventHandler(this.bDeletePage_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.wyczyśćToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(134, 28);
            // 
            // wyczyśćToolStripMenuItem
            // 
            this.wyczyśćToolStripMenuItem.Name = "wyczyśćToolStripMenuItem";
            this.wyczyśćToolStripMenuItem.Size = new System.Drawing.Size(210, 24);
            this.wyczyśćToolStripMenuItem.Text = "Wyczyść";
            this.wyczyśćToolStripMenuItem.Click += new System.EventHandler(this.wyczyśćToolStripMenuItem_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.bDeletePage);
            this.Controls.Add(this.pbVisualization);
            this.Controls.Add(this.bColor);
            this.Controls.Add(this.tbTitle);
            this.Controls.Add(this.btAddPage);
            this.Controls.Add(this.lbPages);
            this.MaximumSize = new System.Drawing.Size(818, 497);
            this.MinimumSize = new System.Drawing.Size(818, 497);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pbVisualization)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lbPages;
        private System.Windows.Forms.Button btAddPage;
        private System.Windows.Forms.TextBox tbTitle;
        private System.Windows.Forms.Button bColor;
        private System.Windows.Forms.PictureBox pbVisualization;
        private System.Windows.Forms.Button bDeletePage;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem wyczyśćToolStripMenuItem;
    }
}

