using System;

namespace ConsoleApp83
{
    internal class Program
    {
        
        static string nomeJogador1, nomeJogador2, jogadorDaVez;
        static char simboloJogador1 = 'X', simboloJogador2 = 'O', simboloJogadorDaVez;
        static char p1 = '1', p2 = '2', p3 = '3', p4 = '4', p5 = '5', p6 = '6', p7 = '7', p8 = '8', p9 = '9', pSelecionada;

        
        static void Main(string[] args)
        {
            SolicitaNome();

            while (true)
            {
                Console.Clear();
                ExibeMapa();
                Console.Write(jogadorDaVez + ", escolha a sua posição: ");

                string entrada = Console.ReadLine();
                if (string.IsNullOrEmpty(entrada) || entrada.Length > 1)
                {
                    Console.WriteLine("Entrada inválida! Digite apenas um número de 1 a 9.");
                    Console.ReadKey();
                    continue;
                }

                pSelecionada = entrada[0];

                if (ValidaPosicao())
                {
                    AlteraValor();

                    if (VerificaVitoria())
                    {
                        Console.Clear();
                        ExibeMapa();
                        ApresentaVencedor();
                        Console.ReadKey();
                        break;
                    }
                    else if (VerificaEmpate())
                    {
                        Console.Clear();
                        ExibeMapa();
                        Console.WriteLine("O jogo EMPATOU!");
                        Console.ReadKey();
                        break;
                    }

                    AlteroJogador();
                }
                else
                {
                    Console.WriteLine("Posição inválida ou já foi marcada!");
                    Console.ReadKey();
                }
            }
        }

        
        static void SolicitaNome()
        {
            Console.Write("Insira o nome do jogador 1: ");
            nomeJogador1 = Console.ReadLine();

            Console.Write("Insira o nome do jogador 2: ");
            nomeJogador2 = Console.ReadLine();

            jogadorDaVez = nomeJogador1;
            simboloJogadorDaVez = simboloJogador1;
        }

        static void ExibeMapa()
        {
            Console.WriteLine("   " + p1 + "   |   " + p2 + "   |   " + p3 + "   ");
            Console.WriteLine("   " + p4 + "   |   " + p5 + "   |   " + p6 + "   ");
            Console.WriteLine("   " + p7 + "   |   " + p8 + "   |   " + p9 + "   ");
        }

        static bool ValidaPosicao()
        {
            if (pSelecionada == p1 && p1 != 'X' && p1 != 'O') return true;
            if (pSelecionada == p2 && p2 != 'X' && p2 != 'O') return true;
            if (pSelecionada == p3 && p3 != 'X' && p3 != 'O') return true;
            if (pSelecionada == p4 && p4 != 'X' && p4 != 'O') return true;
            if (pSelecionada == p5 && p5 != 'X' && p5 != 'O') return true;
            if (pSelecionada == p6 && p6 != 'X' && p6 != 'O') return true;
            if (pSelecionada == p7 && p7 != 'X' && p7 != 'O') return true;
            if (pSelecionada == p8 && p8 != 'X' && p8 != 'O') return true;
            if (pSelecionada == p9 && p9 != 'X' && p9 != 'O') return true;
            return false;
        }

        static void AlteraValor()
        {
            if (p1 == pSelecionada) p1 = simboloJogadorDaVez;
            if (p2 == pSelecionada) p2 = simboloJogadorDaVez;
            if (p3 == pSelecionada) p3 = simboloJogadorDaVez;
            if (p4 == pSelecionada) p4 = simboloJogadorDaVez;
            if (p5 == pSelecionada) p5 = simboloJogadorDaVez;
            if (p6 == pSelecionada) p6 = simboloJogadorDaVez;
            if (p7 == pSelecionada) p7 = simboloJogadorDaVez;
            if (p8 == pSelecionada) p8 = simboloJogadorDaVez;
            if (p9 == pSelecionada) p9 = simboloJogadorDaVez;
        }

        static bool VerificaVitoria()
        {
            if ((p1 == p2 && p2 == p3) || (p4 == p5 && p5 == p6) || (p7 == p8 && p8 == p9) ||
                (p1 == p4 && p4 == p7) || (p2 == p5 && p5 == p8) || (p3 == p6 && p6 == p9) ||
                (p1 == p5 && p5 == p9) || (p3 == p5 && p5 == p7))
                return true;

            return false;
        }
        static bool VerificaEmpate()
        {
            if (VerificaPossibilidadeVitoria())
                return false;

            if (p1 != '1' && p2 != '2' && p3 != '3' &&
                p4 != '4' && p5 != '5' && p6 != '6' &&
                p7 != '7' && p8 != '8' && p9 != '9')
                return true;

        }

        static bool VerificaPossibilidadeVitoria()//static bool é para devolver verdadeiro ou falso 
        {
            if (PodeTerVitoria(p1, p2, p3)) return true;
            if (PodeTerVitoria(p4, p5, p6)) return true;
            if (PodeTerVitoria(p7, p8, p9)) return true;
            if (PodeTerVitoria(p1, p4, p7)) return true;
            if (PodeTerVitoria(p2, p5, p8)) return true;
            if (PodeTerVitoria(p3, p6, p9)) return true;
            if (PodeTerVitoria(p1, p5, p9)) return true;
            if (PodeTerVitoria(p3, p5, p7)) return true;
            return false;
        }

        static bool PodeTerVitoria(char a, char b, char c)
        {
            bool temX = (a == 'X' || b == 'X' || c == 'X');
            bool temO = (a == 'O' || b == 'O' || c == 'O');
            if (temX && temO)
                return false;
            return true;
        }

        static void ApresentaVencedor()
        {
            Console.WriteLine("O vencedor foi " + jogadorDaVez + "!!!");
        }

        static void AlteroJogador()
        {
            if (jogadorDaVez == nomeJogador1)
            {
                jogadorDaVez = nomeJogador2;
                simboloJogadorDaVez = simboloJogador2;
            }
            else
            {
                jogadorDaVez = nomeJogador1;
                simboloJogadorDaVez = simboloJogador1;
            }
        }
    }
}

