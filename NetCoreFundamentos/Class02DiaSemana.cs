using System;
using System.Collections.Generic;
using System.Text;

namespace NetCoreFundamentos
{
    internal class Class02DiaSemana
    {
        public static string GetDiaSemana(int dia, int mes, int anyo)
        {
            if (mes == 1)
            {
                mes = 13;
                anyo -= 1;
            }
            else if (mes == 2)
            {
                mes = 14;
                anyo -= 1;
            }
            int op1 = (mes + 1) * 3 / 5;
            int op2 = anyo / 4;
            int op3 = anyo / 100;
            int op4 = anyo / 400;

            // Sumar el día, el doble del mes, el año, el resultado de la op1, el resultado de la op2
            // menos el resultado de la op3, más la op4 + 2
            int op5 = dia + (mes * 2) + anyo + op1 + op2 - op3 + op4 + 2;
            int op6 = op5 / 7;
            int resultado = op5 - (op6 * 7);
            string diaSemana = "";
            if (resultado == 0)
            {
                diaSemana = "Sábado";
            } else if (resultado == 1)
            {
                diaSemana = "Domingo";
            }else if (resultado == 2)
            {
                diaSemana = "Lunes";
            }else if (resultado == 3)
            {
                diaSemana = "Martes";
            }else if (resultado == 4)
            {
                diaSemana = "Miércoles";
            }else if (resultado == 5)
            {
                diaSemana = "Jueves";
            }else if (resultado == 6)
            {
                diaSemana = "Viernes";
            }
            return diaSemana;
        }
    }
}

