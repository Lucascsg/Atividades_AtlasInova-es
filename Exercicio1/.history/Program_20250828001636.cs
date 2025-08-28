class  Program
{
    static void Main(string[] args)
    {
        Produto produto = new Produto("Iphone 14", 4000.00m, 10);
        Console.WriteLine("Teste de Vendas");
        Console.WriteLine("--------------------");
        Console.WriteLine("TENTATIVA DE VENDER 3 UNIDADES:");
        produto.Vender(3);
        Console.WriteLine($"Estoque Atual: {produto.Estoque} unidades.");
        Console.WriteLine("TENTATIVA DE VENDER 15 UNIDADES:");
        produto.Vender(15);
        Console.WriteLine($"Estoque Atual: {produto.Estoque} unidades.");
    }
}
