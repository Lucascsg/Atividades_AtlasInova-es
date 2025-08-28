class  Program
{
    static void Main(string[] args)
    {
        Produto produto = new Produto("Iphone 14", 4000.00m, 10);
        Console.WriteLine("TESTE DE VENDAS");
        Console.WriteLine("--------------------");
        Console.WriteLine("Tentativa de vender 3 unidades:");
        produto.Vender(3);
        Console.WriteLine($"Estoque Atual: {produto.Estoque} unidades.");
        Console.WriteLine("Tentativa de gvender 15 unidades:");
        produto.Vender(15);
        Console.WriteLine($"Estoque Atual: {produto.Estoque} unidades.");
    }
}
