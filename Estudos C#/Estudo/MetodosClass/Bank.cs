using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.MetodosClass
{
    public class Bank
    {
        bool IsCliente = false;
        double saldo = 0;
        string Nome;
        string Email;
        int Idade;
        int Conta;


        public bool NewClient()
        {
            Console.WriteLine("Vamos realizar o Cadastro");

            Console.WriteLine("\nInforme seu Nome: ");
            Nome = Console.ReadLine();

            Console.WriteLine("Informe seu Email: ");
            Email = Console.ReadLine();

            Console.WriteLine("Informe sua Idade: ");
            Idade = Convert.ToInt32(Console.ReadLine());

            Conta = Random.Shared.Next(10000, 100000);
            IsCliente = true;

            return true;
        }
        public void Extrato() {

            if (IsCliente == true)
            {
                Console.WriteLine("Seu saldo é de R$: " + saldo);
            }
            else {
                Console.WriteLine("Cliente não Existe");
            }
        }
        public  void Depositar() {
            if (IsCliente == true) {
                Console.WriteLine("Infome o valor a ser depositado: ");
                double deposito = Convert.ToDouble(Console.ReadLine());
                saldo = saldo + deposito;
                Console.WriteLine("Deposito Realizado com sucesso!");
                Console.WriteLine("Novo saldo R$: " + saldo);
            }
            else
            {
                Console.WriteLine("Cliente não Existe");

            }
        }

        public void Sacar()
        {
            if (IsCliente == true)
            {
                Console.WriteLine("Informe o valor a ser Sacado: ");
                double saque = Convert.ToDouble(Console.ReadLine());

                if (saque <= saldo)
                {
                    saldo -= saque;
                    Console.WriteLine("Saque realizado com sucesso!");
                    Console.WriteLine("Novo saldo R$: " + saldo);
                }
                else
                {
                    Console.WriteLine("Saldo insuficiente!");
                }
            }
            else
            {
                Console.WriteLine("Cliente não Existe");
            }
        }

        public void ExibirInformações(){
            if (IsCliente == true)
            {
                Console.WriteLine("Nome do Cliente: " + Nome);
                Console.WriteLine("Email Cadastrado: " + Email);
                Console.WriteLine("Numero da Conta: " + Conta);
            }
            else {
                Console.WriteLine("Cliente não Existe");
            }
        }

        public void AtualizarCadastro() {
            int op;

            if (IsCliente == true)
            {
                Console.WriteLine("Selecione uma Opção: 1)Atualizar Nome, 2) Atualizar Email");
                op = Convert.ToInt32(Console.ReadLine());
                
                switch (op) { 
                    case 1: {
                            Console.WriteLine("Insira o Novo nome: ");
                            Nome = Console.ReadLine();
                            Console.WriteLine("Nome Atualizado com Sucesso");
                            break;
                        } 
                        case 2: {
                            Console.WriteLine("Insira o Novo Email: ");
                            Email = Console.ReadLine();
                            Console.WriteLine("Email Atualizado com Sucesso");
                            break;
                        }
                
                }
            }
        }

        public void ExcluirConta() {
            if (IsCliente == true)
            {
                IsCliente = false;
                Console.WriteLine("Cliente Excluido");
            }
            else {
                Console.WriteLine("Cliente não Existe");
            }
        }


        }


}


 
