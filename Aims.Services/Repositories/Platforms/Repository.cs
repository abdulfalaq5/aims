using Aims.DataPersistence;
using HCML.Data.Models;

namespace Aims.Application.Repositories.Platforms
{
    public class Repository
    {
        protected AimsDb Db;

        public Repository(AimsDb db)
        {
            this.Db = db;
        }
    }
}