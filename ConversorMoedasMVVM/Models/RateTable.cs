using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConversorMoedasMVVM.Views
{
    public class Ratetable
    {
        private readonly Dictionary<string, decimal>
            _toBRL = new()
            {
                ["BRL"] = 1.00m, //Real Brasileiro
                ["USD"] = 5.60m, // Dolar Americano
                ["EUR"] = 6.10m, // Euro

            };

        //PROPRIEDADE PARA LEITURA EXTERNA DO DICIONARIO DE TAXAS DE CAMBIO.
        public IReadOnlyDictionary<string, decimal>
            ToBRL => _toBRL;
        public IEnumerable<string> GetCurrencies() => _toBRL.Keys.OrderBy(k => k);

        //public IEnumerable: permite retornar uma coleção de elementos.
        //string :
        //GetCurrencies() metodo que retorna a coleçao de strings
        //_toBRL.Keys: acessa as chaves do dicionario
        //OrderBy(k => k)

        public bool Supports (string code) => _toBRL.ContainsKey(code);
        //verifica se a moeda é suportada, retornando true ou false  

        //metodo principal de conversão de moedas 
        public decimal Convert(decimal amount, string from , string to)
        {
            if (!Supports(from) || !Supports(to)) return 0m;
            //Retorna 0 se a moeda não for suportada.
            if (from == to) return amount;
            //retorna o valor original se as moedas forem iguais 

            var brl = amount * _toBRL[from];
            // converte o valor para brl como moeda intermediária
            return brl / _toBRL[to];
        }
    }

}
