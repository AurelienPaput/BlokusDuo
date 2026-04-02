using System;
using System.Collections.Generic;
using System.Text;

namespace BlokusLibrary
{
    /// <summary>
    /// A player for the game.
    /// </summary>
    internal class Joueur
    {
        public string Pseudo
        {

            get;
            set;
        }

        int Couleur
        {  
            get; set; 
        }

        int Score
        {
            get; set;
        }


        Joueur(string pseudo, int couleur) 
        {
            Pseudo = pseudo;
            Couleur = couleur;
        }

        Joueur(int couleur) 
        {
            Pseudo = "John Doe";
            Couleur = couleur;
        }


    }
}
