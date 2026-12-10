using System;
using System.Collections.Generic;
// importa do package que lê arquivos PDf
using System.IO;
using System.Linq;
using UglyToad.PdfPig;
class Program
{
    // Login e senha corretos
    private const string UsuarioCorreto = "admin";
    private const string SenhaCorreta = "SenhaSegura123";
    private static HashSet<string> wordlist = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    static void Main()
    {
        Console.Title = "Sistema de Login";
        Console.WriteLine("================================");
        Console.WriteLine("       SISTEMA DE LOGIN");
        Console.WriteLine("================================");
        // Carrega a wordlist do PDF
        if (!CarregarWordlist("MrP4p3r.pdf"))
        {
            Console.WriteLine("Erro ao carregar a wordlist.");
            return;
        }
        Console.WriteLine("\nWordlist carregada com sucesso!");
        Console.WriteLine($"Entradas encontradas: {wordlist.Count}");
        while (true)
        {
            Console.WriteLine("\n========== MENU ==========");
            Console.WriteLine("1 - Fazer Login");
            Console.WriteLine("2 - Verificar uma senha na wordlist");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha uma opção: ");
            string opcao = Console.ReadLine() ?? "";
            switch (opcao)
            {
                case "1":
                    FazerLogin();
                    break;
                case "2":
                    VerificarSenha();
                    break;
                case "0":
                    Console.WriteLine("Sistema encerrado.");
                    return;
                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }
        }
    }
    // Carrega as palavras do arquivo PDF
    static bool CarregarWordlist(string caminho)
    {
        try
        {
            if (!File.Exists(caminho))
                return false;
            using (var documento = PdfDocument.Open(caminho))
            {
                foreach (var pagina in documento.GetPages())
                {
                    string[] palavras = pagina.Text.Split(
                        (char[]?)null,
                        StringSplitOptions.RemoveEmptyEntries
                    );
                    foreach (string palavra in palavras)
                    {
                        wordlist.Add(palavra.Trim());
                    }
                }
            }
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Erro: " + ex.Message);
            return false;
        }
    }
    // Verifica se a senha está presente na wordlist
    static bool SenhaComprometida(string senha)
    {
        return wordlist.Contains(senha);
    }
    // Sistema de login local
    static void FazerLogin()
    {Console.Write("\nDigite o login: ");
        string usuario = Console.ReadLine() ?? "";
        Console.Write("Digite a senha: ");
        string senha = Console.ReadLine() ?? "";
        if (usuario != UsuarioCorreto)
        {
            Console.WriteLine("\nLogin ou senha incorretos!");
            return;
        }
        if (SenhaComprometida(senha))
        {
            Console.WriteLine("\nACESSO NEGADO!");
            Console.WriteLine("A senha consta na wordlist.");
            return;
        }
        if (senha == SenhaCorreta)
        {
            Console.WriteLine("\nACESSO AUTORIZADO!");
            Console.WriteLine("Login realizado com sucesso.");
        }
        else
        {
            Console.WriteLine("\nLogin ou senha incorretos!");
        }
    }
    // Auditoria offline de uma senha
     static void VerificarSenha()
    {
        Console.Write("\nDigite a senha para verificar: ");
        string senha = Console.ReadLine() ?? "";
        if (SenhaComprometida(senha))
        {
            Console.WriteLine("\nRESULTADO: SENHA ENCONTRADA!");
            Console.WriteLine("Essa senha aparece na wordlist.");
            Console.WriteLine("Não deve ser utilizada.");
        }
        else
        {
            Console.WriteLine("\nRESULTADO: SENHA NÃO ENCONTRADA.");
            Console.WriteLine("Ela não foi localizada nesta wordlist.");
        }
    }
}