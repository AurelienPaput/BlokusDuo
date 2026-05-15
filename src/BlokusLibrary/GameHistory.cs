using System;
using System.Collections.Generic;
using System.Text;

namespace BlokusLibrary
{
    public struct GameHistory
    {
        public TimeSpan Duree {  get; private init; }
        private readonly TimeSpan _duree;

        public Plateau plateau { get; private init; }
        private readonly Plateau _plateau;

        public Joueur Joueur1 { get; private init; }
        private readonly Joueur _joueur1;

        public Joueur Joueur2 { get; private init; }
        private readonly Joueur _joueur2;

        public GameHistory(TimeSpan duree, Plateau plateau, Joueur joueur1, Joueur joueur2)
        {
            _duree = duree;
            _plateau = plateau;
            _joueur1 = joueur1;
            _joueur2 = joueur2;

            Duree=_duree;
            this.plateau = _plateau;
            Joueur1 = _joueur1;
            Joueur2 = _joueur2;
        }
    }
}
