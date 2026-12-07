public class Solution {
    public bool IsValid(string s) {
        Stack<char> openBrackets = new();
        foreach (char c in s)
        {
            if (c == '(' || c == '{' || c == '[')
                openBrackets.Push(c); 
            else 
            {
                if (openBrackets.Count == 0)
                    return false;
                
                char top = openBrackets.Peek();
                if ((top == '(' && c == ')') || 
                    (top == '{' && c == '}') || 
                    (top == '[' && c == ']'))
                    openBrackets.Pop();
                else
                    return false;
            }
        }

        return openBrackets.Count == 0;
    }
}
