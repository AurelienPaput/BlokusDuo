using System;
using System.Collections.Generic;
using System.Text;
using BlokusLibrary;

namespace Persistance
{
    public interface IChargement
    {
        public List<Plateau> ChargementPlateau();
        public List<Joueur> ChargementJoueur();
    }
}
