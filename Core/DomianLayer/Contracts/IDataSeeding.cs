using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomianLayer.Contracts
{
    public interface IDataSeeding
    {
        public  Task DataSeedAsync();
        public Task IdentityDataSeed();
    }
}
