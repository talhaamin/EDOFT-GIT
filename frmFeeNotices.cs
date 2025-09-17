using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DomainLayer;
using DataLayer;
using Utility;
using System.Collections;
using System.Linq;

namespace EdoftExpress
{
    public partial class frmFeeNotices : EdoftExpress.frmTemplateDetail
    {
        public frmFeeNotices()
        {
            InitializeComponent();
            this.printDocument1.BeginPrint += new System.Drawing.Printing.PrintEventHandler(this.printDocument1_BeginPrint);
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            this.btnPrintPreview.Click += new System.EventHandler(this.btnPrintPreview_Click);
            this.btnPageSetup.Click += new System.EventHandler(this.btnPageSetup_Click);
          
        }

        private void frmFeeNotices_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            tlpNotice1.Visible = true;
            
        
        }
     

   

      
       

      


        private void btnAddDesignation_Click(object sender, EventArgs e)
        {
           
        }

       

      

        private void saveFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }

        private void fontDialog1_Apply(object sender, EventArgs e)
        {

        }

        private void printPreviewDialog1_Load(object sender, EventArgs e)
        {

        }

        private int checkPrint;
        private void btnPageSetup_Click(object sender, System.EventArgs e)
        {
            pageSetupDialog1.ShowDialog();
        }

        private void btnPrintPreview_Click(object sender, System.EventArgs e)
        {
            printPreviewDialog1.ShowDialog();
        }

        private void btnPrint_Click(object sender, System.EventArgs e)
        {
            if (printDialog1.ShowDialog() == DialogResult.OK)
                printDocument1.Print();
        }

        private void printDocument1_BeginPrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            checkPrint = 0;
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            // Print the content of RichTextBox. Store the last character printed.
            checkPrint = richTextBoxPrintCtrl1.Print(checkPrint, richTextBoxPrintCtrl1.TextLength, e);

            // Check for more pages
            if (checkPrint < richTextBoxPrintCtrl1.TextLength)
                e.HasMorePages = true;
            else
                e.HasMorePages = false;
        }

        private void btnFont_Click(object sender, EventArgs e)
        {
            fontDialog1.ShowDialog();
            richTextBoxPrintCtrl1.SelectionFont = fontDialog1.Font;
            richTextBoxPrintCtrl1.SelectionColor = fontDialog1.Color;

        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (openFileDialog1.ShowDialog() != DialogResult.Cancel)
            {

                richTextBoxPrintCtrl1.LoadFile(openFileDialog1.FileName, RichTextBoxStreamType.RichText);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() != DialogResult.Cancel)
            {

                richTextBoxPrintCtrl1.SaveFile(saveFileDialog1.FileName, RichTextBoxStreamType.RichText);

            }
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            try
            {

                if (openFileDialog1.ShowDialog() != DialogResult.Cancel)
                {

                    richTextBoxPrintCtrl1.LoadFile(openFileDialog1.FileName, RichTextBoxStreamType.RichText);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSaveFile_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() != DialogResult.Cancel)
            {

                richTextBoxPrintCtrl1.SaveFile(saveFileDialog1.FileName, RichTextBoxStreamType.RichText);

            }
        }

        private void btnFont_Click_1(object sender, EventArgs e)
        {
            fontDialog1.ShowDialog();
            richTextBoxPrintCtrl1.SelectionFont = fontDialog1.Font;
            richTextBoxPrintCtrl1.SelectionColor = fontDialog1.Color;

        }


    }
}
