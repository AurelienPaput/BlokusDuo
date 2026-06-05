using System.Runtime.Serialization;
using System.Xml;
using BlokusLibrary;

namespace Persistance
{
    public class XmlSave : ISave
    {
        private readonly string xmlFile = Path.Combine("XML", "history.xml");

        /// <summary>
        /// Méthode qui permet de sauvegarder en fichier Xml l'historique de parties.
        /// </summary>
        /// <param name="sauvegarde"><see cref="GameHistory"/> qui correspond à la partie à rajouter à la sauvegarde.</param>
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

        /// <summary>
        /// Méthode pour charger les parties déjà présentes dans la persitance, afin d'en rajouter une supplémentaire après coup.
        /// </summary>
        /// <returns>Une liste de <see cref="GameHistory"/></returns>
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