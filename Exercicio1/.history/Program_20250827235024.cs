class  Program
{
	static void Main (string[] args)
	{
		Produto produto = new Produto( "Iphone 14", 4000.00m, 10);

        Console.WriteLine("Teste de Vendas");
	
        produto.Vender (3);
        Console.WriteLine($"Estoque Atual: {produto.Estoque} unidades.");

        produto.Vender (15);

        Console.ReadKey();
    }
}
