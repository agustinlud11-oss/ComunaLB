using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace AppComuna.Resources.Converters
{
    public class BoolToLabelConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isNew = value == null;
            return isNew ? $"Nuevo {parameter}" : $"Editar {parameter}";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}