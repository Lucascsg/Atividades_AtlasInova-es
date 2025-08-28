class  Program
{
	static void Main (string[] args)
	{
		Produto celular = new Produto( "Iphone 14", 4000.00m, 10);

        Console.WriteLine("Teste de Vendas");
	
        celular.Vender (3);
        Console.WriteLine($"Estoque Atual: {celular.Estoque} unidades.");

        celular.Vender (15);

        Console.ReadKey();
    }
}
