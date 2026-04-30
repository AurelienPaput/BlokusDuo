using System;
using System.Collections.Generic;
using System.Text;

namespace BlokusLibrary
{
    public class Humain : Joueur
    {
        /// <summary>
        /// 
        /// </summary>
        private readonly string _pseudonyme;
        public string Pseudonyme
        { get; private init; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="couleur"></param>
        public Humain(string pseudonyme,int couleur)
            : base(couleur)
        {
            this._pseudonyme = pseudonyme;
            Pseudonyme = this._pseudonyme;
        }
    }
}
