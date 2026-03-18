using Marquesina.DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

// @author Irene Araujo Perez

namespace Marquesina
{
    public partial class FrmInicio : Form
    {
        public FrmInicio()
        {
            InitializeComponent();
        }
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void btnMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            CargarEstacion();
        }
        private void btnAceptarRecurso_Click(object sender, EventArgs e)
        {
            //Se establecen parametros de entrada del formulario Menu 
            /* String Side = null;
             if (chLH.Checked)
             {
                 Side = chLH.Text;
             }
             else if (chRH.Checked)
             {
                 Side = chRH.Text;
             }
             else if (chCombine.Checked)
             {
                 Side = chCombine.Text;
             }
             else
             {
                 Side = "";
                 //MessageBox.Show("Seleccion un valor valido", "Important Note", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
             }*/
            int idSeleccionado = (int)cboRecurso.SelectedValue;
            Menu frMenu = new Menu(cboRecurso.Text, idSeleccionado);
            this.Hide();
            frMenu.ShowDialog();
            this.Close();
        }
       /* private void checkBox1_CheckStateChanged(object sender, EventArgs e)
        {
            if(chkSR.Checked==true)
            {
                lblLinea.Visible = true;
                cboLinea.Visible = true;
                //CargarLinea();
            }
            else
            {
                lblLinea.Visible = false;
                cboLinea.Visible = false;
            }
        }*/
       /* private void CargarLinea()
        { 
            string linea = Convert.ToString(cboRecurso.SelectedValue);
            cboLinea.DisplayMember = "num_parte";
            cboLinea.ValueMember = "estacion";
            cboLinea.DataSource = EstacionDAL.ObtenerLineas(linea);
        }*/
        private void CargarEstacion()
        {
            cboRecurso.DisplayMember = "RESOURCENAME";
            cboRecurso.ValueMember = "SUBRESOURCE";
            cboRecurso.DataSource = EstacionDAL.ObtenerEstaciones();
        }

    }
}
