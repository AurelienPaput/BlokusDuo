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
    public struct GameHistory : IEquatable<GameHistory>
    {
        /// <summary>
        /// Durée d'une partie de BlokusDUO.
        /// </summary>
        [DataMember(Name = "Duree", Order = 0)]
        public TimeSpan Duree { get; private init; }

        /// <summary>
        /// État final du <see cref="Plateau"/> à la fin de la partie, stocké sous forme de liste pour la sérialisation.
        /// </summary>
        [DataMember(Name = "plateau", Order = 1)]
        public List<List<int>> PlateauData { get; private init; }

        /// <summary>
        /// Un des deux <see cref="Joueur"/> de la partie enregistrée.
        /// </summary>
        [DataMember(Name = "joueur1", Order = 2)]
        public Joueur Joueur1 { get; private init; }

        /// <summary>
        /// Un des deux <see cref="Joueur"/> de la partie enregistrée.
        /// </summary>
        [DataMember(Name = "joueur2", Order = 3)]
        public Joueur Joueur2 { get; private init; }

        /// <summary>
        /// Propriété permettant d'accéder au <see cref="Plateau"/> reconstitué depuis les données sérialisées.
        /// </summary>
        [IgnoreDataMember]
        public Plateau plateau => ConvertirEnPlateau(PlateauData);

        /// <summary>
        /// Constructeur d'un historique de partie.
        /// </summary>
        /// <param name="duree">Durée finale de la partie.</param>
        /// <param name="plateau">État final du plateau lors de la partie.</param>
        /// <param name="joueur1">Un des deux <see cref="Joueur"/> de la partie enregistrée.</param>
        /// <param name="joueur2">Un des deux <see cref="Joueur"/> de la partie enregistrée.</param>
        public GameHistory(TimeSpan duree, Plateau plateau, Joueur joueur1, Joueur joueur2)
        {
            Duree = duree;
            Joueur1 = joueur1;
            Joueur2 = joueur2;

            // Convertir int[,] en List<List<int>> pour la sérialisation
            PlateauData = new List<List<int>>();
            for (int i = 0; i < 14; i++)
            {
                var ligne = new List<int>();
                for (int j = 0; j < 14; j++)
                    ligne.Add(plateau.plateau[i, j]);
                PlateauData.Add(ligne);
            }
        }

        /// <summary>
        /// Convertit les données sérialisées en un objet <see cref="Plateau"/>.
        /// </summary>
        /// <param name="data">Les données du plateau sous forme de liste de listes.</param>
        /// <returns>Un <see cref="Plateau"/> reconstitué depuis les données.</returns>
        private static Plateau ConvertirEnPlateau(List<List<int>> data)
        {
            var p = new Plateau();
            for (int i = 0; i < 14; i++)
                for (int j = 0; j < 14; j++)
                    p.plateau[i, j] = data[i][j];
            p.SyncCells(p);
            return p;
        }

        public bool Equals(GameHistory other)
        {
            return Duree.Equals(other.Duree) 
                    && PlateauData.Count == other.PlateauData.Count
                    && PlateauData.Zip(other.PlateauData, (row1, row2) => row1.SequenceEqual(row2)).All(x => x); ;
        }

        public override bool Equals(object? obj)
            => obj is GameHistory other && Equals(other);

        public override int GetHashCode()
            => HashCode.Combine(Duree, PlateauData.Count);
    }
}