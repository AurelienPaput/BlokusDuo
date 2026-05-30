using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using System.Runtime.Serialization;

namespace BlokusLibrary
{
    /// <summary>
    /// Une pièce du jeu BlokusDuo.
    /// </summary>
    [DataContract]
    public class Piece
    {
        /// <summary>
        /// L'identifiant représentant la pièce. (de 1 à 21)
        /// </summary>
        [DataMember]
        public int Id { get; private set; }
        /// <summary>
        /// Couleur de la pièce.
        /// </summary>
        [DataMember]
        public int Couleur
        {
            get => _couleur;
            set
            {
                if (value != 1 && value != 2 && value != -1)
                    throw new ArgumentException("La valeur pour la couleur ne peut être que 1 ou 2");
                _couleur = value;
            }
        }
        private int _couleur;

        /// <summary>
        /// Liste interne des cellules, sérialisable.
        /// </summary>
        [DataMember]
        private List<Position> _cellules { get; set; } = new();

        /// <summary>
        /// Collection de Positions représentant les cellules qui composent une pièce.
        /// </summary>
        public ReadOnlyCollection<Position> LesCellules { get; private set; }

        /// <summary>
        /// Constructeur sans paramètre requis par DataContractSerializer.
        /// </summary>
        public Piece()
        {
            _cellules = new List<Position>();
            LesCellules = new ReadOnlyCollection<Position>(_cellules);
        }

        /// <summary>
        /// Constructeur d'une pièce.
        /// </summary>
        public Piece(List<Position> lesCellules, int id, int couleur)
        {
            Id = id;
            this.Couleur = couleur;
            _cellules = lesCellules;
            LesCellules = new ReadOnlyCollection<Position>(_cellules);
        }

        /// <summary>
        /// Appelé après la désérialisation pour reconstituer LesCellules.
        /// </summary>
        [OnDeserialized]
        private void OnDeserialized(StreamingContext context)
        {
            LesCellules = new ReadOnlyCollection<Position>(_cellules);
        }

        /// <summary>
        /// Méthode qui modifie les valeurs des cellules pour tourner la pièce de 90°.
        /// </summary>
        public void SeFaireTourner()
        {
            foreach (Position UneCellule in LesCellules)
            {
                int ancienX = UneCellule.X;
                int ancienY = UneCellule.Y;
                UneCellule.SetNewPosition(ancienY, -ancienX);
            }
        }

        /// <summary>
        /// Méthode qui modifie les valeurs des cellules pour obtenir l'image mirroir de la pièce.
        /// </summary>
        public void RetournerPiece()
        {
            foreach (Position cellule in LesCellules)
                cellule.SetNewPosition(-cellule.X, cellule.Y);
        }
    }
}