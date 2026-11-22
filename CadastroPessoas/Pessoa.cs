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
            this.idade = idade;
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

        // Método Get para consultar a idade
        public int GetIdade()
        {
            return idade;
        }

        // Método Set para alterar a idade
        public void SetIdade(int novaIdade)
        {
            idade = novaIdade;
        }

        // Método para apresentar os dados
        public void Apresentar()
        {
            Console.WriteLine("Nome: " + GetNome());
            Console.WriteLine("Idade: " + GetIdade());
        }
    }
}
