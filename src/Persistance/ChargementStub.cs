using BlokusLibrary;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistance
{
    /// <summary>
    /// Classe qui permet le chargement d'un Stub.
    /// </summary>
    public class ChargementStub : IChargement
    {
        /// <summary>
        /// Charge le Stub du programe.
        /// </summary>
        /// <returns>Une liste de <see cref="GameHistory"/>. </returns>
        public List<GameHistory> ChargementGameHistory()
        {
            List<GameHistory> LesGameHistory = new();

            // plateau vide
            Joueur joueur1 = new Humain(1);
            Joueur joueur2 = new Humain(2);

            Plateau plateauVide = new Plateau();

            GameHistory historyVide = new GameHistory(new TimeSpan(0, 1, 45), plateauVide, joueur1, joueur2);

            // plateau avec pièces de départ la 21 le +
            Joueur joueur3 = new Humain(1);
            Joueur joueur4 = new Humain(2);
            Plateau plateauPieceDepart = new Plateau();

            plateauPieceDepart.PlacementPiece(joueur3.Inventaire[19], new Position(9, 8));
            joueur3.RetirerPiece(joueur3.Inventaire[19]);
            plateauPieceDepart.PlacementPiece(joueur4.Inventaire[13], new Position(4, 4));
            joueur4.RetirerPiece(joueur4.Inventaire[13]);

            GameHistory historyPieceDepart = new GameHistory(new TimeSpan(0, 10, 35), plateauPieceDepart,joueur3,joueur4);

            // plateau avec toute les pièces posés
            Joueur joueur5 = new Humain(1);
            Joueur joueur6 = new Humain(2);
            Plateau plateauRempliEntierement = new Plateau();

            //placement de toute les pieces du joueur 5
            
            plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[19], new Position(9, 8));
            plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[13], new Position(7, 10));
            joueur5.Inventaire[17].SeFaireTourner();
            plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[17], new Position(5, 8));
            plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[6], new Position(4, 12));
            plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[20], new Position(2, 10));
            joueur5.Inventaire[12].SeFaireTourner();
            joueur5.Inventaire[12].SeFaireTourner();
            joueur5.Inventaire[12].SeFaireTourner();
            plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[12], new Position(1, 13));
            plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[3], new Position(0, 8));
            plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[7], new Position(1, 6));
            joueur5.Inventaire[10].SeFaireTourner();
            plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[10], new Position(3, 3));
            plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[1], new Position(4, 6));
            joueur5.Inventaire[16].SeFaireTourner();
            joueur5.Inventaire[16].SeFaireTourner();
            plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[16], new Position(7, 4));
            joueur5.Inventaire[14].SeFaireTourner();
            joueur5.Inventaire[14].RetournerPiece();
            plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[14], new Position(6, 2));
            joueur5.Inventaire[11].SeFaireTourner();
            plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[11], new Position(2, 0));
            joueur5.Inventaire[4].SeFaireTourner();
            joueur5.Inventaire[4].RetournerPiece();
            plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[4], new Position(8, 0));
            joueur5.Inventaire[2].SeFaireTourner();
            plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[2], new Position(12, 1));
            joueur5.Inventaire[8].RetournerPiece();
            plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[8], new Position(9, 3));
            plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[18], new Position(12, 4));
            plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[0], new Position(12, 6));
            joueur5.Inventaire[5].SeFaireTourner();
            joueur5.Inventaire[5].SeFaireTourner();
            joueur5.Inventaire[5].SeFaireTourner();
            plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[5], new Position(8, 13));
            plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[9], new Position(13, 9));
            joueur5.Inventaire[15].SeFaireTourner();
            plateauRempliEntierement.PlacementPiece(joueur5.Inventaire[15], new Position(11, 11));
            
            List<Piece> j5vidange = new List<Piece>();
            foreach(Piece p in joueur5.Inventaire)
            {
                j5vidange.Add(p);
            }

            joueur5.RetirerPiece(j5vidange[19]);
            joueur5.RetirerPiece(j5vidange[13]);
            joueur5.RetirerPiece(j5vidange[17]);
            joueur5.RetirerPiece(j5vidange[6]);
            joueur5.RetirerPiece(j5vidange[20]);
            joueur5.RetirerPiece(j5vidange[12]);
            joueur5.RetirerPiece(j5vidange[3]);
            joueur5.RetirerPiece(j5vidange[7]);
            joueur5.RetirerPiece(j5vidange[10]);
            joueur5.RetirerPiece(j5vidange[1]);
            joueur5.RetirerPiece(j5vidange[16]);
            joueur5.RetirerPiece(j5vidange[11]);
            joueur5.RetirerPiece(j5vidange[14]);
            joueur5.RetirerPiece(j5vidange[4]);
            joueur5.RetirerPiece(j5vidange[2]);
            joueur5.RetirerPiece(j5vidange[8]);
            joueur5.RetirerPiece(j5vidange[18]);
            joueur5.RetirerPiece(j5vidange[0]);
            joueur5.RetirerPiece(j5vidange[5]);
            joueur5.RetirerPiece(j5vidange[9]);
            joueur5.RetirerPiece(j5vidange[15]);
            joueur5.AjouterBonus();

            //placement de toute les pieces du joueur 6
            joueur6.Inventaire[10].SeFaireTourner();
            joueur6.Inventaire[10].RetournerPiece();
            plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[10], new Position(4, 3));
            plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[1], new Position(3, 6));
            plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[7], new Position(5, 6));
            joueur6.Inventaire[16].SeFaireTourner();
            joueur6.Inventaire[16].SeFaireTourner();
            joueur6.Inventaire[16].SeFaireTourner();
            plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[16], new Position(0, 4));
            plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[17], new Position(2, 8));
            joueur6.Inventaire[13].RetournerPiece();
            plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[13], new Position(0, 10));
            joueur6.Inventaire[6].RetournerPiece();
            plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[6], new Position(3, 12));
            plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[20], new Position(5, 10));
            joueur6.Inventaire[12].RetournerPiece();
            joueur6.Inventaire[12].SeFaireTourner();
            plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[12], new Position(6, 13));
            joueur6.Inventaire[3].RetournerPiece();
            plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[3], new Position(7, 8));
            joueur6.Inventaire[15].SeFaireTourner();
            joueur6.Inventaire[15].RetournerPiece();
            plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[15], new Position(8, 10));
            joueur6.Inventaire[11].SeFaireTourner();
            joueur6.Inventaire[11].SeFaireTourner();
            joueur6.Inventaire[11].SeFaireTourner();
            plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[11], new Position(1, 2));
            joueur6.Inventaire[14].RetournerPiece();
            joueur6.Inventaire[14].SeFaireTourner();
            plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[14], new Position(4, 0));
            joueur6.Inventaire[4].SeFaireTourner();
            plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[4], new Position(9, 1));
            joueur6.Inventaire[2].SeFaireTourner();
            plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[2], new Position(12, 0));
            plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[8], new Position(12, 3));
            joueur6.Inventaire[18].RetournerPiece();
            plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[18], new Position(9, 4));
            joueur6.Inventaire[19].RetournerPiece();
            plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[19], new Position(10, 6));
            plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[9], new Position(12, 9));
            joueur6.Inventaire[5].RetournerPiece();
            joueur6.Inventaire[5].SeFaireTourner();
            plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[5], new Position(13, 13));
            plateauRempliEntierement.PlacementPiece(joueur6.Inventaire[0], new Position(13, 6));

            List<Piece> j6vidange = new List<Piece>();
            foreach (Piece p in joueur6.Inventaire)
            {
                j6vidange.Add(p);
            }
            joueur6.RetirerPiece(j6vidange[10]);
            joueur6.RetirerPiece(j6vidange[1]);
            joueur6.RetirerPiece(j6vidange[7]);
            joueur6.RetirerPiece(j6vidange[16]);
            joueur6.RetirerPiece(j6vidange[17]);
            joueur6.RetirerPiece(j6vidange[13]);
            joueur6.RetirerPiece(j6vidange[6]);
            joueur6.RetirerPiece(j6vidange[20]);
            joueur6.RetirerPiece(j6vidange[12]);
            joueur6.RetirerPiece(j6vidange[3]);
            joueur6.RetirerPiece(j6vidange[15]);
            joueur6.RetirerPiece(j6vidange[11]);
            joueur6.RetirerPiece(j6vidange[14]);
            joueur6.RetirerPiece(j6vidange[4]);
            joueur6.RetirerPiece(j6vidange[2]);
            joueur6.RetirerPiece(j6vidange[8]);
            joueur6.RetirerPiece(j6vidange[18]);
            joueur6.RetirerPiece(j6vidange[19]);
            joueur6.RetirerPiece(j6vidange[9]);
            joueur6.RetirerPiece(j6vidange[5]);
            joueur6.RetirerPiece(j6vidange[0]);
            joueur6.AjouterBonus();


            GameHistory historyRempliEntierement = new GameHistory(new TimeSpan(0, 45, 10), plateauRempliEntierement, joueur5, joueur6);

            LesGameHistory.Add(historyVide);
            LesGameHistory.Add(historyPieceDepart);
            LesGameHistory.Add(historyRempliEntierement);

            return LesGameHistory;
        }
    }
}
