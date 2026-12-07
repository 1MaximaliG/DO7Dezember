namespace TVAufgabe
{
    enum Sender
    {
        ARD = 1,
        ZDF,
        WDR
    }
    class TV
    {
        private bool _switchedOn;
        private int _volume;
        private Sender _sender = Sender.ARD;

        public void RaiseVolume()
        {
            _volume += 10;
            if (_volume > 100)
                _volume = 100;
        }
        public void LowerVolume()
        {
            _volume -= 10;
            if (_volume < 0)
                _volume = 0;
        }
        public void TurnOn()
        {
            _switchedOn = true;
        }
        public void TurnOff()
        {
            _switchedOn = false;
        }
        public bool isOn() { return _switchedOn; }
        public void GetInfo()
        {
            if (isOn())
                Console.WriteLine($"Fernseher an : Sender {_sender} Lautstärke = {_volume}");
            else
                Console.WriteLine("Fernseher aus:");
        }
        public void ZapUp()
        {
            if ((int)_sender < 3)
                _sender++;
        }
        public void ZapDown()
        {
            if (_sender > (Sender)1)
                _sender--;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            TV röhre = new TV();
            röhre.GetInfo();
            röhre.RaiseVolume();
            röhre.RaiseVolume();
            röhre.ZapDown();
            röhre.RaiseVolume();
            röhre.GetInfo();
            röhre.TurnOn();
            röhre.GetInfo();
            röhre.ZapUp();
            röhre.ZapUp();
            röhre.ZapUp();
            röhre.ZapUp();
            röhre.LowerVolume();
            röhre.LowerVolume();
            röhre.LowerVolume();
            röhre.LowerVolume();
            röhre.LowerVolume();
            röhre.GetInfo();
        }
    }
}
