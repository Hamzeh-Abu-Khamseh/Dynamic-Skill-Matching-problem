using System;
using System.Collections.Generic;



public class Program
{
    public static void Main(string[] args)
    {
        HashSet<string>candinateSkills = new HashSet<string> { "C#", "Java", "Python", "JavaScript" };
        HashSet<string> requiredSkills = new HashSet<string> { "C#", "Java", "Python" };


        var matchingSkills = candinateSkills.Intersect(requiredSkills);
 

        
        Console.WriteLine("Matching Skills: "+string.Join(", ", matchingSkills));
        Console.ReadKey();
    }
}