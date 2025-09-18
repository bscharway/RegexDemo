/*
* ^ - start of string
* $ - end of string
* [] - range of characters
* () - group
* . - single character once
* + - one or more characters in a row 
* ? - ooptional character match
* \ - escape character
* \n - new line
*/

using System.Text.RegularExpressions;
using System.Diagnostics;

string toSearch = File.ReadAllText("Lorem_regex_practice.txt");
string pattern = @""; 


//string pattern = @"(\s|^)Tim(\s|$)"; // matches "Tim" at the start or end of a string or surrounded by spaces
//string toSearch = "Tim Corey";
/* 
Console.WriteLine("Tim Corey: " + Regex.IsMatch("Tim Corey", pattern));
Console.WriteLine("Timmothy Corey: " + Regex.IsMatch("Timmothy Corey", pattern));
Console.WriteLine("Always Tim: " + Regex.IsMatch("Always Tim", pattern));
Console.WriteLine("I am Tim Corey: " + Regex.IsMatch("I am Tim Corey", pattern)); */

Stopwatch stopwatch = new();
stopwatch.Start();
Regex test = new Regex(pattern);

for (int i = 0; i < 100000; i++)
{
    //Regex.IsMatch("I am Tim Corey", pattern);
    test.IsMatch("I am Tim Corey");
}

stopwatch.Stop();
Console.WriteLine($"Time taken in ms: {stopwatch.ElapsedMilliseconds} ms");