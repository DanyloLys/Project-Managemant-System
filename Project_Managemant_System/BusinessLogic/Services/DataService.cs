using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLogic.Interfaces;
using Persistence.Data;

namespace BusinessLogic.Services
{
    public class DataService : IDataService
    {
        public void Save<T>(T data, string filePath)
        {
            DataRepository.SaveToJson(data, filePath);
        }

        public T Load<T>(string filePath) where T : new()
        {
            return DataRepository.LoadFromJson<T>(filePath);
        }
    }
}
