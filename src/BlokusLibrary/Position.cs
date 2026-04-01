using System;
using System.Collections.Generic;
using System.Text;

namespace BlokusLibrary
{
    /// <summary>
    /// A position with X and Y coordinates.
    /// </summary>
    internal class Position
    {
        /// <summary>
        /// X coordinate of the position.
        /// </summary>
        /// <exception cref="ArgumentException">Thrown if the X coordinate given is negative. </exception>
        public int X
        {
            get => X; 
            private set
            {
                if(value < 0)
                {
                    throw new ArgumentException("The X Coordinate can't be negative");
                }
                X = value;
            }
        }
        /// <summary>
        /// Y coordinate of the position.
        /// </summary>
        /// <exception cref="ArgumentException">Thrown if the Y coordinate given is negative.</exception>
        public int Y
        {
            get => Y;
            private set
            {
                if (value < 0)
                {
                    throw new ArgumentException("The Y Coordinate can't be negative");
                }
                Y = value;
            }
        }
        /// <summary>
        /// Constructor of the Position.
        /// </summary>
        /// <param name="x">X coordinate of the position.</param>
        /// <param name="y">Y coordinate of the position.</param>
        Position(int x, int y)
        {
            X = x;
            Y = y;
        }
        

    }
}
