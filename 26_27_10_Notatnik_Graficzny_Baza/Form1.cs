using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
/*
CREATE TABLE [dbo].[Page]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY,
	[Title] NVARCHAR(255) NOT NULL
)
CREATE TABLE [dbo].[Line] (
    [Id]     INT IDENTITY (1, 1) NOT NULL,
    [StartX] INT NOT NULL,
    [StartY] INT NOT NULL,
    [StopX]  INT NOT NULL,
    [StopY]  INT NOT NULL,
    [Color]  INT NOT NULL,
    [PageId] INT NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Line_Page] FOREIGN KEY ([PageId]) REFERENCES [dbo].[Page] ([Id])
);
*/
namespace _26_27_10_Notatnik_Graficzny_Baza
{
    public partial class Form1 : Form
    {
        private DBDataContext db = new DBDataContext();
        private Point startPoint;
        public Form1()
        {
            InitializeComponent();
            bColor.BackColor = Color.DarkBlue;
            ReloadList();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (lbPages.SelectedItem is Page)
            {
                Page selectedPage = lbPages.SelectedItem as Page;
                selectedPage.Title = tbTitle.Text;
                db.SubmitChanges();
                ReloadList(selectedPage);
            }
        }

        private void bColor_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            if (cd.ShowDialog() == DialogResult.OK)
            {
                bColor.BackColor = cd.Color;
            }
        }

        private void btAddPage_Click(object sender, EventArgs e)
        {
            Page newPage = new Page();
            newPage.Title = "New Page";
            db.Pages.InsertOnSubmit(newPage);
            db.SubmitChanges();
            ReloadList(newPage);
            ReloadPage();
        }

        private void ReloadList(Page page = null)
        {
            lbPages.Items.Clear();
            lbPages.Items.AddRange(db.Pages.ToArray());
            if (page != null)
            {
                lbPages.SelectedItem = page;
            }
            else if (lbPages.Items.Count > 0)
            {
                lbPages.SelectedIndex = 0;
            }
        }

        private void lbPages_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbPages.SelectedItem is Page)
            {
                Page selectedPage = lbPages.SelectedItem as Page;
                tbTitle.Text = selectedPage.Title;
                ReloadPage();
            }
        }

        private void pbVisualization_MouseDown(object sender, MouseEventArgs e)
        {
            startPoint = e.Location;
        }

        private void pbVisualization_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (lbPages.SelectedItem is Page)
                {
                    Page selectedPage = lbPages.SelectedItem as Page;

                    Point stopPoint = e.Location;

                    Line newLine = new Line();
                    newLine.StartX = startPoint.X;
                    newLine.StartY = startPoint.Y;
                    newLine.StopX = stopPoint.X;
                    newLine.StopY = stopPoint.Y;
                    newLine.Color = bColor.BackColor.ToArgb();

                    selectedPage.Lines.Add(newLine);
                    //newLine.Page = selectedPage;

                    db.Lines.InsertOnSubmit(newLine);
                    db.SubmitChanges();

                    startPoint = stopPoint;

                    ReloadPage();
                }
            }
        }

        private void ReloadPage()
        {
            if (lbPages.SelectedItem is Page)
            {
                Page selectedPage = lbPages.SelectedItem as Page;

                pbVisualization.Image = new Bitmap(pbVisualization.Width, pbVisualization.Height);
                Graphics g = Graphics.FromImage(pbVisualization.Image);

                g.Clear(Color.White);
                foreach (Line line in selectedPage.Lines)
                {
                    g.DrawLine(new Pen(Color.FromArgb(line.Color), 2),
                               line.StartX, line.StartY, line.StopX, line.StopY);
                }
                pbVisualization.Refresh();
            }
        }

        private void bDeletePage_Click(object sender, EventArgs e)
        {
            if (lbPages.SelectedItem is Page)
            {
                Page selectedPage = lbPages.SelectedItem as Page;

                db.Lines.DeleteAllOnSubmit(selectedPage.Lines);
                db.Pages.DeleteOnSubmit(selectedPage);
                db.SubmitChanges();
                ReloadList();
                ReloadPage();
            }
        }

        private void wyczyśćToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (lbPages.SelectedItem is Page)
            {
                Page selectedPage = lbPages.SelectedItem as Page;

                db.Lines.DeleteAllOnSubmit(selectedPage.Lines);
                db.SubmitChanges();
                ReloadPage();
            }
        }
    }
}
