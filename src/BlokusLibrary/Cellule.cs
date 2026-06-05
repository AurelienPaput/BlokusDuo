using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

namespace BlokusLibrary
{
    /// <summary>
    /// Une cellule qui compose le plateau de jeu en Xaml.
    /// </summary>
    public class Cellule:INotifyPropertyChanged
    {
        /// <summary>
        /// Emplacement sur une ligne d'une <see cref="Cellule"/>.
        /// </summary>
        public int Row { get; set; }

        /// <summary>
        /// Emplacement sur une colonne d'une <see cref="Cellule"/>.
        /// </summary>
        public int Column { get; set; }

        private int _value;
        /// <summary>
        /// Valeur contenue dans la <see cref="Cellule">.
        /// </summary>
        public int Value
        {
            get => _value;
            set
            {
                _value = value;
                OnPropertyChanged("Value");
            }
        }

        /// <summary>
        /// Notifie les vues Xaml lorsque la <see cref="Cellule"/> à été modifié.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string propertyName = "")
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}


