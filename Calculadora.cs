using System;

namespace Proyecto2
{
    public class Calculadora
    {
        public int Suma(int Num1, int Num2)
        {
            return Num1 + Num2;
        }

        public int Resta(int Num1, int Num2)
        {
            return Num1 - Num2;
        }

        public int Multiplicacion(int Num1, int Num2)
        {
            return Num1 * Num2;
        }

        public double Division(int Num1, int Num2)
        {
            if (Num2 == 0)
            {
                throw new DivideByZeroException("No se puede dividir por cero.");
            }
            return (double)Num1 / Num2;
        }

        // Versiones con números decimales para mayor precisión
        public double Suma(double Num1, double Num2)
        {
            return Num1 + Num2;
        }

        public double Resta(double Num1, double Num2)
        {
            return Num1 - Num2;
        }

        public double Multiplicacion(double Num1, double Num2)
        {
            return Num1 * Num2;
        }

        public double Division(double Num1, double Num2)
        {
            if (Num2 == 0)
            {
                throw new DivideByZeroException("No se puede dividir por cero.");
            }
            return Num1 / Num2;
        }
    }
}