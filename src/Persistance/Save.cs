using System.Runtime.Serialization;
using System.Xml;
using BlokusLibrary;

namespace Persistance
{
    /// <summary>
    /// Classe qui s'occupe de la sauvegarde d'une partie dans la persistance.
    /// </summary>
    public class Save : ISave
    {
        private readonly string xmlFile = Path.Combine("XML", "history.xml");
        private readonly Chargement chargement = new Chargement();
        private readonly ChargementStub stub = new ChargementStub();

        /// <summary>
        /// Méthode qui sauvegarde la partie donnée.
        /// </summary>
        /// <param name="sauvegarde"><see cref="GameHistory"/> qui correspond à la partie à sauvegarder.</param>
        public void SaveHistory(GameHistory sauvegarde)
        {
            Directory.CreateDirectory("XML");

            List<GameHistory> historique = chargement.ChargementGameHistory();

            if (historique.Count == 0)
            {
                historique = stub.ChargementGameHistory();
            }

            historique.Add(sauvegarde);

            var serializer = new DataContractSerializer(typeof(List<GameHistory>));
            XmlWriterSettings settings = new XmlWriterSettings() { Indent = true };

            using (TextWriter tw = File.CreateText(xmlFile))
            {
                using (XmlWriter writer = XmlWriter.Create(tw, settings))
                {
                    serializer.WriteObject(writer, historique);
                }
            }
        }
        /// <summary>
        /// Méthode qui supprime une partie donnée de la persistance pour éviter les doublons de parties lors d'une reprise de partie.
        /// </summary>
        /// <param name="sauvegarde"><see cref="GameHistory"/> qui correspond à la partie à supprimer.</param>
        public void DeleteGame(GameHistory partie)
        {
            Directory.CreateDirectory("XML");

            List<GameHistory> historique = chargement.ChargementGameHistory();

            historique.Remove(partie);

            var serializer = new DataContractSerializer(typeof(List<GameHistory>));
            XmlWriterSettings settings = new XmlWriterSettings() { Indent = true };

            using (TextWriter tw = File.CreateText(xmlFile))
            {
                using (XmlWriter writer = XmlWriter.Create(tw, settings))
                {
                    serializer.WriteObject(writer, historique);
                }
            }
        }
    }
}