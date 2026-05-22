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
                string pieceNomage = "piece";
                string couleur;
                string extention = ".png";
                if (piece.Couleur==1)
                {
                    couleur = "orange";
                }
                else
                {
                    couleur = "violet";
                }

                string nomImage= pieceNomage+piece.Id.ToString()+couleur+extention;
                return nomImage;
            }
            throw new NotImplementedException();
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
