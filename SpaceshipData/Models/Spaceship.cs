namespace SpaceshipData.Models
{
    public class Spaceship
    {
        public string Name { get; set; }
        public int Price { get; set; }
        public int JumpRange { get; set; }
        public int Size { get; set; }
        public int CargoSpace { get; set; }
        public Spaceship(string name, int price, int jumpRange, int size, int cargoSpace)
        {
            Name = name;
            Price = price;
            JumpRange = jumpRange;
            Size = size;
            CargoSpace = cargoSpace;
        }
    }
}
