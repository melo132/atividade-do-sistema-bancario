using MySqlConnector;
using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

public class Program
{
    public static void Main(string[] args)
    {
        string conexao = "server=localhost;port=3306;database=NHZIN;user=root;password=senac;";
        int Veroperacao = 0;
        int posicaoLivre = -1;
        int escolhaMenuInicial = 0;
        int posicaoUsuario = -1;
        int posicaoTransferencia = -1;
        double Novosaldo;
        string CPFP;
        string CPF2;
        string senha2;
        string[] nomsess = new string[100];
        string[] dataNasss = new string[100];
        string[] gmailss = new string[100];
        string[] senhass = new string[100];
        string[] CPFss = new string[100];
        double[] saldoss = new double[100];

        do
        {
            MenuInicial(ref escolhaMenuInicial);

            if (escolhaMenuInicial == 0)
            {
                using (MySqlConnection coon = new MySqlConnection(conexao))
                {

                    Console.WriteLine("Digite seu CPF: ");
                    string CPF = Console.ReadLine();
                    Console.WriteLine("Digite seu nome: ");
                    string nome = Console.ReadLine();
                    Console.WriteLine("Escreva sua data de nascimento: ");
                    DateOnly Data_Nascimento = DateOnly.Parse(Console.ReadLine());
                    Console.WriteLine("Digite seu gmail: ");
                    string gmail = Console.ReadLine();
                    Console.WriteLine("Crie uma senha forte: ");
                    string senha = Console.ReadLine();
                    Console.WriteLine("Por favor informe seu saldo atual: ");
                    string Saldo_atual = (Console.ReadLine());

                    Console.Clear();
                    string sql = "insert into clientes (CPF, nome, senha,Data_Nascimento, gmail, Saldo_atual)" + "VALUES (@CPF, @nome, @senha, @Data_Nascimento, @gmail, @Saldo_atual)";

                    using (MySqlCommand comando = new MySqlCommand(sql, coon))
                    {
                        comando.Parameters.AddWithValue("@CPF", CPF);
                        comando.Parameters.AddWithValue("@nome", nome);
                        comando.Parameters.AddWithValue("@senha", Data_Nascimento);
                        comando.Parameters.AddWithValue("@Data_Nascimento", gmail);
                        comando.Parameters.AddWithValue("@gmail", senha);
                        comando.Parameters.AddWithValue("@Saldo_atual", Saldo_atual);

                    }
                }


            }

            if (escolhaMenuInicial == 1)
            {
                Console.WriteLine("Digite seu CPF: ");
                double CPFDigitado = double.Parse(Console.ReadLine());
                Console.WriteLine("Digite sua senha: ");
                double senhaDigitada = double.Parse(Console.ReadLine());

                string CPFCliente = "";
                double saldoAtual = 0;
                string NomeCliente = "";

                using (MySqlConnection coon = new MySqlConnection(conexao))
                {

                    string query = "SELECT CPF, nome, Saldo_atual FROM clientes WHERE CPF = @CPF and senha=@senha";

                    using (MySqlCommand comando = new MySqlCommand(query, coon))
                    {
                        comando.Parameters.AddWithValue("@CPF", CPFDigitado);
                        comando.Parameters.AddWithValue("@senha", senhaDigitada);
                        using (var reader = comando.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                CPFCliente = reader["CPF"].ToString();
                                saldoAtual = Convert.ToDouble(reader["Saldo_atual"]);
                                NomeCliente = reader["nome"].ToString();
                            }
                        }

                    }

                }
                if (CPFCliente == "")
                {
                    Console.WriteLine("CPF ou senha inválido.");
                    continue;

                }
                Console.Write("Bem vindo " + NomeCliente + " ao Menu da Conta. \n");
                do
                {
                    Console.WriteLine("Qual operação você deseja realizar? ");
                    Console.WriteLine("1- Consultar saldo. \n" + "2- Fazer um depósito. \n" + "3- Realizar um saque. \n" + "4- Realizar uma transferência. \n" + "5- Logout. ");
                    Veroperacao = int.Parse(Console.ReadLine());

                    if (Veroperacao == 1)
                    {
                        Console.WriteLine("Seu saldo e de: " + saldoss[posicaoUsuario]);
                    }
                    if (Veroperacao == 2)
                    {
                        Console.WriteLine("Seu saldo e de: " + saldoss[posicaoUsuario]);
                        Console.WriteLine("Quanto você deseja depositar: ");
                        Novosaldo = double.Parse(Console.ReadLine());
                        saldoss[posicaoUsuario] = saldoss[posicaoUsuario] + Novosaldo;

                        Console.WriteLine("Seu saldo atual e de: " + Novosaldo);
                    }
                    if (Veroperacao == 3)
                    {
                        Console.WriteLine("Seu saldo e de: \n" + saldoss[posicaoUsuario]);
                        Console.WriteLine("Quanto você deseja sacar: ");
                        Novosaldo = double.Parse(Console.ReadLine());
                        saldoss[posicaoUsuario] = saldoss[posicaoUsuario] - Novosaldo;

                        Console.WriteLine("O seu saldo agora e de: " + saldoss[posicaoUsuario]);
                    }
                    if (Veroperacao == 4)
                    {
                        Console.WriteLine("Seu saldo e de: \n" + saldoss[posicaoUsuario]);
                        Console.WriteLine("Quanto você deseja transferir: ");
                        Novosaldo = double.Parse(Console.ReadLine());
                        Console.WriteLine("Qual o CPF da pessoa que receberá a tranferencia: \n");
                        CPFP = Console.ReadLine();
                        saldoss[posicaoUsuario] = saldoss[posicaoUsuario] - Novosaldo;

                        for (int posicao = 0; posicao < 100; posicao++)
                        {
                            if (CPFss[posicao] == CPFP)
                            {
                                posicaoTransferencia = posicao;
                                break;
                            }
                        }
                        saldoss[posicaoTransferencia] = saldoss[posicaoTransferencia] + Novosaldo;
                    }
                } while (Veroperacao >= 1 && Veroperacao <= 4);

            }
            Console.Clear();
        } while (escolhaMenuInicial != 2 && escolhaMenuInicial >= 0 && escolhaMenuInicial <= 1);
    }
    public static void MenuInicial(ref int escolhaMenuInicial)
    {
        do
        {
            Console.WriteLine("Selecione uma opção: ");
            Console.WriteLine("0. Cadastro de usuário ");
            Console.WriteLine("1. Login ");
            Console.WriteLine("2. Sair ");
            escolhaMenuInicial = int.Parse(Console.ReadLine());
        } while (escolhaMenuInicial < 0 || escolhaMenuInicial > 2);
    }
}
