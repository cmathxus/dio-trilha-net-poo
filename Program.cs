using DesafioPOO.Models;

class Program
{
  static async Task Main(string[] args)
  {
    System.Console.WriteLine("Digite o nome do aplicativo para ser instalado no iPhone: ");
    var iphoneApp = Console.ReadLine();
    Smartphone iphone = new Iphone(numero: "99999-0000", modelo: "iPhone 14 Pro", imei: "123456789", memoria: 256);

    iphone.Ligar();
    iphone.ReceberLigacao();
    iphone.InstalarAplicativo(iphoneApp);

    await Task.Delay(4000);

    System.Console.WriteLine("Digite o nome do aplicativo para ser instalado no Nokia: ");
    var nokiaApp = Console.ReadLine();
    Console.WriteLine("\n=== Testando Nokia ===");
    Smartphone nokia = new Nokia(numero: "88888-0000", modelo: "Nokia Tijolão", imei: "987654321", memoria: 64);

    nokia.Ligar();
    nokia.ReceberLigacao();
    nokia.InstalarAplicativo(nokiaApp);

    await Task.Delay(7000);

    Console.WriteLine("\nTestes finalizados 😎");
  }
}