namespace ecom.Models
{
    public class Produtos
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public double Preco { get; set; }
        public int Estoque { get; set; } 
        public bool Ativo { get; set; }
        public IEnumerable <Prop_Produtos> Prop_Produtos { get; set; }

    }
}
