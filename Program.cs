using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace validacao_CPF
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Menu();
        }
        static void Menu()
        {

            do
            {
                Console.Write("Digite o CPF:");
                string cpf = Console.ReadLine();
                if (Digitos(cpf))
                {
                    if (Validar(cpf))
                    {
                        Console.WriteLine("CPF válido");
                    }
                    else
                    {
                        Console.WriteLine("CPF inválido");
                    }
                }
                else
                {
                    Console.WriteLine("Digite um CPF completo");
                }
            } while (true);
            
        }
        static bool Digitos(string cpf) // Verifica se foi digitado os 11 Digitos do CPF
        {
            cpf.Replace(".", "");
            cpf.Replace("-", "");
            if(cpf.Count() == 11)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        static bool Validar(string cpf)
        {
            cpf.Replace(".", "");
            cpf.Replace("-", "");

            int valor = 0;
            int digito;
            int resto;
            bool case1 = false;
            bool case2 = false;

            for(int i = 0; i < 9; i++)
            {
                digito = Convert.ToInt32(cpf[i].ToString());
                valor += digito * (10 - i);
            }
            resto = valor % 11;
            digito = Convert.ToInt32(cpf[9].ToString());
            if (resto < 2 && digito == 0
                || resto >= 2 && digito == 11 - resto)
            {
                case1 = true;
            }
            if (case1)
            {
                valor = 0;
                for (int i = 0; i < 10; i++)
                {
                    digito = Convert.ToInt32(cpf[i].ToString());
                    valor += digito * (11 - i);
                }
                resto = valor % 11;
                digito = Convert.ToInt32(cpf[10].ToString());
                if (resto < 2 && digito == 0
                    || resto >= 2 && digito == 11 - resto)
                {
                    case2 = true;
                }
            }
            else
            {
                return false;
            }


            if(case1 && case2)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        
    }
}
