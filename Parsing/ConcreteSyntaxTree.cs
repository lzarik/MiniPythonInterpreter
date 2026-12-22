using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using Grammar;

namespace Parsing;

public class ReturnValue
{
    public Terminal? Node; 
};

public class ConcreteSyntaxTree
{
    private void PrintTree()
    {
        
    }

    public static Production BuildCST(List<Token> tokens)
    {
        int start = 0; 
        Program program = new Program();

        foreach(Token token in tokens)
        {
            if(false) // need to check if there is a function definition, none yet defined in my grammar
            {
                
            }
            else
            {
                program.Children.Add(Statement.Parse(tokens, start, out int end));
                start = end;
            }
        }
        return null; 
    }
}
