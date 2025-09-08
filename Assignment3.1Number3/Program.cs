/* Write a program in C# Sharp to create a function to input a string and count 
 * number of spaces are in the string.
Test Data :
Please input a string : This is a test string.
Expected Output :
"This is a test string." contains 4 spaces

*/

public class StringSpaceChecker
{
    public static int NumberOfSpaces(string userString)
    {
        int numSpaces = 0;
        

        for (int i = 0; i < userString.Length; i++)
        {
            if (userString[i] == ' ')
            {
                numSpaces++;
            }
        }

        return numSpaces;

    }

    public static void Main(string[] args)
    {
        Console.WriteLine("Please input a string: ");
        string userString = Console.ReadLine();

        int numSpaces = NumberOfSpaces(userString);

        Console.WriteLine($"{userString} contains {numSpaces} spaces");
        
    }
}