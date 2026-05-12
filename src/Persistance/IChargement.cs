using System;
using System.Collections.Generic;
using System.Text;
using BlokusLibrary;

namespace Persistance
{
    public interface IChargement
    {
        public List<GameHistory> ChargementGameHistory();
    }
}
