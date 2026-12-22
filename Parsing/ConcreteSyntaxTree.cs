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
        foreach(Token token in tokens)
        {
            if(false) // need to check if there is a function definition, none yet defined in my grammar
            {
                
            }
            else
            {
                return Statement.Parse(tokens);
            }
        }
        return null; 
    }
}
