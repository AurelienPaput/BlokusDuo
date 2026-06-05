using BlokusLibrary;
using System.Runtime.Serialization;

namespace Persistance
{
    /// <summary>
    /// Classe qui permet le chargement des données sérialisées.
    /// </summary>
    public class Chargement : IChargement
    {
        private readonly string xmlFile = Path.Combine("XML", "history.xml");
        /// <summary>
        /// Méthode qui permet de récuperer les données sérialisées.
        /// </summary>
        /// <returns>Une liste de <see cref="GameHistory"/>. </returns>
        public List<GameHistory> ChargementGameHistory()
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
