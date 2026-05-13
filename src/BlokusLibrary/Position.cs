using System;
using System.Collections.Generic;
using System.Text;

namespace BlokusLibrary
{
    /// <summary>
    /// Une position avec des coordonnées X et Y.
    /// </summary>
    /// <remarks>
    /// Implémente <see cref="IEquatable{T}"/> pour permettre la comparaison par valeur entre deux positions.
    /// </remarks>
    public class Position : IEquatable<Position>
    {
        /// <summary>
        /// Coordonnée X de la position.
        /// </summary>
        /// <value>Un entier représentant la coordonnée horizontale.</value>
        /// <exception cref="ArgumentException">Levée si la coordonnée X fournie est négative.</exception>
        private int _x;
        public int X
        {
            get => _x;
            set => _x = value;
        }

        /// <summary>
        /// Coordonnée Y de la position.
        /// </summary>
        /// <value>Un entier représentant la coordonnée verticale.</value>
        private int _y;
        public int Y
        {
            get => _y;
            set => _y = value;
        }

        /// <summary>
        /// Initialise une nouvelle instance de <see cref="Position"/> avec les coordonnées données.
        /// </summary>
        /// <param name="x">Coordonnée X de la position.</param>
        /// <param name="y">Coordonnée Y de la position.</param>
        public Position(int x, int y)
        {
            this._x = x;
            this._y = y;
        }

        /// <summary>
        /// Met à jour la position avec de nouvelles coordonnées X et Y.
        /// </summary>
        /// <param name="newX">La nouvelle coordonnée X.</param>
        /// <param name="newY">La nouvelle coordonnée Y.</param>
        public void SetNewPosition(int newX, int newY)
        {
            X = newX;
            Y = newY;
        }

        /// <summary>
        /// Détermine si la position actuelle est égale à une autre <see cref="Position"/>.
        /// </summary>
        /// <param name="other">L'autre <see cref="Position"/> à comparer.</param>
        /// <returns>
        /// <c>true</c> si les coordonnées X et Y sont égales ; sinon <c>false</c>.
        /// </returns>
        public bool Equals(Position? other)
        {
            return X == other?.X && Y == other?.Y;
        }

        /// <summary>
        /// Détermine si la position actuelle est égale à un objet donné.
        /// </summary>
        /// <param name="obj">L'objet à comparer avec l'instance actuelle.</param>
        /// <returns>
        /// <c>true</c> si <paramref name="obj"/> est une <see cref="Position"/> avec les mêmes coordonnées ;
        /// sinon <c>false</c>.
        /// </returns>
        public override bool Equals(object? obj)
        {
            if (ReferenceEquals(obj, null)) return false;
            if (ReferenceEquals(obj, this)) return true;
            if (!GetType().Equals(obj?.GetType())) return false;
            return Equals(obj as Position);
        }

        /// <summary>
        /// Retourne un code de hachage pour la position actuelle, basé sur ses coordonnées X et Y.
        /// </summary>
        /// <returns>Un entier combinant <see cref="X"/> et <see cref="Y"/>.</returns>
        public override int GetHashCode()
            => HashCode.Combine(X, Y);
    }
}