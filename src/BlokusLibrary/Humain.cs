using System;
using System.Collections.Generic;
using System.Text;

namespace BlokusLibrary
{
    public class Humain : Joueur
    {
        /// <summary>
        /// Pseudonyme du Joueur Humain.
        /// </summary>
        private readonly string _pseudonyme;
        public string Pseudonyme
        { get; private init; }

        public event Action? OnPieceRotation;

        public delegate Piece OnPlayerPlaceHandler();
        public event OnPlayerPlaceHandler? OnPlayerPlace;

        /// <summary>
        /// Constructeur du Joueur Humain.
        /// </summary>
        /// <param name="couleur"></param>
        public Humain(string pseudonyme,int couleur)
            : base(couleur)
        {
            this._pseudonyme = pseudonyme;
            Pseudonyme = this._pseudonyme;
        }

        public Humain(int couleur)
            : base(couleur)
        {
            this._pseudonyme = "John Doe";
            Pseudonyme = this._pseudonyme;
        }

        public override void JouerUnTour(Plateau plat)
        {
            OnPieceRotation?.Invoke();
            Piece? res = OnPlayerPlace?.Invoke();
            if (res != null)
            {
                RetirerPiece(res);
            }
        }
    }
}
