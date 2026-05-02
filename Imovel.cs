namespace GestorImobiliario
{
    public class Imovel
    {
        public string Endereco { get; set; }
        public double Valor { get; set; }
        public int Quartos { get; set; }

        public Imovel(string endereco, double valor, int quartos)
        {
            Endereco = endereco;
            Valor = valor;
            Quartos = quartos;
        }

        public override string ToString()
        {
            return $"Imóvel em {Endereco} | Valor: R${Valor:F2} | {Quartos} quartos";
        }
    }
}