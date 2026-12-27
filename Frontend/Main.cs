using Lexer;
using static Lexer.Lexer;
using Grammar;
using static Parse;

public class Program
{
    public static void Main(string[] filePath)
    {
        string program = File.ReadAllText(filePath[0]);
        List<Token> tokens = Tokenize(program!);
    
        foreach(Token token in tokens)
        {
            Console.WriteLine(token);
        }

        //ParseTokens(tokens);
    }
}