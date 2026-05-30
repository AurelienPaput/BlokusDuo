using System.Runtime.Serialization;
using System.Xml;
using BlokusLibrary;

namespace Persistance
{
    public class XmlSave : ISave
    {
        private readonly string xmlFile = Path.Combine("XML", "history.xml");

        public void SaveHistory(GameHistory sauvegarde)
        {
            List<GameHistory> historique = LoadHistory();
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

        public List<GameHistory> LoadHistory()
        {
            if (!File.Exists(xmlFile))
                return new List<GameHistory>();

            var serializer = new DataContractSerializer(typeof(List<GameHistory>));

            using (Stream s = File.OpenRead(xmlFile))
            {
                return serializer.ReadObject(s) as List<GameHistory>
                       ?? new List<GameHistory>();
            }
        }
    }
}