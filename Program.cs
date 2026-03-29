HaloGeneric h = new HaloGeneric();
h.SapaUser<string>("Radit");

Console.WriteLine("NIM: ");
String nim = Console.ReadLine();
DataGeneric<string> d1 = new DataGeneric<string>(nim);

d1.PrintData();

public class HaloGeneric
{
    public void SapaUser<T>(T input)
    {
        Console.WriteLine("Halo User " + input);
    }
}﻿

public class DataGeneric<T>
{
    private T data;
    
    public DataGeneric(T data)
    {
        this.data = data;
    }

    public void PrintData()
    {
        Console.WriteLine("Data yang tersimpan adalah " + data);
    }
}