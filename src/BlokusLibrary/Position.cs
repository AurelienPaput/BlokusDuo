using System;
using System.Collections.Generic;
using System.Text;

namespace BlokusLibrary
{
    /// <summary>
    /// A position with X and Y coordinates.
    /// </summary>
    public class Position
    {
        /// <summary>
        /// X coordinate of the position.
        /// </summary>
        /// <exception cref="ArgumentException">Thrown if the X coordinate given is negative. </exception>
        /// 

        private int x;
        public int X
        {
            get => x; 
            private set
            {
                if(value < 0)
                {
                    throw new ArgumentException("The X Coordinate can't be negative");
                }
                x = value;
            }
        }
        /// <summary>
        /// Y coordinate of the position.
        /// </summary>
        /// <exception cref="ArgumentException">Thrown if the Y coordinate given is negative.</exception>
        private int y;
        public int Y
        {
            get => y;
            private set
            {
                if (value < 0)
                {
                    throw new ArgumentException("The Y Coordinate can't be negative");
                }
                y = value;
            }
        }
        /// <summary>
        /// Constructor of the Position.
        /// </summary>
        /// <param name="x">X coordinate of the position.</param>
        /// <param name="y">Y coordinate of the position.</param>
        Position(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public void Deplacer(int newX, int newY)
        {
            X = newX; // Aurélien je l'ai rajouter sinon je pouvait pas accèder au setter private 
            Y = newY;
        }


    }
}
