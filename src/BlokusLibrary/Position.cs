using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.Serialization;

namespace BlokusLibrary
{
    /// <summary>
    /// Une position avec des coordonnées X et Y.
    /// </summary>
    /// <remarks>
    /// Implémente <see cref="IEquatable{T}"/> pour permettre la comparaison par valeur entre deux positions.
    /// </remarks>
    [DataContract]
    public sealed class Position : IEquatable<Position>
    {
        /// <summary>
        /// Coordonnée X de la <see cref="Position">.
        /// </summary>
        [DataMember]
        public int X { get; set; }

        /// <summary>
        /// Coordonnée Y de la <see cref="Position">.
        /// </summary>
        [DataMember]
        public int Y { get; set; }

        /// <summary>
        /// Constructeur sans paramètre requis par DataContractSerializer.
        /// </summary>
        public Position() { }

        /// <summary>
        /// Initialise une nouvelle instance de <see cref="Position"/> avec les coordonnées données.
        /// </summary>
        public Position(int x, int y)
        {
            X = x;
            Y = y;
        }

        /// <summary>
        /// Met à jour la <see cref="Position"> avec de nouvelles coordonnées X et Y.
        /// </summary>
        public void SetNewPosition(int newX, int newY)
        {
            X = newX;
            Y = newY;
        }

        /// <summary>
        /// Détermine si la <see cref="Position"> actuelle est égale à une autre <see cref="Position"/>.
        /// </summary>
        public bool Equals(Position? other)
            => X == other?.X && Y == other?.Y;

        /// <summary>
        /// Détermine si la <see cref="Position"> actuelle est égale à un objet donné.
        /// </summary>
        public override bool Equals(object? obj)
        {
            if (ReferenceEquals(obj, null)) return false;
            if (ReferenceEquals(obj, this)) return true;
            if (!GetType().Equals(obj?.GetType())) return false;
            return Equals(obj as Position);
        }

        /// <summary>
        /// Retourne un code de hachage pour la <see cref="Position"> actuelle, basé sur ses coordonnées X et Y.
        /// </summary>
        public override int GetHashCode()
            => HashCode.Combine(X, Y);
    }
}