using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace switchcase_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1° passo - declarar vaiaveis

            int Diasdasemana;

            //2° passo - entrada

            Console.Write("Digite um numero de 1 a 7: ");
            Diasdasemana=int.Parse(Console.ReadLine());


            //3° passo - saida  

            switch(Diasdasemana)
            {
                case 1:
                    Console.Write("Hoje é domingo");
                    break;

                case 2:
                    Console.Write("Hoje é segunda-feira");
                    break;

                case 3:
                   Console.Write("Hoje é Terça-feira");
                    break;

                case 4:
                    Console.Write("Hoje é Quarta-feira");
                    break;

                case 5:
                    Console.Write("Hoje é Quinta-feira");
                    break;

                case 6:
                    Console.Write("Hoje é Sexta-feira");
                    break;
                case 7:
                    Console.Write("Hoje é Sabádo");
                    break;
                default:
                    Console.Write("Você deve digitar um numero de 1 a 7");
                    break;

            }





        }
    }
}
