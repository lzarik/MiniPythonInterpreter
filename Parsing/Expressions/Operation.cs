using Grammar;

/*
    expression ::= disjunction
    disjunction ::= conjunction ("or" conjunction)*
    conjunction ::= inversion ("and" inversion)*
    inversion ::= "not" inversion | comparison
    comparison ::= sum ((compare_op sum) | epsilon) 
    sum ::= term (("+" | "-") term)*
    term ::= factor (("*"|"//"|"%") factor)*
    factor ::= "-" factor | power
    power ::= primary ( ("**" factor) | epsilon ) 
*/

public class Conjunction : Production<Conjunction>, IParsableProduction
{
    public static Production Parse(ref ReadOnlySpan<Token> tokens)
    {
        throw new NotImplementedException();
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class Disjunction : Production<Disjunction>, IParsableProduction
{
    public static Production Parse(ref ReadOnlySpan<Token> tokens)
    {
        throw new NotImplementedException();
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}