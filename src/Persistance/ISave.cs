using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.Serialization;
using BlokusLibrary;

namespace Persistance
{
    public interface ISave
    {
        /// <summary>
        /// Permet la sérialisation d'une partie dans la persistance.
        /// </summary>
        /// <param name="sauvegarde"><see cref="GameHistory"/> qui correspond à la partie à sauvegarder.</param>
        public void SaveHistory(GameHistory sauvegarde);
    }
}