namespace DesafioPOO.Models
{
  public class Iphone : Smartphone
  {
    public Iphone(string numero, string modelo, string imei, int memoria) : base(numero, modelo, imei, memoria)
    {
    }

    public async override void InstalarAplicativo(string nomeApp)
    {
      System.Console.WriteLine("Abrindo App Store...");
      await Task.Delay(TimeSpan.FromSeconds(1));
      System.Console.WriteLine($"Baixando aplicativo: {nomeApp}...");
      await Task.Delay(TimeSpan.FromSeconds(1));
      System.Console.WriteLine($"Instalando aplicativo: {nomeApp}");
      await Task.Delay(TimeSpan.FromSeconds(1));
      System.Console.WriteLine($"{nomeApp} instalado com sucesso!");
    }
  }
}