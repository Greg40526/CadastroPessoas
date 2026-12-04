using System;

namespace CadastroPessoas
{
    public abstract class Pessoa
    {
        // Campos privados
        private string nome;
        private int idade;

        // Construtor
        public Pessoa(string nome, int idade)
        {
            this.nome = nome;
            Idade = idade;
        }

        // Método Get para consultar o nome
        public string GetNome()
        {
            return nome;
        }

        // Método Set para alterar o nome
        public void SetNome(string novoNome)
        {
            nome = novoNome;
        }

        // Propriedade completa para consultar e alterar a idade
        public int Idade
        {
            get
            {
                return idade;
            }
            set
            {
                if (value >= 0)
                {
                    idade = value;
                }
            }
        }

        // Método para apresentar os dados
        public void Apresentar()
        {
            Console.WriteLine("Nome: " + GetNome());
            Console.WriteLine("Idade: " + Idade);
        }
    }
}
