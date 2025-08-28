using System;
using System.Collections.Generic;

class Program
{
	static void Main (string[] args)
	{
 		List<string> listaNomes = new List<string>();
		
		Console.WriteLine (" Gerenciamento de Cadastro ");

		while (true)
		{
			Console.Clear();
			Console.WriteLine ("ESCOLHA UMA OPÇÃO: ");
			Console.WriteLine ("1. Adicionar nome na lista.");
			Console.WriteLine ("2. Remover nome da lista.");
			Console.WriteLine ("3. Ver nomes na lista.");
			Console.WriteLine ("4. Sair");

			string opcaoEscolhida = Console.ReadLine ()?? string.Empty;
			switch (opcaoEscolhida)
			{	
				case "1":
					Console.WriteLine ("Adicionar nome na lista.");
					Console.WriteLine ("Digite um nome que deseje adicionar: ");
					string adicionarNome = Console.ReadLine()?? string.Empty;;
					listaNomes.Add(adicionarNome.ToLower());
					Console.WriteLine("\nO nome '" + adicionarNome + "' foi adicionado com sucesso!.");
					break;

				case "2":
					Console.WriteLine ("Remover nome da lista.");
					Console.WriteLine("Nomes na lista:");
						if (listaNomes.Count == 0)
						{
							 Console.WriteLine("A lista está vazia.");
						} 
						else
						{
							foreach (string nome in listaNomes)
							{ 
								Console.WriteLine("- " + nome);
							} 
						} 
						Console.Write("\nDigite o nome que deseja remover:"); 
						string removerNome = Console.ReadLine()?? string.Empty;; 

						if (listaNomes.Remove(removerNome.ToLower())) 
						{ 
							Console.WriteLine("\nO nome '" + removerNome + "' foi removido com Sucesso!");
						} 
						else
						{ 
							Console.WriteLine("\nO nome '" + removerNome + "' não foi encontrado na lista.");
						} 
						break;

				case "3":
					Console.WriteLine("\n--- VISUALIZAR NOMES"); 
					if (listaNomes.Count == 0)
					{ 
						Console.WriteLine("A lista está vazia! Adicione os nomes.");
					} 
					else
					{ 
						foreach (string nome in listaNomes)
						{ 
							Console.WriteLine("- " + nome);
						} 
					}
					break;

				case "4":
						Console.WriteLine("\nObrigado por usar o programa!");	
						return; 

				default:	
						Console.WriteLine("\nOpção Invalida! Digite um número de 1 a 4."); 
						break;
			}
			Console.WriteLine("\nAperte Enter para voltar ao menu!"); 
			Console.ReadLine(); 
		}	
	}		
}