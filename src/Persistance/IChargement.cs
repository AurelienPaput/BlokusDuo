using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using BlokusLibrary;

namespace Persistance
{
    /// <summary>
    /// Interface pour la gestion du Chargement des parties de la persistance.
    /// </summary>
    public interface IChargement
    {
        /// <summary>
        /// Permet le Chargement d'un historique de Partie.
        /// </summary>
        /// <returns>Une liste de <see cref="GameHistory"/>. </returns>
        public List<GameHistory> ChargementGameHistory();
    }
}
