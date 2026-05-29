using BlokusLibrary;
using System.Runtime.Serialization;

namespace Persistance
{
    public class Chargement : IChargement
    {
        private readonly string xmlFile = Path.Combine("XML", "HistoryPage.xml");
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
