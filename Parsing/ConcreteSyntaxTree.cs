using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using Grammar;

namespace Parsing;

public class ReturnValue
{
    
};

public class ConcreteSyntaxTree
{
    private static Dictionary<TokenType, int> BindingPowers = new Dictionary<TokenType, int>()
    {
        { TokenType.ADD,      10 },
        { TokenType.SUBTRACT, 10 },
        { TokenType.MULTIPLY, 20 },
        { TokenType.DIVIDE,   20 },
        { TokenType.EXPONENT, 30 },
    };
    private static Dictionary<TokenType, NodeTypes> TokenToNodeType = new Dictionary<TokenType, NodeTypes>()
    {
        { TokenType.NUMBER,   NodeTypes.Terminal },
        { TokenType.VARIABLE, NodeTypes.Terminal },
        { TokenType.ADD,      NodeTypes.Expression },
        { TokenType.SUBTRACT, NodeTypes.Expression },
        { TokenType.MULTIPLY, NodeTypes.Expression },
        { TokenType.DIVIDE,   NodeTypes.Expression },
        { TokenType.EXPONENT, NodeTypes.Expression },
    };
    private static Production head = new Production();

    // start with definition andd statements

    /*
        types of statements:
            assignment
            if statement
        
        statements can contain expressions
    */

    // private static ReturnValue Term(List<Token> tokens, int currentToken)
    // {
        
    // }

    // private static ReturnValue Expression(List<Token> tokens, int currentToken)
    // {
        
    // }

    // private static ReturnValue Assignment(List<Token> tokens, int currentToken)
    // {
    //     ReturnValue returnValue = new ReturnValue();

    //     Production assignmentProduction = new Production(NodeTypes.Expression, tokens[currentToken + 1].Definition, tokens[currentToken + 1].Lexeme);
    //     assignmentProduction.LeftChild = new Node(NodeTypes.Terminal, tokens[currentToken].Definition, tokens[currentToken].Lexeme);

    //     Expression(tokens, currentToken + 2);

    //     return returnValue;
    // }

    // private static ReturnValue Statement(List<Token> tokens, int currentToken)
    // {
    //     ReturnValue returnValue = new ReturnValue();

    //     switch(tokens[currentToken].Definition)
    //     {
    //         case TokenType.VARIABLE:
    //         {
    //             returnValue = Assignment(tokens, currentToken);
    //             break;
    //         }
    //     }

    //     return returnValue;
    // }

    public static void BuildCST(List<Token> tokens)
    {
        Node currentNode = head;
        foreach(Token token in tokens)
        {
            if(false) // need to check if there is a function definition, none yet defined in my grammar
            {
                
            }
            else
            {
                
            }
        }
    }
}
