namespace NutsNBolts.Scripts
{
    public class Enemy : Character
    {
        private Player _player;

        private void PrintPlayerName()
        {
            string name = _player.GetName();
        }

        protected override void Move()
        {
            
        }
    }
}