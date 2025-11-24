using System;
using System.Globalization;
using System.Net.Http.Headers;

namespace DecimoProj
{
    internal class Program
    {
        static string ValidaSN()
        {
            string str;
            while (true)
            {
                try
                {
                    str = Console.ReadLine();
                    if (str == "S" || str == "N" || str == "n" || str == "s")
                    {
                        break;
                    }
                    else
                    {

                        Console.Clear();
                        Console.Write("Erro, digite apenas as letras S ou N: ");
                        continue;
                    }
                }
                catch
                {

                    Console.Clear();
                    Console.Write("Erro, digite apenas as letras S ou N: ");
                }

            }
            return str;
        }

        static string ValidaSring()
        {
            string str;
            while (true)
            {
                try
                {
                    str = Console.ReadLine();
                    if (str == "")
                    {
                        Console.Clear();
                        Console.Write("Erro, digite apenas letras: ");
                        continue;

                    }
                    break;
                }
                catch
                {

                    Console.Clear();
                    Console.Write("Erro, digite apenas letras: ");
                }

            }
            return str;
        }

        static int ValidaConta()
        {
            int num;
            while (true)
            {
                try
                {
                    num = int.Parse(Console.ReadLine());
                    if (num <=0)
                    {
                        Console.Clear();
                        Console.Write("ERRO! Digite um número natural de até 4 caractéres: ");
                        continue;
                    }
                    else if (num.ToString().Length != 4)
                    {
                        Console.Clear();
                        Console.Write("ERRO! digite 4 caracteres: ");
                        continue;
                    }

                    break;
                }
                catch
                {

                    Console.Clear();
                    Console.Write("Erro, digite apenas núemros inteiros: ");
                }

            }
            return num;
        }

        static double ValidaDouble()
        {
            double num;
            while (true)
            {
                try
                {
                    num = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                    if (num < 0)
                    {
                        Console.Clear();
                        Console.Write("ERRO! Digite um número positivo: ");
                        continue;
                    }
                    break;
                }
                catch
                {

                    Console.Clear();
                    Console.Write("Erro, digite apenas núemros: ");
                }

            }

            return num;
        }

        static void Main(string[] args)
        {
            Conta c = new Conta();
            double saldo;

            Console.Write("Número da conta: ");
            c.NumeroConta = ValidaConta();
            Console.Write("Titular da conta: ");
            c.NomeTitular = ValidaSring();
            Console.Write("Haverá depósito inicial? (s/n): ");
            string decisao = ValidaSN();
            
            if (decisao == "s" || decisao == "S")
            {
                
                Console.Write("Informe o valor inicial: ");
                c.AdicionaSaldo(ValidaDouble());
            }

            Console.WriteLine("Dados da Conta:\n"+c.ToString());

            
            Console.Write("Informe um valor para depósito: ");
            c.EfetuaDeposito(ValidaDouble());

            Console.WriteLine("Dados da Conta:\n"+c.ToString());


            Console.Write("Informe um valor para saque: ");
            c.EfetuaSaque(ValidaDouble());

            Console.WriteLine("Dados da Conta:\n" + c.ToString());
        }
    }
}