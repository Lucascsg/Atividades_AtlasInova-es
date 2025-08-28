using System;

public class Produto
{
    public string Nome  { get ; set; }
    public decimal Preco  { get ; set; }
    public int Estoque  { get ; set; }

	public Produto (string nome, decimal preco, int estoque)
	{	Nome = nome;
		Preco = preco;
		Estoque = estoque;
    }

    public void  Vender(int quantidade)
	{
		if ( quantidade <= Estoque )
		{ 
        Estoque -= quantidade;
            Console.WriteLine($"{quantidade} unidades de {Nome} vendidos com sucesso!");
        }   
        else
        {
            Console.WriteLine($" ESTOQUE INSUFICIENTE!!!");
        }
    }	
}
