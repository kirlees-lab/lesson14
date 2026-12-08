namespace lesson14
{
    abstract class Device
    {
        private static Random rnd = new Random();
        protected string name;

        public Device(string name)
        {
            this.name = name;
        }

        protected void Act(string action)
        {
            while (rnd.Next(100) < 20)
                Console.WriteLine(name + ": " + action + " - сбой, повтор");
            Console.WriteLine(name + ": " + action + " - выполнено");
        }
    }

    class VideoCard : Device
    {
        public VideoCard() : base("Видеокарта") { }

        public void Start() { Act("запуск"); }
        public void CheckMonitor() { Act("проверка связи с монитором"); }
        public void ShowRamInfo() { Act("вывод данных об оперативной памяти"); }
        public void ShowOpticalInfo() { Act("вывод информации об устройстве чтения дисков"); }
        public void ShowHddInfo() { Act("вывод данных о винчестере"); }
        public void ShowGoodbye() { Act("вывод прощального сообщения"); }
    }

    class Ram : Device
    {
        public Ram() : base("Оперативная память") { }

        public void Start() { Act("пуск устройств"); }
        public void Analyze() { Act("анализ памяти"); }
        public void Clear() { Act("очистка памяти"); }
    }

    class Hdd : Device
    {
        public Hdd() : base("Винчестер") { }

        public void Start() { Act("запуск"); }
        public void CheckBootSector() { Act("проверка загрузочного сектора"); }
        public void Stop() { Act("остановка устройства"); }
    }

    class OpticalDrive : Device
    {
        public OpticalDrive() : base("Устройство чтения дисков") { }

        public void Start() { Act("запуск"); }
        public void CheckDisk() { Act("проверка наличия диска"); }
        public void Reset() { Act("возврат в исходную позицию"); }
    }

    class PowerSupply : Device
    {
        public PowerSupply() : base("Блок питания") { }

        public void On() { Act("подача питания"); }
        public void PowerVideo() { Act("подача питания на видеокарту"); }
        public void PowerRam() { Act("подача питания на оперативную память"); }
        public void PowerOptical() { Act("подача питания на устройство чтения дисков"); }
        public void PowerHdd() { Act("подача питания на винчестер"); }
        public void OffVideo() { Act("прекращение питания видеокарты"); }
        public void OffRam() { Act("прекращение питания оперативной памяти"); }
        public void OffOptical() { Act("прекращение питания устройства чтения дисков"); }
        public void OffHdd() { Act("прекращение питания винчестера"); }
        public void Off() { Act("выключение"); }
    }

    class Sensors : Device
    {
        public Sensors() : base("Датчики") { }

        public void CheckVoltage() { Act("проверка напряжения"); }
        public void CheckPowerTemp() { Act("проверка температуры блока питания"); }
        public void CheckVideoTemp() { Act("проверка температуры видеокарты"); }
        public void CheckRamTemp() { Act("проверка температуры оперативной памяти"); }
        public void CheckAllTemp() { Act("проверка температуры всех систем"); }
    }

    class Computer
    {
        private VideoCard video = new VideoCard();
        private Ram ram = new Ram();
        private Hdd hdd = new Hdd();
        private OpticalDrive drive = new OpticalDrive();
        private PowerSupply power = new PowerSupply();
        private Sensors sensors = new Sensors();

        public void BeginWork()
        {
            Console.WriteLine("=== Включение компьютера ===");
            power.On();
            sensors.CheckVoltage();
            sensors.CheckPowerTemp();
            sensors.CheckVideoTemp();
            power.PowerVideo();
            video.Start();
            video.CheckMonitor();
            sensors.CheckRamTemp();
            power.PowerRam();
            ram.Start();
            ram.Analyze();
            video.ShowRamInfo();
            power.PowerOptical();
            drive.Start();
            drive.CheckDisk();
            video.ShowOpticalInfo();
            power.PowerHdd();
            hdd.Start();
            hdd.CheckBootSector();
            video.ShowHddInfo();
            sensors.CheckAllTemp();
            Console.WriteLine("=== Компьютер включён ===");
        }

        public void StopWork()
        {
            Console.WriteLine("=== Выключение компьютера ===");
            hdd.Stop();
            ram.Clear();
            ram.Analyze();
            video.ShowGoodbye();
            drive.Reset();
            power.OffVideo();
            power.OffRam();
            power.OffOptical();
            power.OffHdd();
            sensors.CheckVoltage();
            power.Off();
            Console.WriteLine("=== Компьютер выключен ===");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Computer pc = new Computer();
            pc.BeginWork();
            Console.WriteLine();
            pc.StopWork();
        }
    }
}
