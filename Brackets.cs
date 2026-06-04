using System;


namespace Homework3;

public class Brackets
{
    public static bool IsValid(string s)
    {
        char[] stack = new char[s.Length];
        int top = -1;

        foreach (char c in s)
        {
            if (c == '(' || c == '{' || c == '[')
            {
                stack[++top] = c;
            }
            else
            {
                if (top == -1) return false;

                char open = stack[top--];
                if (c == ')' && open != '(') return false;
                if (c == '}' && open != '{') return false;
                if (c == ']' && open != '[') return false;
            }
        }

        return top == -1;
    }
}
