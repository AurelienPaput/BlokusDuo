using System;
using System.Collections.Generic;
using System.Text;

namespace BlokusLibrary
{
    /// <summary>
    /// A cell for the grid of the game.
    /// </summary>
    public class Cellule
    {
        public Position PositionCellule { get; }

        public Cellule(Position positionCellule)
        {
            PositionCellule = positionCellule;
        }
    }
}
