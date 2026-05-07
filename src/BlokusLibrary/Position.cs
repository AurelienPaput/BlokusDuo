using System;
using System.Collections.Generic;
using System.Text;

namespace BlokusLibrary
{
    /// <summary>
    /// Une position avec des coordonées X (Longueur) et Y(Hauteur).
    /// </summary>
    public class Position : IEquatable<Position>
    {
        private int x;

        /// <summary>
        /// La coordonnée X (Longueur) de la position.
        /// </summary>
        public int X { get; private set; }
        
        private int y;
        /// <summary>
        /// La coordonée Y (Hauteur) de la position.
        /// </summary>
        public int Y { get => y; private set; }

        /// <summary>
        /// Constructeur de la position.
        /// </summary>
        /// <param name="x">Coordonée X de la position.</param>
        /// <param name="y">Coordonée Y de la position.</param>
        public Position(int x, int y)
        {
            X = x;
            Y = y;
        }

        /// <summary>
        /// Méthode pour déplacer la position X et Y de la pièce.
        /// </summary>
        /// <param name="newX"> Nouvelle position X.</param>
        /// <param name="newY"> Nouvelle position Y.</param>
        public void Deplacer(int newX, int newY)
        {
            X = newX;
            Y = newY;
        }

        public bool Equals(Position? other)
        {
            return X == other?.X && Y == other?.Y;
        }

        public override bool Equals(object? obj)
        {
            if (ReferenceEquals(obj, null)) return false;
            if (ReferenceEquals(obj, this)) return true;
            if (!GetType().Equals(obj?.GetType())) return false;
            return Equals(obj as Position);
        }
        public override int GetHashCode()
            => HashCode.Combine(X, Y);
    }
}
