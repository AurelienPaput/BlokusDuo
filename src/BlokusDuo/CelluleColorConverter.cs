using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace BlokusDuo
{
    /// <summary>
    /// Permet aux cellules du plateau de Jeu en Xaml de changer de couleur.
    /// </summary>
    public class CelluleColorConverter :IValueConverter
    {
        /// <summary>
        /// Converti un int en couleur pour le plateau.
        /// </summary>
        /// <param name="value">Valeur qui sera utilisée pour choisir la couleur.</param>
        /// <returns>La couleur qui sera prise par la case.</returns>
        /// <exception cref="NotImplementedException"></exception>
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
