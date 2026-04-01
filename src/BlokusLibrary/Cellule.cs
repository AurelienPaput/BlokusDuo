using System;
using System.Collections.Generic;
using System.Text;

namespace BlokusLibrary
{
    /// <summary>
    /// A cell for the grid of the game.
    /// </summary>
    internal class Cellule
    {
        Position positions;

        Cellule(Position positions)
        {
            this.positions = positions;
        }
    }
}
