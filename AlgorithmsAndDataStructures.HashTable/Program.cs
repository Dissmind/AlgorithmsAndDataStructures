public class HashFunction
{   
    public int Hash1(string input)
    {
        int sum = 0;
        
        foreach (char c in input)
        {
            sum += (int)c;
        }

        return sum % 50;
    }


    
    public enum Sex
    {
        Male,
        Female
    }
    
    public int Hash2(string name, int age, Sex sex)
    {
        int hash = name.Length + age + sex == Sex.Male ? 1 : 2;
        return hash % 6;
    }

    
    
    private int counter = 0;
    /// <summary>
    /// non-deterministic
    /// </summary>
    /// <returns></returns>
    public int Hash3(int input)
    {
        counter++;
        return input * counter % 10;
    }
}