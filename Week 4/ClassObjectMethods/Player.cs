namespace ClassObjectMethods
{
    public class Player
    {
        public string PlayerName="Unknown";
        public int Level=1;
        public int Health = 100;

        public Player()
        {
            Console.WriteLine("Default constructor has been called");
        }

        public Player(string playerName,int level, int health)
        {
            PlayerName= playerName;
            Level= level;
            Health = health;


        }
        
    }
}

