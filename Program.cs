HaloGeneric h = new HaloGeneric();
h.SapaUser<string>("Radit");

public class HaloGeneric
{
    public void SapaUser<T>(T input)
    {
        Console.WriteLine("Halo User " + input);
    }
}