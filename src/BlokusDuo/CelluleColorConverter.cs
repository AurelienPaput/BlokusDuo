using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace BlokusDuo
{
    public class CelluleColorConverter :IValueConverter
    {
        public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int val)
            {
                switch (val)
                {
                    case -1:
                        return Colors.Red;
                    case 0:
                        return Colors.DarkGray;
                    case 1:
                        return Colors.Orange;
                    case 2:
                        return Colors.Purple;
                }
            }
            throw new NotImplementedException();    
        }
        public object? ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
