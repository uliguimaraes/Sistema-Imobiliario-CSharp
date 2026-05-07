# Sistema Imobiliário em C#

> Um catálogo de imóveis em console que usa **classes, listas e LINQ** para filtrar oportunidades de alto padrão.

## Visão geral

O **Sistema-Imobiliario-CSharp** é um projeto didático de console feito em C#. Ele modela imóveis com endereço, valor e quantidade de quartos, armazena exemplos em uma lista e utiliza LINQ para encontrar imóveis acima de R$ 500 mil. O projeto demonstra como representar entidades do mundo real em classes e como consultar coleções de forma expressiva.[1] [2]

| Elemento | Papel no sistema |
|---|---|
| `Imovel.cs` | Define a entidade principal do domínio imobiliário. |
| `Program.cs` | Cria o portfólio, aplica o filtro e exibe os resultados. |
| `List<Imovel>` | Funciona como uma carteira de imóveis em memória. |
| `Where(...)` | Filtra os imóveis por regra de negócio. |

## O que o programa demonstra

O programa cria três imóveis de exemplo e separa automaticamente os que têm valor acima de R$ 500.000,00. Esse filtro representa uma busca por imóveis de alto padrão e mostra como uma regra de negócio simples pode ser escrita com poucas linhas usando LINQ.

```text
Portfólio de imóveis
        ↓
Filtro por valor maior que 500000
        ↓
Lista de oportunidades de alto padrão
```

## Como executar

```bash
git clone https://github.com/uliguimaraes/Sistema-Imobiliario-CSharp.git
cd Sistema-Imobiliario-CSharp
dotnet run
```

## Possíveis melhorias

Uma próxima versão poderia permitir cadastro pelo teclado, busca por número de quartos, ordenação por preço, persistência em arquivo ou banco de dados e criação de relatórios por faixa de valor.

## Referências

[1]: https://learn.microsoft.com/dotnet/csharp/ "C# documentation"
[2]: https://learn.microsoft.com/dotnet/csharp/linq/ "Language Integrated Query LINQ"
