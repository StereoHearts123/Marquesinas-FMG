using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace Marquesina
{
    // Clase para los datos del evento
    public class ModeloCambiadoEventArgs : EventArgs
    {
        public string NumeroParte { get; set; }
        public string TipoDocumento { get; set; }
        public string Recurso { get; set; }
        public int ID_Subresource { get; set; }

        public ModeloCambiadoEventArgs(string numeroParte, string tipoDocumento, string recurso, int idSubresource)
        {
            NumeroParte = numeroParte;
            TipoDocumento = tipoDocumento;
            Recurso = recurso;
            ID_Subresource = idSubresource;
        }
    }

    // Clase estática para eventos globales
    public static class EventosGlobales
    {
        // Evento estático que cualquier forma puede disparar y escuchar
        public static event EventHandler<ModeloCambiadoEventArgs> ModeloCambiado;

        // Método para disparar el evento
        public static void OnModeloCambiado(string numeroParte, string tipoDocumento, string recurso, int idSubresource)
        {
            ModeloCambiado?.Invoke(null, new ModeloCambiadoEventArgs(numeroParte, tipoDocumento, recurso, idSubresource));
        }
    }
}