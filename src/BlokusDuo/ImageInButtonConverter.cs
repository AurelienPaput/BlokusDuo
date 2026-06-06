using BlokusLibrary;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace BlokusDuo
{
    /// <summary>
    /// Converti les images dans les boutons de la <see cref="PlayPage"/> pour qu'ils correspondent aux <see cref="Piece"/>s d'un joueur.
    /// </summary>
    public class ImageInButtonConverter : IValueConverter
    {
        /// <summary>
        /// Converti une <see cref="Piece"> en image pour l'affichage.
        /// </summary>
        /// <param name="value">La valeur qui est donnée en entrée pour faire la convertion.</param>
        /// <returns>Un string (ou non) qui corespond à l'image de la <see cref="Piece"/>.</returns>
        public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Piece piece)
            {
                string couleur = piece.Couleur == 1 ? "orange" : "violet";
                return $"piece{piece.Id}{couleur}.png";
            }
            return null;
        }
        public object? ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
