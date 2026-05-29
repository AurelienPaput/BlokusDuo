using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.Serialization;
using BlokusLibrary;

namespace Persistance
{
    public interface ISave
    {
        public void SaveHistory(GameHistory sauvegarde)
        {
            string xmlFile = Path.Combine("BlokusDuo", "HistoryPage.xaml");
            var serializer = new DataContractSerializer(typeof(GameHistory));
            //Save
            using (Stream s = File.Create(xmlFile))
            {
                serializer.WriteObject(s, sauvegarde);
            }
        }
        
    }
}