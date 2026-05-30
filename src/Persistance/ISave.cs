using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.Serialization;
using BlokusLibrary;

namespace Persistance
{
    public interface ISave
    {
        public void SaveHistory(GameHistory sauvegarde);
    }
}