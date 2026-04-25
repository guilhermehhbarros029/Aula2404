using System;

namespace Aula2404;

public class Program
{
    public static void Main()
    {
        //VETOR 
        /*
        string[] nomesVet = new string[4];

        nomesVet[0] = "Guilherme";
        nomesVet[0] = "Henrique";
        nomesVet[0] = "Honorio";
        nomesVet[0] = "Barros";


        Console.WriteLine("Impressão com o Vetor: ");
        for (int i = 0; i < nomesVet.Length; i++) // Length (tamanho) = Conta letras, números, espaços e símbolos. - Usado em: strings e arrays.

        {
            Console.WriteLine(nomesVet[i]);
        }

        Console.WriteLine("------");

        //LISTAS

        List<string> nomes = new List<string>();
        nomes.Add("Guilherme");


        Console.WriteLine("Impressão com listas: ");
        foreach (string s in nomes)
        {
            Console.WriteLine(s);
        }
        */

        //Exercicio: Criar uma lista de nomes de esportes.
        //Lista tem que ter no minimo 5 elementos.
        //Adicionar mais 2 elementos e remover outros 2.

        // EX:
        // esportes.Add("Futebol");
        // esportes.Remove("Futebol");
        //esportes.Insert(0, "Futebol");


        List<string> esportes = new List<string>();
        esportes.Add("Futebol");
        esportes.Add("Volei");
        esportes.Add("Basquete");
        esportes.Add("Handball");
        esportes.Add("Natação");

        Console.WriteLine("Lista de esportes: ");
        foreach (string esporte in esportes)
        {
            Console.WriteLine(esporte);
        }

        Console.WriteLine("\n");

        List<string> esportes2 = new List<string>();
        esportes2.Add("Futebol");
        esportes2.Add("Volei");
        esportes2.Add("Basquete");
        esportes2.Add("Handball");
        esportes2.Add("Natação");

        esportes2.Remove("Futebol");
        esportes2.Remove("Volei");

        Console.WriteLine("Lista de esportes: ");
        foreach (string esport in esportes2)
        {
            Console.WriteLine(esport);
        }


    }
}