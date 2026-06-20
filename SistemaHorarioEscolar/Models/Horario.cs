using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaHorarioEscolar.Models
{
    public class Horario
    {
        public string[,] Materias =
        {
            {"Matemáticas", "Física", "Inglés"},
            {"Programación", "Base de Datos", "Redes"},
            {"Cálculo", "Física", "Inglés"},
            {"Programación", "Base de Datos", "Redes"},
            {"Ética", "Taller", "Tutoría"}
        };

        public string[] Dias =
        {
            "Lunes",
            "Martes",
            "Miércoles",
            "Jueves",
            "Viernes"
        };
    }
}
