using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace BlokusLibrary
{
    /// <summary>
    /// <see cref="Joueur"/> qu'un utilisateur controle pour le jeu.
    /// </summary>
    [DataContract]
    public class Humain : Joueur
    {
        /// <summary>
        /// Pseudonyme du Joueur Humain.
        /// </summary>
        [DataMember]
        public string Pseudonyme { get; private set; }

        /// <summary>
        /// Constructeur sans paramètre requis par DataContractSerializer.
        /// </summary>
        public Humain() : base() { Pseudonyme = "John Doe"; }

        /// <summary>
        /// Constructeur du joueur <see cref="Humain"/>.
        /// </summary>
        public Humain(string pseudonyme, int couleur) : base(couleur)
        {
            Pseudonyme = pseudonyme;
        }

        /// <summary>
        /// Constructeur du joueur <see cref="Humain"/>.
        /// </summary>
        public Humain(int couleur) : base(couleur)
        {
            Pseudonyme = "John Doe";
        }

        /// <summary>
        /// Surcharge du ToString.
        /// </summary>
        /// <returns> Le <see cref="Pseudonyme"/> du joueur en string.</returns>
        public override string ToString() => Pseudonyme;
    }
}