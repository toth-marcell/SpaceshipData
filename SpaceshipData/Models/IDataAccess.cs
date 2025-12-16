using System.Threading.Tasks;

namespace SpaceshipData.Models
{
    public interface IDataAccess
    {
        public Task Save(Spaceship spaceship, string path);
        public Task<Spaceship> Load(string path);
    }
}
