using Lexer;
using static Lexer.Lexer;
using Grammar;
using static Parse;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Give me some input");
        string? userInput = Console.ReadLine();

        List<Token> tokens = Tokenize(userInput!);
    
        foreach(Token token in tokens)
        {
            Console.WriteLine(token);
        }

        ParseTokens(tokens);
    }
}