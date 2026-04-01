using System;
using System.Collections.Generic;
using System.Text;

namespace BlokusLibrary
{
    internal class Position
    {
        /// <summary>
        /// X coordinate of the position.
        /// </summary>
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
