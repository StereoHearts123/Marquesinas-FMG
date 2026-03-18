using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using Ghostscript.NET;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing.Imaging;
using System.Web;
using iTextSharp.text.pdf;
using iTextSharp.text;
using Marquesina.DataAccess.Entidades;
using Marquesina.DataAccess;


namespace Marquesina
{
    public partial class InstOperacion : Form
    {
        public InstOperacion(String Recurso, String Num_Parte, int ID_Subresource)
        {
            InitializeComponent();
            this.Recurso = Recurso;
            this.ID_Subresource = ID_Subresource;
            this.Num_Parte = Num_Parte;
            //this.Side = Side;
        }
        String Recurso, Side, Num_Parte, IdNum; int ID_Subresource;
        // LOAD PARA INTEGRAR LA CARGA DE INSTRUCCION DE OPERACIÓN 
        private void InstOperacion_Load(object sender, EventArgs e)
        {
            //ABRIMOS CONEXIÓN A LA BD 
            String Direccion="";
            /*-------------------BUSCAR INFORMACION EN MASTERWEB----------------------------*/
            //CONDICION PARA VERIFICAR SI ES MARQUESINA MANUAL O POR MES 
            //BUSCAR EL NUMERO DE PARTE ACTUAL CORRIENDO EN MARS
            try
            {
                //**********************OBTENER NUMERO DE PARTE*********************
                NumParte num = NumParteDAL.ObtenerPartNumer(Recurso, Side, ID_Subresource);
                if (num.PartNumber == null)
                {
                    IdNum = "0";
                }
                else
                {
                    IdNum = num.PartNumber;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

           //+++++++++++++++++++++++BUSCAMOS EL DOCUMENTO CORRESPONDIENTE +++++++++++++++
                Documento doc = DocumentoDAL.ObtenerDocumento(Recurso, "INSPECCION", IdNum);
                try
                {
                    if (doc == null)
                    {
                        Direccion = "NHI";
                    }
                    else
                    {
                        Direccion = doc.Direccion;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                }

                if (Direccion != "NHI" || Direccion != "")
                {
                    //DECLARACION DE VARIABLES 
                    string FileName = "II-CAL-" + Recurso;
                    String PdfFolderPath = @"C:\Temp\" + FileName + ".pdf";
                    try
                    {
                        //DESCARGAR INFORMACION DE MASTERWEB PARA MANIPULACION
                        ConvertirPDF(Direccion, FileName);
                        //CONVERTIR INFORMACION EN IMAGEN MANIPULACION DE DATOS 
                        Pdf2ImageConversion(FileName, PdfFolderPath);
                        //MOSTRAR LA INFORMACIÓN
                        pctInstruccion.Image = System.Drawing.Image.FromFile(@"C:\Temp\" + FileName + ".jpeg");
                    }
                    catch
                    {
                        //MOSTRAR LA INFORMACIÓN
                        pctInstruccion.Image = Properties.Resources.contenido_no_disponible;
                    }
                    finally
                    {
                        //INICIAMOS EL TIMER PARA VALIDAR CAMBIO DE MODELO Y REPETIR CICLO 
                        timer1.Enabled = true;
                        timer1.Interval = 3000;
                        timer1.Start();
                    }
                }
                else
                {
                    //EN CASO DE NO EXISTA INFORMACION EN MASTERWEB
                    pctInstruccion.Image = Properties.Resources.nohayinformacion;
                }
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            //VERIFICA SI SE REALIZO UN CAMBIO DE WELD
            string Numero="";
            //BUSCAR EL NUMERO DE PARTE ACTUAL CORRIENDO EN MARS
            try
            {
                //**********************OBTENER NUMERO DE PARTE*********************
                NumParte num = NumParteDAL.ObtenerPartNumer(Recurso, Side, ID_Subresource);
                if (num.PartNumber == null)
                {
                    Numero = "0";
                }
                else
                {
                    Numero = num.PartNumber;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            if (Numero != IdNum && Numero != "0")
            {
                //LIMPIAMOS PICTURE BOX 
                pctInstruccion.Image.Dispose();
                pctInstruccion.Image = null;
                pctInstruccion.Image = Properties.Resources.cargando;
                String Direccion;
                Documento doc = DocumentoDAL.ObtenerDocumento(Recurso, "INSPECCION", Numero);
                if (doc == null)
                {
                    Direccion = "NHI";
                }
                else
                {
                    Direccion = doc.Direccion;
                }
                IdNum = Numero;
                if (Direccion != "NHI")
                {
                    //DECLARACION DE VARIABLES 
                    string FileName = "II-CAL-" + Recurso;
                    string PdfFolderPath = @"C:\Temp\" + FileName + ".pdf";
                    try
                    {
                        //DESCARGAR INFORMACION DE MASTERWEB PARA MANIPULACION
                        ConvertirPDF(Direccion, FileName);
                        //CONVERTIR INFORMACION EN IMAGEN MANIPULACION DE DATOS 
                        Pdf2ImageConversion(FileName, PdfFolderPath);
                        //LIMPIAMOS PICTURE BOX 
                        pctInstruccion.Image.Dispose();
                        pctInstruccion.Image = null;
                        //MOSTRAR LA INFORMACIÓN
                        pctInstruccion.Image = System.Drawing.Image.FromFile(@"C:\Temp\" + FileName + ".jpeg");
                    }
                    catch
                    {
                        //LIMPIAMOS PICTURE BOX 
                        pctInstruccion.Image.Dispose();
                        pctInstruccion.Image = null;
                        //MOSTRAR LA INFORMACIÓN
                        pctInstruccion.Image = Properties.Resources.contenido_no_disponible;
                    }
                }
                else
                {
                    //EN CASO DE INFORMACION VACIA MOSTRAR
                    pctInstruccion.Image = Properties.Resources.nohayinformacion;
                }
            }
        }
        //METODO PARA CONVERTIR PDF A IMAGEN
        private void Pdf2ImageConversion(string FileName, string PdfFolderPath)
        {
            try
            {
                String FileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(FileName);
                String ImgFolderPath = @"C:\Temp\" + FileNameWithoutExtension + ".jpeg";
                GhostscriptPngDevice img = new GhostscriptPngDevice(GhostscriptPngDeviceType.Png16m);
                img.GraphicsAlphaBits = GhostscriptImageDeviceAlphaBits.V_4;
                img.TextAlphaBits = GhostscriptImageDeviceAlphaBits.V_4;
                img.ResolutionXY = new GhostscriptImageDeviceResolution(200, 200);
                img.InputFiles.Add(PdfFolderPath);
                img.Pdf.FirstPage = 1;
                img.Pdf.LastPage = 1;
                img.PostScript = string.Empty;
                img.OutputPath = ImgFolderPath;
                img.Process();
            }
            catch
            {
                String FileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(FileName);
                String ImgFolderPath = @"C:\Temp\" + FileNameWithoutExtension + ".jpg";
                //PAUSA PARA VOLVER A EJECUTAR EL GHOSTSCRIPT
                var info = new System.IO.FileInfo(ImgFolderPath);
                if (info.Exists.Equals(false))
                {
                    //System.IO.File.Delete(ImgFolderPath);
                    GhostscriptPngDevice dev = new GhostscriptPngDevice(GhostscriptPngDeviceType.Png16m);
                    dev.GraphicsAlphaBits = GhostscriptImageDeviceAlphaBits.V_4;
                    dev.TextAlphaBits = GhostscriptImageDeviceAlphaBits.V_4;
                    dev.ResolutionXY = new GhostscriptImageDeviceResolution(200, 200);
                    dev.InputFiles.Add(PdfFolderPath);
                    dev.Pdf.FirstPage = 1;
                    dev.Pdf.LastPage = 1;
                    dev.CustomSwitches.Add("-sDEVICE=display");
                    dev.CustomSwitches.Add("-sPAPERSIZE"); // custom parameter
                    dev.OutputPath = ImgFolderPath;
                    dev.Process();
                }
            }
        }

        private void pctInstruccion_Click(object sender, EventArgs e)
        {

        }

        //METODO PARA CONVERTIR PDF
        private void ConvertirPDF(string InputPath, string FileName)
        {
            try
            {
                String FileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(FileName);
                String OutPath = @"C:\Temp\" + FileNameWithoutExtension + ".pdf";
                //Objeto para leer el pdf original
                PdfReader oReader = new PdfReader(InputPath);
                //Objeto que tiene el tamaño de nuestro documento
                iTextSharp.text.Rectangle oSize = oReader.GetPageSizeWithRotation(1);
                int rotation = oReader.GetPageRotation(1);
                oSize.Rotation = 0;
                Document oDocument = new Document(oSize);
                // Creamos el objeto en el cual haremos la inserción
                FileStream oFS = new FileStream(OutPath, FileMode.Create, FileAccess.Write);
                PdfWriter oWriter = PdfWriter.GetInstance(oDocument, oFS);
                oDocument.Open();
                //El contenido del pdf, aqui se hace la escritura del contenido
                PdfContentByte oPDF = oWriter.DirectContent;

                PdfReader.unethicalreading = true;
                //crea una nueva pagina y agrega el pdf original
                //oReader.ro
                iTextSharp.text.Rectangle psize = oReader.GetPageSizeWithRotation(1);
                PdfImportedPage page = oWriter.GetImportedPage(oReader, 1);
                if (rotation == 0)
                {
                    oPDF.AddTemplate(page, 1f, 0, 0, 1f, 0, 0);
                }
                else if (rotation == 90)
                {
                    oPDF.AddTemplate(page, 0, -1f, 1f, 0, 0, psize.Height);
                }
                else if (rotation == 180)
                {
                    oPDF.AddTemplate(page, -1f, 0, 0, -1f, psize.Width, psize.Height);
                }
                else if (rotation == 270)
                {
                    oPDF.AddTemplate(page, 0, 1.0F, -1.0F, 0, psize.Width, 0);
                }
                // Cerramos los objetos utilizados
                oDocument.Close();
                oFS.Close();
                oWriter.Close();
                oReader.Close();
            }
            catch (Exception)
            {
                MessageBox.Show("Revisa la instrucción de operacion en Masterweb, verifica que el documento no se encuentre en -> OBSOLETOS", "Aviso",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }            
        }
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void CargarDocumento()
        {
            string Direccion = "";

            try
            {
                NumParte num = NumParteDAL.ObtenerPartNumer(Recurso, Side, ID_Subresource);

                if (num.PartNumber == null)
                    IdNum = "0";
                else
                    IdNum = num.PartNumber;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            Documento doc = DocumentoDAL.ObtenerDocumento(Recurso, "INSPECCION", IdNum);

            if (doc == null)
                Direccion = "NHI";
            else
                Direccion = doc.Direccion;

            if (Direccion != "NHI" && Direccion != "")
            {
                MostrarPDF(Direccion);
            }
            else
            {
                pctInstruccion.Image = Properties.Resources.nohayinformacion;
            }

            timer1.Start();
        }

        private void MostrarPDF(string Direccion)
        {
            string FileName = "II-CAL-" + Recurso;
            string PdfFolderPath = @"C:\Temp\" + FileName + ".pdf";

            try
            {
                ConvertirPDF(Direccion, FileName);

                Pdf2ImageConversion(FileName, PdfFolderPath);

                if (pctInstruccion.Image != null)
                {
                    pctInstruccion.Image.Dispose();
                    pctInstruccion.Image = null;
                }

                pctInstruccion.Image = System.Drawing.Image.FromFile(@"C:\Temp\" + FileName + ".jpeg");
            }
            catch
            {
                pctInstruccion.Image = Properties.Resources.contenido_no_disponible;
            }
        }

    }
}
