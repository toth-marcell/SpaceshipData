using System.IO;
using System.Threading.Tasks;

namespace SpaceshipData.Models
{
    public class TextFileDataAccess : IDataAccess
    {
        public async Task<Spaceship> Load(string path)
        {
            string[] lines = await File.ReadAllLinesAsync(path);
            return new Spaceship(lines[0], int.Parse(lines[1]), int.Parse(lines[2]), int.Parse(lines[3]), int.Parse(lines[4]));
        }
        public async Task Save(Spaceship spaceship, string path)
        {
            using StreamWriter writer = new(path);
            await writer.WriteLineAsync(spaceship.Name);
            await writer.WriteLineAsync(spaceship.Price.ToString());
            await writer.WriteLineAsync(spaceship.JumpRange.ToString());
            await writer.WriteLineAsync(spaceship.Size.ToString());
            await writer.WriteLineAsync(spaceship.CargoSpace.ToString());
        }
    }
}
