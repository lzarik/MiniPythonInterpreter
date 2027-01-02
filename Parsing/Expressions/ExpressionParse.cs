using System.Runtime.InteropServices;
using Grammar;

/*
    expression ::= disjunction
    disjunction ::= conjunction ("or" conjunction)*
    conjunction ::= inversion ("and" inversion)*
    inversion ::= "not" inversion | comparison
    comparison ::= sum ((compare_op sum))* 
    sum ::= term (("+" | "-") term)*
    term ::= factor (("*"|"//"|"%") factor)*
    factor ::= "-" factor | power
    power ::= primary ("**" factor)? 
    primary ::= atom TRAILING*
    TRAILING ::= . NAME | "(" ARGS ")" | "[" SLICE "]"
*/

public class Atom : Production<Atom>, IParsableProduction
{
    public static Production Parse(TokenStream tokenStream)
    {
        Atom atom = new Atom(); 

        TokenType currentTokenType = tokenStream.Peek().Definition; 

        if(currentTokenType == TokenType.NUMBER)
        {
            atom.Children.Add(Int.Parse(tokenStream));
        }
        else if(currentTokenType == TokenType.VARIABLE)
        {
            atom.Children.Add(Variable.Parse(tokenStream));
        }
        else
        {
            Terminal atomTerminal = tokenStream.Expect(tokenStream.Peek().Definition, "to finish the statement in atom");
            atom.Children.Add(atomTerminal);
        }

        return atom; 
    }

    public override ASTNode? ToAST()
    {
        if(Children[0] is Production production)
        {
            return production.ToAST();
        }
        throw new NotImplementedException();
    }
}

public class Primary : Production<Primary>, IParsableProduction
{
    public static Production Parse(TokenStream tokenStream)
    {
        Primary primary = new Primary();

        Production atom = Atom.Parse(tokenStream);
        primary.Children.Add(atom);

        return primary; 
    }

    public override ASTNode? ToAST()
    {
        if(Children.Count == 1)
        {
            return Children[0].ToAST();
        }
        throw new NotImplementedException();
    }
}

public class Power : Production<Power>, IParsableProduction
{
    public static Production Parse(TokenStream tokenStream)
    {
        Power power = new Power();

        Production primary = Primary.Parse(tokenStream);
        power.Children.Add(primary);

        return power;
    }

    public override ASTNode? ToAST()
    {
        if(Children.Count == 1)
        {
            return Children[0].ToAST();
        }
        throw new NotImplementedException();
    }
}

public class Factor : Production<Factor>, IParsableProduction
{
    public static Production Parse(TokenStream tokenStream)
    {
        Factor factor = new Factor();

        if(tokenStream.Peek().Lexeme == "-")
        {
            throw new  NotImplementedException("You haven't done this case yet in factor");
        }
        else
        {
            Production power = Power.Parse(tokenStream);

            factor.Children.Add(power);

            return factor;
        }
    }

    public override ASTNode? ToAST()
    {
        if(Children.Count == 1)
        {
            return Children[0].ToAST();
        }
        throw new NotImplementedException();
    }
}

public class Term : Production<Term>, IParsableProduction
{
    public static Production Parse(TokenStream tokenStream)
    {
        Term term = new Term();

        Production factor = Factor.Parse(tokenStream);

        term.Children.Add(factor); 

        while(!tokenStream.Check(TokenType.EOF))
        {
            TokenType tokenType = tokenStream.Peek().Definition;
            if(tokenType != TokenType.MULTIPLY && tokenType != TokenType.DIVIDE) break;

            Terminal symbolTerminal = tokenStream.Expect(tokenType, "to make an expression"); 

            Production nextFactor = Factor.Parse(tokenStream);
            
            if(nextFactor is null) throw new ArgumentException("Error in CST production for a term with 2 factors");

            term.Children.Add(symbolTerminal);
            term.Children.Add(nextFactor);
        }

        return term; 
    }

    public override ASTNode? ToAST()
    {
        if(Children.Count == 1)
        {
            return Children[0].ToAST();
        }
        throw new NotImplementedException();
    }
}

public class CompareOp : Production<CompareOp>, IParsableProduction
{
    public static Production Parse(TokenStream tokenStream)
    {
        CompareOp compareOp = new CompareOp();

        compareOp.Children.Add(tokenStream.Expect(tokenStream.Peek().Definition, "for a valid comparison operator"));

        return compareOp; 
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}