namespace DesafioPOO.Models
{
  public class Nokia : Smartphone
  {
    public Nokia(string numero, string modelo, string imei, int memoria) : base(numero, modelo, imei, memoria)
    {
    }

    public async override void InstalarAplicativo(string nomeApp)
    {
      System.Console.WriteLine("Abrindo Google Play Store...");
      await Task.Delay(TimeSpan.FromSeconds(3)); // Atraso pois Nokia é lento haha
      System.Console.WriteLine($"Baixando aplicativo: {nomeApp}...");
      await Task.Delay(TimeSpan.FromSeconds(2));
      System.Console.WriteLine($"Instalando aplicativo: {nomeApp}");
      await Task.Delay(TimeSpan.FromSeconds(1));
      System.Console.WriteLine($"{nomeApp} instalado com sucesso!");
    }
  }
}