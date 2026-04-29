using System;
using System.Globalization;
using System.Windows.Data;

namespace TSqlFormatter.Extension.Converters
{
    /// <summary>
    /// Convierte un valor de enumeración a booleano para usarlo con RadioButtons.
    /// </summary>
    public class ConversorEnumBooleano : IValueConverter
    {
        public object Convert(object valor, Type tipoDestino, object parametro, CultureInfo cultura)
        {
            if (valor == null || parametro == null) return false;
            return valor.ToString() == parametro.ToString();
        }

        public object ConvertBack(object valor, Type tipoDestino, object parametro, CultureInfo cultura)
        {
            if (valor == null || parametro == null) return Binding.DoNothing;
            if ((bool)valor)
            {
                return Enum.Parse(tipoDestino, parametro.ToString()!);
            }
            return Binding.DoNothing;
        }
    }

    /// <summary>
    /// Invierte un valor booleano.
    /// </summary>
    public class ConversorBooleanInverso : IValueConverter
    {
        public object Convert(object valor, Type tipoDestino, object parametro, CultureInfo cultura)
        {
            if (valor is bool valorBooleano)
            {
                return !valorBooleano;
            }
            return valor;
        }

        public object ConvertBack(object valor, Type tipoDestino, object parametro, CultureInfo cultura)
        {
            if (valor is bool valorBooleano)
            {
                return !valorBooleano;
            }
            return valor;
        }
    }
}
