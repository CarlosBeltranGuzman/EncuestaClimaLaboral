using System.Collections.Generic;

namespace ClinicaSantaMaria.API.DTOs
{
    public class DashboardDto
    {
        // KPIs Principales
        public int TotalEncuestas { get; set; }
        public double PromedioGeneral { get; set; }
        public string AreaMasParticipativa { get; set; }

        // Datos para Gráficas
        public List<DatoGrafica> PromedioPorDepartamento { get; set; }
        public List<DatoGrafica> PromedioPorCategoria { get; set; }

        // Tabla de Comentarios
        public List<ComentarioDto> UltimosComentarios { get; set; }

        // --- FILTRO DE AÑOS (Esta es la clave para que funcione el selector) ---
        public List<int> AniosDisponibles { get; set; }
    }

    public class DatoGrafica
    {
        public string Etiqueta { get; set; }
        public double Valor { get; set; }
    }

    public class ComentarioDto
    {
        public string Fecha { get; set; }
        public string Departamento { get; set; }
        public string Comentario { get; set; }
    }
}