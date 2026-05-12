using System;
using System.Collections.Generic;
using System.Text;

namespace BlokusLibrary
{
    /// <summary>
    /// A position with X and Y coordinates.
    /// </summary>
    public class Position : IEquatable<Position>
    {
        /// <summary>
        /// X coordinate of the position.
        /// </summary>
        /// <exception cref="ArgumentException">Thrown if the X coordinate given is negative. </exception>
        /// 

        private int _x;
        public int X 
        {  
            get => _x; 
            set => _x = value;
        }
        /// <summary>
        /// Y coordinate of the position.
        /// </summary>
        private int _y;
        public int Y
        {
            get => _y;
            set => _y = value;
        }
        /// <summary>
        /// Constructor of the Position.
        /// </summary>
        /// <param name="x">X coordinate of the position.</param>
        /// <param name="y">Y coordinate of the position.</param>
        public Position(int x, int y)
        {
            this._x = x;
            this._y = y;
        }

        public void SetNewPosition(int newX, int newY)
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
