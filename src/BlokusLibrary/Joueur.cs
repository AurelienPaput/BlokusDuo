using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Text;

namespace BlokusLibrary
{
    /// <summary>
    /// Un Joueur du jeu.
    /// </summary>
    [DataContract]
    [KnownType(typeof(Humain))]
    [KnownType(typeof(Bot))]
    public class Joueur : INotifyPropertyChanged
    {
        [DataMember]
        private int _couleur;

        /// <summary>
        /// La valeur (en entier) pour différencier la couleur d'un Joueur A et un Joueur B.
        /// </summary>
        public int Couleur
        {
            get => _couleur;
            set
            {
                if (value != 1 && value != 2)
                    throw new ArgumentException("La valeur pour la couleur ne peut être que 1 ou 2");
                _couleur = value;
            }
        }

        [DataMember]
        private int _score;

        /// <summary>
        /// Le score actuel du Joueur.
        /// </summary>
        public int Score
        {
            get => _score;
            set
            {
                _score = value;
                OnPropertyChanged("Score");
            }
        }

        /// <summary>
        /// L'inventaire de pièces du Joueur.
        /// </summary>
        public ReadOnlyCollection<Piece> Inventaire { get; private set; }

        [DataMember]
        protected List<Piece> inventaire;

        [DataMember]
        private Piece _dernierePiecePosee;

        /// <summary>
        /// La dernière pièce posée par le Joueur.
        /// </summary>
        public Piece DernierePiecePosee
        {
            get => _dernierePiecePosee;
            set => _dernierePiecePosee = value;
        }

        /// <summary>
        /// Constructeur sans paramètre requis par DataContractSerializer.
        /// </summary>
        public Joueur()
        {
            inventaire = new List<Piece>();
            Inventaire = new ReadOnlyCollection<Piece>(inventaire);
            Position po1 = new Position(0, 0);
            _dernierePiecePosee = new Piece(new List<Position> { po1 }, -1, 1);
        }

        /// <summary>
        /// Constructeur de Joueur.
        /// </summary>
        public Joueur(int couleur)
        {
            this.Couleur = couleur;
            this._score = -89;

            Piece p1 = new Piece([new Position(0, 0)], 1, couleur);
            Piece p2 = new Piece([new Position(0, 0), new Position(0, -1)], 2, couleur);
            Piece p3 = new Piece([new Position(0, -1), new Position(0, 0), new Position(0, 1)], 3, couleur);
            Piece p4 = new Piece([new Position(0, 0), new Position(0, -1), new Position(1, 0)], 4, couleur);
            Piece p5 = new Piece([new Position(0, 0), new Position(0, -1), new Position(0, 1), new Position(0, -2)], 5, couleur);
            Piece p6 = new Piece([new Position(0, 0), new Position(0, -1), new Position(-1, 0), new Position(0, -2)], 6, couleur);
            Piece p7 = new Piece([new Position(0, 0), new Position(0, 1), new Position(1, 0), new Position(0, -1)], 7, couleur);
            Piece p8 = new Piece([new Position(0, 0), new Position(0, -1), new Position(1, 0), new Position(1, -1)], 8, couleur);
            Piece p9 = new Piece([new Position(0, 0), new Position(-1, -1), new Position(1, 0), new Position(0, -1)], 9, couleur);
            Piece p10 = new Piece([new Position(0, 0), new Position(0, 1), new Position(0, 2), new Position(0, -1), new Position(0, -2)], 10, couleur);
            Piece p11 = new Piece([new Position(0, 0), new Position(-1, 0), new Position(0, -1), new Position(0, -2), new Position(0, -3)], 11, couleur);
            Piece p12 = new Piece([new Position(0, 0), new Position(0, -1), new Position(-1, 0), new Position(-1, 1), new Position(0, -2)], 12, couleur);
            Piece p13 = new Piece([new Position(0, 0), new Position(-1, 0), new Position(-1, 1), new Position(0, 1), new Position(0, -1)], 13, couleur);
            Piece p14 = new Piece([new Position(0, 0), new Position(0, -1), new Position(-1, -1), new Position(0, 1), new Position(-1, 1)], 14, couleur);
            Piece p15 = new Piece([new Position(0, 0), new Position(0, -1), new Position(0, 2), new Position(1, 0), new Position(0, 1)], 15, couleur);
            Piece p16 = new Piece([new Position(0, 0), new Position(-1, 0), new Position(1, 0), new Position(0, -1), new Position(0, -2)], 16, couleur);
            Piece p17 = new Piece([new Position(0, 0), new Position(0, -1), new Position(0, -2), new Position(1, 0), new Position(2, 0)], 17, couleur);
            Piece p18 = new Piece([new Position(0, 0), new Position(0, -1), new Position(-1, -1), new Position(1, 0), new Position(1, 1)], 18, couleur);
            Piece p19 = new Piece([new Position(0, 0), new Position(1, 0), new Position(-1, -1), new Position(-1, 0), new Position(1, 1)], 19, couleur);
            Piece p20 = new Piece([new Position(0, 0), new Position(1, 0), new Position(0, 1), new Position(-1, 0), new Position(-1, -1)], 20, couleur);
            Piece p21 = new Piece([new Position(0, 0), new Position(1, 0), new Position(0, -1), new Position(-1, 0), new Position(0, 1)], 21, couleur);

            this.inventaire = new List<Piece>([p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p11, p12, p13, p14, p15, p16, p17, p18, p19, p20, p21]);
            Inventaire = new ReadOnlyCollection<Piece>(this.inventaire);

            Position po1 = new Position(0, 0);
            _dernierePiecePosee = new Piece([po1], -1, couleur);
        }

        /// <summary>
        /// Appelé après la désérialisation pour reconstituer Inventaire.
        /// </summary>
        [OnDeserialized]
        private void OnDeserialized(StreamingContext context)
        {
            Inventaire = new ReadOnlyCollection<Piece>(inventaire);
        }

        /// <summary>
        /// Notifie les vues Xaml lorsque le <see cref="Joueur"/> à été modifié
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string propertyName = "")
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        /// <summary>
        /// Méthode pour rechercher la position d'une pièce dans l'inventaire du Joueur.
        /// </summary>
        public int RechercherPiece(int id)
        {
            for (int i = 0; i < inventaire.Count; i++)
                if (inventaire[i].Id == id) return i;
            return -1;
        }

        /// <summary>
        /// Une méthode pour retirer une pièce de l'inventaire.
        /// </summary>
        public bool RetirerPiece(Piece p)
        {
            if (Inventaire.Contains(p))
            {
                _dernierePiecePosee = p;
                ModifierScore(p);
                inventaire.Remove(p);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Méthode qui vérifie si l'inventaire de pièces du Joueur est vide ou non.
        /// </summary>
        public bool InventaireVide()
            => inventaire.Count == 0;

        /// <summary>
        /// Méthode qui ajoute au Score du Joueur le score correspondant de la pièce.
        /// </summary>
        public void ModifierScore(Piece p)
            => Score += p.LesCellules.Count;

        /// <summary>
        /// Méthode pour ajouter un bonus en toute fin de partie.
        /// </summary>
        public void AjouterBonus()
        {
            if (DernierePiecePosee.Id == -1) return;
            if (!InventaireVide()) return;
            if (InventaireVide() && DernierePiecePosee.Id != 1) Score += 15;
            if (InventaireVide() && DernierePiecePosee.Id == 1) Score += 20;
        }

        /// <summary>
        /// Surcharge du ToString.
        /// </summary>
        /// <returns>Le mot "Joueur" en string.</returns>
        public override string ToString() => "Joueur";
    }
}