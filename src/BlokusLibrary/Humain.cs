        using System;
using System.Collections.Generic;
using System.Text;

namespace BlokusLibrary
{
    /// <summary>
    /// <see cref="Joueur"/> qu'un utilisateur controle pour le jeu.
    /// </summary>
    public class Humain : Joueur
    {
        /// <summary>
        /// Pseudonyme du Joueur Humain.
        /// </summary>
        private readonly string _pseudonyme;
        public string Pseudonyme
        { get; private init; }

        /// <summary>
        /// Constructeur du joueur <see cref="Humain"/>.
        /// </summary>
        /// <param name="pseudonyme">Pseudonyme du joueur.</param>
        /// <param name="couleur">Valeur entière qui definit la couleur du joueur.</param>
        public Humain(string pseudonyme,int couleur)
            : base(couleur)
        {
            this._pseudonyme = pseudonyme;
            Pseudonyme = this._pseudonyme;
        }

        /// <summary>
        /// Constructeur du joueur <see cref="Humain"/>. (qui ne nécéssite pas de pseudo)
        /// </summary>
        /// <param name="couleur">Valeur entière qui definit la couleur du joueur.</param>
        public Humain(int couleur)
            : base(couleur)
        {
            this._pseudonyme = "John Doe";
            Pseudonyme = this._pseudonyme;
        }

        public override string ToString()
        {
            return Pseudonyme;
        }
    }
}