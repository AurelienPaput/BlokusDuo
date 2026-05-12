using BlokusLibrary;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistance
{
    public class ChargementStub : IChargement
    {
        public List<Plateau> ChargementGameHistory()
        {
            List<Plateau> LesPlateau=new();
            Plateau PlateauVide=new Plateau();
            Plateau PlateauPieceDepart = new Plateau();

            Piece p21O = new Piece([new Position(0, 0), new Position(1, 0), new Position(0, -1), new Position(-1, 0), new Position(0, 1)], 21, 1);
            Piece p21V = new Piece([new Position(0, 0), new Position(1, 0), new Position(0, -1), new Position(-1, 0), new Position(0, 1)], 21, 2);

            PlateauPieceDepart.RecevoirPiece(p21O, new Position(4,4));
            PlateauPieceDepart.RecevoirPiece(p21V, new Position(9, 9));

            LesPlateau.Add(PlateauVide);
            LesPlateau.Add(PlateauPieceDepart);

            return LesPlateau;
        }


    }
}
