using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.Runtime.InteropServices;

// @author Irene Araujo Perez
namespace Marquesina
{
    public partial class Menu : Form
    {
        public Menu(String Recurso, int ID_Subresource)
        {
            InitializeComponent();
            this.Recurso = Recurso;
            this.ID_Subresource = ID_Subresource;
            //this.Side = Side;
            //this.Linea = Linea;
        }
        [DllImport("user32")]
        public static extern long SetWindowPos(IntPtr hwnd, int hWndInsertAfter, int X, int y, int cx, int cy, int wFlagslong);
        const short SWP_NOSIZE = 0x0001;
        const short SWP_NOMOVE = 0x0002;
        const int SWP_NOZORDER = 0x0004;
        const int SWP_SHOWWINDOW = 0x0040;
        [DllImport("user32.dll", EntryPoint = "GetWindowLong")]
        public static extern int GetWindowLong(
            IntPtr hwnd,
            int nIndex);
        const int WS_THICKFRAME = 0x00040000;
        const int GWL_STYLE = -16;
        [DllImport("user32.dll", EntryPoint = "SetWindowLong")]
        public static extern int SetWindowLong(
            IntPtr hwnd,
            int nIndex,
            int dwNewLong);
        String Recurso; String Side; String Linea; int ID_Subresource;
        //Barra de títulos y botones de control
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void btnMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
        //-----------------------------------------------------
        private void btnMostrar_Click(object sender, EventArgs e)
        {
            //EXTRAER EL NUMERO DE PANTALLA CORRESPONDIENTE
            Screen[] screens = Screen.AllScreens;
            //BLOQUE DE CÓDIGO
            //INSTRUCCION DE INSPECCION
            try
            {
                int ScreenIns = Convert.ToInt32(nudInst.Text);
                Rectangle bounds = Screen.AllScreens[ScreenIns].Bounds;
                InstOperacion Op = new InstOperacion(Recurso.ToString(),"", ID_Subresource);
                Op.SetBounds(bounds.X, bounds.Y, bounds.Width, bounds.Height);
                Op.StartPosition = FormStartPosition.Manual;
                Op.Show();
            }
            catch
            {
                MessageBox.Show("MONITOR NO DISPONIBLE EN EL DISPLAY SELECCIONADO", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
           //HOJA DE TRABAJO
            try
            {
                int ScreenNE = Convert.ToInt32(nudNorma.Text);
                NormaEmpaque NE = new NormaEmpaque(Recurso.ToString(), "", ID_Subresource);
                Rectangle boundNE = Screen.AllScreens[ScreenNE].Bounds;
                NE.SetBounds(boundNE.X, boundNE.Y, boundNE.Width, boundNE.Height);
                NE.StartPosition = FormStartPosition.Manual;
                NE.Show();
            }
            catch
            {
                MessageBox.Show("MONITOR NO DISPONIBLE EN EL DISPLAY SELECCIONADO", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
            //HOJA DE PARAMETROS 
            try
            {
                int ScreenDE = Convert.ToInt32(nudDefecto.Text);
                Defecto DE = new Defecto(Recurso.ToString(), "", ID_Subresource);
                Rectangle boundDE = Screen.AllScreens[ScreenDE].Bounds;
                DE.SetBounds(boundDE.X, boundDE.Y, boundDE.Width, boundDE.Height);
                DE.StartPosition = FormStartPosition.Manual;
                DE.Show();
            }
            catch
            {
                MessageBox.Show("MONITOR NO DISPONIBLE EN EL DISPLAY SELECCIONADO", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
            //ALERTA DE CALIDAD
            try
            {
                int ScreenAL = Convert.ToInt32(nudAlerta.Text);
                Alerta AL = new Alerta(Recurso.ToString(), "", ID_Subresource);
                Rectangle boundAL = Screen.AllScreens[ScreenAL].Bounds;
                AL.SetBounds(boundAL.X, boundAL.Y, boundAL.Width, boundAL.Height);
                AL.StartPosition = FormStartPosition.Manual;
                AL.Show();
             }
             catch
             {
                 MessageBox.Show("MONITOR NO DISPONIBLE EN EL DISPLAY SELECCIONADO", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
             }
             this.WindowState = FormWindowState.Minimized;
        }
        private void Menu_Load(object sender, EventArgs e)
        {
            string display = "Número de monitores detectados: " + Screen.AllScreens.Length.ToString();
            MessageBox.Show(display.ToString(), "IMPORTANTE", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
