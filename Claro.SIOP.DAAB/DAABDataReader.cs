using System.Data;

namespace Claro.SIOP.DAAB
{
    public abstract class DAABDataReader
    {

        public abstract IDataReader ReturnDataReader
        {
            get;
            set;
        }
    }
}
