using System;

class Program
{
    static void Main()
    {
        var user = new User("Ethan");
        user.ChangePassword("1234");

        Console.WriteLine(user.CheckPassword("1234")); // True
        Console.WriteLine(user.CheckPassword("0000")); // False

        int[] nums = { 2, 7, 11, 15 };
        var result = TwoSumSolution.TwoSum(nums, 26);
        Console.WriteLine($"TwoSum: [{result[0]}, {result[1]}]");

        Console.WriteLine(ValidParenthesesSolution.IsValid("()[]{}")); // True
        Console.WriteLine(ValidParenthesesSolution.IsValid("([)]"));   // False
    }
}

