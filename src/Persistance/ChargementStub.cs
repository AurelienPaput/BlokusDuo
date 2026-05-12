using BlokusLibrary;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistance
{
    public class ChargementStub : IChargement
    {
        public List<GameHistory> ChargementGameHistory()
        {
            List<GameHistory> LesGameHistory = new();

            // plateau vide
            Joueur joueur1 = new Joueur(0);
            Joueur joueur2 = new Joueur(1);

            Plateau plateauVide = new Plateau();

            GameHistory historyVide = new GameHistory(DateTime.Now, plateauVide, joueur1, joueur2);

            // plateau avec pièces de départ la 21 le +
            Joueur joueur3 = new Joueur(0);
            Joueur joueur4 = new Joueur(1);

            Plateau plateauPieceDepart = new Plateau();

            plateauPieceDepart.RecevoirPiece(joueur3.inventaire[21], new Position(4, 4));
            plateauPieceDepart.RecevoirPiece(joueur4.inventaire[21], new Position(9, 9));

            GameHistory historyPieceDepart = new GameHistory(DateTime.Now,plateauPieceDepart,joueur3,joueur4);

            // plateau avec toute les pièces posés
            Joueur joueur5 = new Joueur(0);
            Joueur joueur6 = new Joueur(1);
            Plateau plateauRempliEntierement = new Plateau();

            //placement de toute les pieces du joueur 5
            plateauRempliEntierement.RecevoirPiece(joueur5.inventaire[20], new Position(9,8));
            plateauRempliEntierement.RecevoirPiece(joueur5.inventaire[14], new Position(7, 10));
            joueur5.inventaire[18].SeFaireTourner();
            plateauRempliEntierement.RecevoirPiece(joueur5.inventaire[18], new Position(5, 8));
            plateauRempliEntierement.RecevoirPiece(joueur5.inventaire[7], new Position(4, 12));
            plateauRempliEntierement.RecevoirPiece(joueur5.inventaire[21], new Position(2, 10));
            joueur5.inventaire[13].SeFaireTourner();
            joueur5.inventaire[13].SeFaireTourner();
            joueur5.inventaire[13].SeFaireTourner();
            plateauRempliEntierement.RecevoirPiece(joueur5.inventaire[13], new Position(1, 13));
            plateauRempliEntierement.RecevoirPiece(joueur5.inventaire[4], new Position(0,8));
            plateauRempliEntierement.RecevoirPiece(joueur5.inventaire[8], new Position(1,6));
            joueur5.inventaire[11].SeFaireTourner();
            plateauRempliEntierement.RecevoirPiece(joueur5.inventaire[11], new Position(3,3));
            plateauRempliEntierement.RecevoirPiece(joueur5.inventaire[2], new Position(4, 6));
            joueur5.inventaire[17].SeFaireTourner();
            joueur5.inventaire[17].SeFaireTourner();
            plateauRempliEntierement.RecevoirPiece(joueur5.inventaire[17], new Position(7, 4));
            joueur5.inventaire[15].SeFaireTourner();
            joueur5.inventaire[15].RetournerPiece();
            plateauRempliEntierement.RecevoirPiece(joueur5.inventaire[15], new Position(6, 2));
            joueur5.inventaire[12].SeFaireTourner();
            plateauRempliEntierement.RecevoirPiece(joueur5.inventaire[12], new Position(2, 0));
            joueur5.inventaire[5].SeFaireTourner();
            joueur5.inventaire[5].RetournerPiece();
            plateauRempliEntierement.RecevoirPiece(joueur5.inventaire[5], new Position(8, 0));
            joueur5.inventaire[3].SeFaireTourner();
            plateauRempliEntierement.RecevoirPiece(joueur5.inventaire[3], new Position(12, 1));
            joueur5.inventaire[9].RetournerPiece();
            plateauRempliEntierement.RecevoirPiece(joueur5.inventaire[9], new Position(9, 3));
            plateauRempliEntierement.RecevoirPiece(joueur5.inventaire[19], new Position(12, 4));
            plateauRempliEntierement.RecevoirPiece(joueur5.inventaire[1], new Position(12, 6));
            joueur5.inventaire[6].SeFaireTourner();
            joueur5.inventaire[6].SeFaireTourner();
            joueur5.inventaire[6].SeFaireTourner();
            plateauRempliEntierement.RecevoirPiece(joueur5.inventaire[6], new Position(8, 13));
            plateauRempliEntierement.RecevoirPiece(joueur5.inventaire[10], new Position(13, 9));
            joueur5.inventaire[16].SeFaireTourner();
            plateauRempliEntierement.RecevoirPiece(joueur5.inventaire[16], new Position(11, 11));

            //placement de toute les pieces du joueur 6
            joueur6.inventaire[11].SeFaireTourner();
            joueur6.inventaire[11].RetournerPiece();
            plateauRempliEntierement.RecevoirPiece(joueur6.inventaire[11], new Position(4, 3));
            plateauRempliEntierement.RecevoirPiece(joueur6.inventaire[2], new Position(3, 6));
            plateauRempliEntierement.RecevoirPiece(joueur6.inventaire[8], new Position(5, 6));
            joueur6.inventaire[17].SeFaireTourner();
            joueur6.inventaire[17].SeFaireTourner();
            joueur6.inventaire[17].SeFaireTourner();
            plateauRempliEntierement.RecevoirPiece(joueur6.inventaire[17], new Position(0, 4));
            plateauRempliEntierement.RecevoirPiece(joueur6.inventaire[18], new Position(2, 8));
            joueur6.inventaire[14].RetournerPiece();
            plateauRempliEntierement.RecevoirPiece(joueur6.inventaire[14], new Position(13, 10));
            joueur6.inventaire[7].RetournerPiece();
            plateauRempliEntierement.RecevoirPiece(joueur6.inventaire[7], new Position(3, 12));
            plateauRempliEntierement.RecevoirPiece(joueur6.inventaire[21], new Position(5, 10));
            joueur6.inventaire[13].RetournerPiece();
            joueur6.inventaire[13].SeFaireTourner();
            plateauRempliEntierement.RecevoirPiece(joueur6.inventaire[13], new Position(6, 13));
            joueur6.inventaire[3].RetournerPiece();
            plateauRempliEntierement.RecevoirPiece(joueur6.inventaire[3], new Position(7, 8));
            joueur6.inventaire[16].SeFaireTourner();
            joueur6.inventaire[16].RetournerPiece();
            plateauRempliEntierement.RecevoirPiece(joueur6.inventaire[16], new Position(8, 10));
            joueur6.inventaire[12].SeFaireTourner();
            joueur6.inventaire[12].SeFaireTourner();
            joueur6.inventaire[12].SeFaireTourner();
            plateauRempliEntierement.RecevoirPiece(joueur6.inventaire[12], new Position(1, 2));
            joueur6.inventaire[15].RetournerPiece();
            joueur6.inventaire[15].SeFaireTourner();
            plateauRempliEntierement.RecevoirPiece(joueur6.inventaire[15], new Position(4, 0));
            joueur6.inventaire[5].SeFaireTourner();
            plateauRempliEntierement.RecevoirPiece(joueur6.inventaire[5], new Position(9, 1));
            joueur6.inventaire[3].SeFaireTourner();
            plateauRempliEntierement.RecevoirPiece(joueur6.inventaire[3], new Position(12, 0));
            plateauRempliEntierement.RecevoirPiece(joueur6.inventaire[9], new Position(12, 3));
            joueur6.inventaire[19].RetournerPiece();
            plateauRempliEntierement.RecevoirPiece(joueur6.inventaire[19], new Position(9, 4));
            joueur6.inventaire[20].RetournerPiece();
            plateauRempliEntierement.RecevoirPiece(joueur6.inventaire[20], new Position(10, 6));
            plateauRempliEntierement.RecevoirPiece(joueur6.inventaire[10], new Position(12, 9));
            joueur6.inventaire[6].RetournerPiece();
            joueur6.inventaire[6].SeFaireTourner();
            plateauRempliEntierement.RecevoirPiece(joueur6.inventaire[6], new Position(13, 13));
            plateauRempliEntierement.RecevoirPiece(joueur6.inventaire[1], new Position(13, 6));


            GameHistory historyRempliEntierement = new GameHistory(DateTime.Now, plateauRempliEntierement, joueur5, joueur6);

            LesGameHistory.Add(historyVide);
            LesGameHistory.Add(historyPieceDepart);
            LesGameHistory.Add(historyRempliEntierement);

            return LesGameHistory;
        }


    }
}
