using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.Serialization;

namespace BlokusLibrary
{
    /// <summary>
    /// Structure qui retient les informations importantes d'une partie.
    /// </summary>
    [DataContract(Name = "gameHistory")]
    public struct GameHistory
    {
        /// <summary>
        /// Durée d'une partie de BlokusDUO.
        /// </summary>
        [DataMember(Name = "Duree", Order = 0)]
        public TimeSpan Duree {  get; private init; }

        /// <summary>
        /// État final du <see cref="Plateau"/> à la fin de la partie.
        /// </summary>
        [DataMember(Name = "joueur1", Order = 1)]
        public Plateau plateau { get; private init; }

        /// <summary>
        /// Un des deux <see cref="Joueur"/> de la partie enregistrée.
        /// </summary>
        [DataMember(Name = "joueur2", Order = 2)]
        public Joueur Joueur1 { get; private init; }

        /// <summary>
        /// Un des deux <see cref="Joueur"/> de la partie enregistrée.
        /// </summary>
        [DataMember(Name = "plateau", Order = 3)]
        public Joueur Joueur2 { get; private init; }

        /// <summary>
        /// Constructeur d'un historique de partie.
        /// </summary>
        /// <param name="duree">Durée finale de la partie.</param>
        /// <param name="plateau">État final du plateau lors de la partie.</param>
        /// <param name="joueur1">Un des deux <see cref="Joueur"/> de la partie enregistrée.</param>
        /// <param name="joueur2">Un des deux <see cref="Joueur"/> de la partie enregistrée.</param>
        public GameHistory(TimeSpan duree, Plateau plateau, Joueur joueur1, Joueur joueur2)
        {

            Duree= duree;
            this.plateau = plateau;
            Joueur1 = joueur1;
            Joueur2 = joueur2;
        }
    }
}
