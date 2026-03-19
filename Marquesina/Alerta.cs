using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ghostscript.NET;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;
using iTextSharp.text.pdf;
using System.IO;
using iTextSharp.text;
using Marquesina.DataAccess.Entidades;
using Marquesina.DataAccess;
using System.Threading;

namespace Marquesina
{
    public partial class Alerta : Form
    {
        private string Recurso, Side, Num_Parte;
        private int ID_Subresource;
        private string currentPartNumber;
        private System.Windows.Forms.Timer refreshTimer;
        private readonly object imageLock = new object();

        public Alerta(string Recurso, string Num_Parte, int ID_Subresource)
        {
            InitializeComponent();
            this.Recurso = Recurso;
            this.ID_Subresource = ID_Subresource;
            this.Num_Parte = Num_Parte;
            this.Side = ""; // IMPORTANTE: Asignar el valor correcto de Side

            // Configurar Timer para 10 minutos
            refreshTimer = new System.Windows.Forms.Timer();
            refreshTimer.Interval = 5; // 10 minutos
            refreshTimer.Tick += timer2_Tick;
        }

        private async void Alerta_Load(object sender, EventArgs e)
        {
            await LoadDocumentAsync();
            refreshTimer.Start();
        }

        private async void timer2_Tick(object sender, EventArgs e)
        {
            try
            {
                string newPartNumber = await GetCurrentPartNumberAsync();

                if (string.IsNullOrEmpty(newPartNumber) || newPartNumber == "0")
                    return;

                if (int.TryParse(newPartNumber, out int nuevo) &&
                    int.TryParse(currentPartNumber ?? "0", out int anterior))
                {
                    if (nuevo != anterior)
                    {
                        Console.WriteLine($"Cambio detectado: {currentPartNumber} -> {newPartNumber}");
                        await LoadDocumentAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en timer: {ex.Message}");
            }
        }

        private async Task<string> GetCurrentPartNumberAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    NumParte num = NumParteDAL.ObtenerPartNumer(Recurso, "", ID_Subresource);

                    if (num?.PartNumber == null)
                        return "0";

                    string partNumber = num.PartNumber.Trim();

                    if (int.TryParse(partNumber, out int numericValue))
                        return numericValue.ToString();

                    return partNumber;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error obteniendo número: {ex.Message}");
                    return "0";
                }
            });
        }

        private async Task LoadDocumentAsync()
        {
            try
            {
                SafeSetImage(Properties.Resources.cargando);

                string rawPartNumber = await GetCurrentPartNumberAsync();

                if (int.TryParse(rawPartNumber, out int numericValue))
                    currentPartNumber = numericValue.ToString();
                else
                    currentPartNumber = rawPartNumber;

                Console.WriteLine($"Número de parte actual: {currentPartNumber}");

                if (currentPartNumber == "0" || string.IsNullOrEmpty(currentPartNumber))
                {
                    SafeSetImage(Properties.Resources.nohayinformacion);
                    return;
                }

                Documento doc = await Task.Run(() =>
                    DocumentoDAL.ObtenerDocumento(Recurso, "ALERTA", currentPartNumber));

                if (doc == null || string.IsNullOrEmpty(doc.Direccion))
                {
                    SafeSetImage(Properties.Resources.nohayinformacion);
                    return;
                }

                await LoadAndDisplayPdfAsync(doc.Direccion);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                SafeSetImage(Properties.Resources.contenido_no_disponible);
            }
        }

        private async Task LoadAndDisplayPdfAsync(string pdfUrl)
        {
            await Task.Run(() =>
            {
                try
                {
                    string fileName = GetFileNameForForm(); // Método específico de cada formulario
                    string pdfPath = Path.Combine(@"C:\Temp\", fileName + ".pdf");
                    string imagePath = Path.Combine(@"C:\Temp\", fileName + ".jpeg");

                    Directory.CreateDirectory(@"C:\Temp\");

                    // Eliminar archivos temporales anteriores
                    if (File.Exists(pdfPath))
                        File.Delete(pdfPath);
                    if (File.Exists(imagePath))
                        File.Delete(imagePath);

                    ConvertirPDF(pdfUrl, fileName);

                    if (!File.Exists(pdfPath))
                    {
                        throw new Exception("No se pudo crear el archivo PDF");
                    }

                    Pdf2ImageConversion(fileName, pdfPath);

                    if (!File.Exists(imagePath))
                    {
                        throw new Exception("No se pudo crear la imagen");
                    }

                    this.Invoke(new Action(() =>
                    {
                        try
                        {
                            using (var img = System.Drawing.Image.FromFile(imagePath))
                            {
                                SafeSetImage(new Bitmap(img));
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error al cargar imagen: {ex.Message}");
                            SafeSetImage(Properties.Resources.contenido_no_disponible);
                        }
                    }));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error en LoadAndDisplayPdfAsync: {ex.Message}");
                    this.Invoke(new Action(() =>
                    {
                        SafeSetImage(Properties.Resources.contenido_no_disponible);
                    }));
                }
            });
        }

        // Método helper para obtener el nombre del archivo según el formulario
        private string GetFileNameForForm()
        {
            if (this is NormaEmpaque)
                return "HT-ING-" + Recurso;
            if (this is InstOperacion)
                return "II-CAL-" + Recurso;
            if (this is Defecto)
                return "HP-ING-" + Recurso;
            if (this is Alerta)
                return "IAC-" + Recurso;

            return "Documento-" + Recurso;
        }

        private void SafeSetImage(System.Drawing.Image newImage)
        {
            if (pctAlerta.InvokeRequired)
            {
                pctAlerta.Invoke(new Action<System.Drawing.Image>(SafeSetImage), newImage);
                return;
            }

            lock (imageLock)
            {
                try
                {
                    if (pctAlerta.Image != null)
                    {
                        var oldImage = pctAlerta.Image;
                        pctAlerta.Image = null;
                        oldImage.Dispose();
                    }

                    pctAlerta.Image = newImage;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error en SafeSetImage: {ex.Message}");
                    if (newImage != null && newImage != Properties.Resources.cargando)
                        newImage.Dispose();

                    pctAlerta.Image = Properties.Resources.contenido_no_disponible;
                }
            }
        }

        // Métodos de conversión PDF
        private void Pdf2ImageConversion(string FileName, string PdfFolderPath)
        {
            try
            {
                string FileNameWithoutExtension = Path.GetFileNameWithoutExtension(FileName);
                string ImgFolderPath = Path.Combine(@"C:\Temp\", FileNameWithoutExtension + ".jpeg");

                if (File.Exists(ImgFolderPath))
                    File.Delete(ImgFolderPath);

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
            catch (Exception ex)
            {
                Console.WriteLine($"Error en Pdf2ImageConversion: {ex.Message}");

                try
                {
                    string FileNameWithoutExtension = Path.GetFileNameWithoutExtension(FileName);
                    string ImgFolderPath = Path.Combine(@"C:\Temp\", FileNameWithoutExtension + ".jpg");

                    Thread.Sleep(60);

                    if (File.Exists(ImgFolderPath))
                        File.Delete(ImgFolderPath);

                    GhostscriptPngDevice dev = new GhostscriptPngDevice(GhostscriptPngDeviceType.Png16m);
                    dev.GraphicsAlphaBits = GhostscriptImageDeviceAlphaBits.V_4;
                    dev.TextAlphaBits = GhostscriptImageDeviceAlphaBits.V_4;
                    dev.ResolutionXY = new GhostscriptImageDeviceResolution(200, 200);
                    dev.InputFiles.Add(PdfFolderPath);
                    dev.Pdf.FirstPage = 1;
                    dev.Pdf.LastPage = 1;
                    dev.CustomSwitches.Add("-sDEVICE=display");
                    dev.CustomSwitches.Add("-sPAPERSIZE=a4");
                    dev.OutputPath = ImgFolderPath;
                    dev.Process();
                }
                catch
                {
                    throw;
                }
            }
        }

        private void ConvertirPDF(string InputPath, string FileName)
        {
            try
            {
                string FileNameWithoutExtension = Path.GetFileNameWithoutExtension(FileName);
                string OutPath = Path.Combine(@"C:\Temp\", FileNameWithoutExtension + ".pdf");

                PdfReader oReader = new PdfReader(InputPath);

                try
                {
                    iTextSharp.text.Rectangle oSize = oReader.GetPageSizeWithRotation(1);
                    int rotation = oReader.GetPageRotation(1);
                    oSize.Rotation = 0;

                    Document oDocument = new Document(oSize);
                    FileStream oFS = new FileStream(OutPath, FileMode.Create, FileAccess.Write);
                    PdfWriter oWriter = PdfWriter.GetInstance(oDocument, oFS);

                    oDocument.Open();
                    PdfContentByte oPDF = oWriter.DirectContent;
                    PdfReader.unethicalreading = true;

                    iTextSharp.text.Rectangle psize = oReader.GetPageSizeWithRotation(1);
                    PdfImportedPage page = oWriter.GetImportedPage(oReader, 1);

                    if (rotation == 0)
                        oPDF.AddTemplate(page, 1f, 0, 0, 1f, 0, 0);
                    else if (rotation == 90)
                        oPDF.AddTemplate(page, 0, -1f, 1f, 0, 0, psize.Height);
                    else if (rotation == 180)
                        oPDF.AddTemplate(page, -1f, 0, 0, -1f, psize.Width, psize.Height);
                    else if (rotation == 270)
                        oPDF.AddTemplate(page, 0, 1.0F, -1.0F, 0, psize.Width, 0);

                    oDocument.Close();
                    oFS.Close();
                    oWriter.Close();
                }
                finally
                {
                    oReader.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en ConvertirPDF: {ex.Message}");
                MessageBox.Show("Revisa la instrucción de operacion en Masterweb, verifica que el documento no se encuentre en -> OBSOLETOS",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                throw;
            }
        }

        private void pctAlerta_Click(object sender, EventArgs e)
        {
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        
    }
}