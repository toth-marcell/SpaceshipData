using System;

namespace SpaceshipData.Models
{
    public class MainModel
    {
        public event EventHandler<SpaceshipEventArgs> SpaceshipChanged;
        IDataAccess DataAccess;
        public MainModel(IDataAccess dataAccess)
        {
            DataAccess = dataAccess;
        }
        public void Save(Spaceship spaceship, string path)
        {
            DataAccess.Save(spaceship, path);
        }
        public async void Load(string path)
        {
            Spaceship ship = await DataAccess.Load(path);
            SpaceshipChanged?.Invoke(this, new SpaceshipEventArgs(ship));
        }
    }
}
