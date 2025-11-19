using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Interfaces
{
    public interface IDataService
    {
        void Save<T>(T data, string filePath);
        T Load<T>(string filePath) where T : new();
    }
}
