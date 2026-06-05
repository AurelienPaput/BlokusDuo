using System.Runtime.Serialization;
using System.Xml;
using BlokusLibrary;

namespace Persistance
{
    public class Save : ISave
    {
        private readonly string xmlFile = Path.Combine("XML", "history.xml");
        private readonly Chargement chargement = new Chargement();
        private readonly ChargementStub stub = new ChargementStub();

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