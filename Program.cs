using System;
using System.Collections.Generic;
using System.Linq; // Essencial para usar filtros profissionais

namespace GestorImobiliario
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Imovel> portfolio = new List<Imovel>();

            // Adicionando alguns dados de exemplo
            portfolio.Add(new Imovel("Av. Beira Mar, 100", 850000.00, 3));
            portfolio.Add(new Imovel("Rua Central, 50", 450000.00, 2));
            portfolio.Add(new Imovel("Condomínio Lagoa", 1200000.00, 4));

            Console.WriteLine("=== Gestor de Imóveis ===");
            
            // Usando LINQ para filtrar imóveis acima de 500k
            var oportunidadesLuxo = portfolio.Where(i => i.Valor > 500000).ToList();

            Console.WriteLine("\nImóveis de Alto Padrão (> R$500k):");
            foreach (var imovel in oportunidadesLuxo)
            {
                Console.WriteLine(imovel);
            }
        }
    }
}