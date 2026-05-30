using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using BlokusLibrary;

namespace Persistance
{
    public interface IChargement
    {
        public List<GameHistory> ChargementGameHistory();
    }
}
