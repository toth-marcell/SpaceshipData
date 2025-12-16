using System;

namespace SpaceshipData.Models
{
    public class SpaceshipEventArgs(Spaceship spaceship) : EventArgs
    {
        public Spaceship Spaceship { get; set; } = spaceship;
    }
}
