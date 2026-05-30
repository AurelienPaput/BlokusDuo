using System.Runtime.Serialization;
using System.Xml;
using BlokusLibrary;

namespace Persistance
{
    public class Save : ISave
    {
        private readonly string xmlFile = Path.Combine("XML", "history.xml");
        private readonly Chargement chargement = new Chargement();

        public void SaveHistory(GameHistory sauvegarde)
        {
            List<GameHistory> historique = chargement.ChargementGameHistory();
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
    }
}