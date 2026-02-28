using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.MetodosClass
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Bank bank = new Bank();
            int opcao;
            do {
                Console.WriteLine("\n=== MENU ===");
                Console.WriteLine("1 - Criar Conta");
                Console.WriteLine("2 - Depositar");
                Console.WriteLine("3 - Sacar");
                Console.WriteLine("4 - Extrato");
                Console.WriteLine("5 - Informações");
                Console.WriteLine("6 - Atualizar Informações");
                Console.WriteLine("7 - Excluir Conta");
                Console.WriteLine("0 - Sair");

                Console.Write("Escolha: ");
                opcao = Convert.ToInt32(Console.ReadLine());
                

                switch (opcao) {
                    case 1: {
                            bank.NewClient();
                            break;
                        }
                    case 2: {
                            bank.Depositar();
                            
                            break;
                        }
                    case 3: {
                            bank.Sacar();
                            break;
                        }
                    case 4: {
                            bank.Extrato();
                            
                            break;
                        }
                    case 5: {
                            bank.ExibirInformações();
                            break;
                        }
                    case 6: {
                            bank.AtualizarCadastro();
                            break;

                        }
                    case 7: { 
                        bank.ExcluirConta();
                            break;
                        }
                    case 0:
                        {

                            Console.WriteLine("Encerrando sistema...");
                            break;
                        }

                            default:
                            Console.WriteLine("Opção inválida!");
                            break;
                        }

                } while (opcao != 0) ;


            }
    }
    }

