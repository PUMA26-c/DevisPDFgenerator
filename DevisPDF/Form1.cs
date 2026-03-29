using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace DevisPDF
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void boutonGen_Click(object sender, EventArgs e)
        {
            GeneratePDF();
        }

        public void GeneratePDF()
        {
            string outFile = Environment.CurrentDirectory + "/devis.pdf";

            // création du document
            Document document = new Document();
            PdfWriter.GetInstance(document, new FileStream(outFile, FileMode.Create));
            document.Open();

            // Couleurs
            BaseColor blue = new BaseColor(0, 75, 155);
            BaseColor gris = new BaseColor(240, 240, 240);
            BaseColor blanc = new BaseColor(255, 255, 255);

            // Polices d'écritures 
            Font policeTitre = new Font(iTextSharp.text.Font.FontFamily.HELVETICA, 20f, iTextSharp.text.Font.BOLD, blue);
            Font policeTh = new Font(iTextSharp.text.Font.FontFamily.HELVETICA, 16f, 1, blanc);

            // Page
            Paragraph p1 = new Paragraph("Vos coordonnées : " + mesInfos.Text + "\n\n", policeTitre);
            p1.Alignment = Element.ALIGN_LEFT;
            document.Add(p1);

            Paragraph p2 = new Paragraph("Le Client, " + client.Text + "\n\n", policeTitre);
            p2.Alignment = Element.ALIGN_RIGHT;
            document.Add(p2);

            Paragraph p3 = new Paragraph("Devis : " + titre.Text + "\n\n", policeTitre);
            p3.Alignment = Element.ALIGN_LEFT;
            document.Add(p3);

            // Création du tableau
            PdfPTable tableau = new PdfPTable(3);
            tableau.WidthPercentage = 100;

            AddCelltoTAB("Désigniation", policeTh, blue, tableau);
            AddCelltoTAB("Quantité", policeTh, blue, tableau);
            AddCelltoTAB("Prix (€)", policeTh, blue, tableau);

            // Lister les produits dans le tableau
            string[] infosProduit = new string[3];
            infosProduit[0] = produitNom.Text;
            infosProduit[1] = quantite.Text;
            infosProduit[2] = prix.Text;

            foreach (string info in infosProduit)
            {
                PdfPCell cell = new PdfPCell(new Phrase(info));
                cell.BackgroundColor = gris;
                cell.Padding = 7;
                cell.BorderColor = gris;
                tableau.AddCell(cell);
            }

            document.Add(tableau);
            document.Add(new Phrase("\n"));

            int prixTotal = int.Parse(prix.Text) * int.Parse(quantite.Text);

            Paragraph p4 = new Paragraph("PRIX Total : " + prixTotal + " €" + "\n\n", policeTitre);
            p4.Alignment = Element.ALIGN_LEFT;
            document.Add(p4);

            document.Close();
            Process.Start(@"cmd.exe ", @"/c " + outFile);
        }

        public void AddCelltoTAB(string str, Font f, BaseColor c, PdfPTable t)
        {
            // Case du tableau
            PdfPCell cell1 = new PdfPCell(new Phrase(str, f));
            cell1.BackgroundColor = c;
            cell1.Padding = 7;
            cell1.BorderColor = c;
            // cell1.HorizontalAlignment = Element.ALIGN_CENTER;
            t.AddCell(cell1);
        }
    }
}
