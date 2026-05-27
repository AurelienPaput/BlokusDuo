using BlokusLibrary;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace BlokusDuo
{
    public class ImageInButtonConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Piece piece)
            {
                string couleur = piece.Couleur == 1 ? "orange" : "violet";
                return $"piece{piece.Id}{couleur}.png";
            }
            return null;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
