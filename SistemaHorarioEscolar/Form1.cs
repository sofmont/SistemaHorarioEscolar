using SistemaHorarioEscolar.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaHorarioEscolar
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnMostrarHorario_Click(object sender, EventArgs e)
        {
            Horario horario = new Horario();

            StringBuilder sb = new StringBuilder();

            sb.AppendLine("      HORARIO ESCOLAR");
            sb.AppendLine();

            for (int i = 0; i < horario.Dias.Length; i++)
            {
                sb.AppendLine("Día: " + horario.Dias[i]);

                for (int j = 0; j < 3; j++)
                {
                    sb.AppendLine(
                        "Hora " + (j + 1) +
                        ": " +
                        horario.Materias[i, j]);
                }

                sb.AppendLine();
            }

            txtResultado.Text = sb.ToString();
        }
    }
}
