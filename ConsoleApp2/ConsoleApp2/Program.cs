using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading.Channels;


const long mod = 1000000007;

string se = Console.ReadLine();
int ne = se.Length;

int q = 0;
foreach (char c in se)
    if (c == '?') q++;

long[] pow2 = new long[q + 3];
pow2[0] = 1;
for (int i = 1; i < pow2.Length; i++)
    pow2[i] = (pow2[i - 1] * 2) % mod;

long sum1 = 0, sumQ = 0;
long ans = 0;

for (int j = 0; j < ne; j++)
{
    if (se[j] == '0')
    {
        ans = (ans + sum1 * pow2[q] % mod + sumQ * pow2[q - 1] % mod) % mod;
    }
    else if (se[j] == '?')
    {
        ans = (ans + sum1 * pow2[q - 1] % mod + sumQ * pow2[q - 2] % mod) % mod;
    }

    if (se[j] == '1') sum1 = (sum1 + 1) % mod;
    if (se[j] == '?') sumQ = (sumQ + 1) % mod;
}

//Console.WriteLine(ans % mod);




//---------------------------------------------------------------------------------------




string line;
while ((line = Console.ReadLine()) != null)
{
    string[] numbers12 = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

    if (numbers12.Length == 2)
    {
        long a = long.Parse(numbers12[0]);
        long b = long.Parse(numbers12[1]);

        long difference = Math.Abs(a - b);
        //Console.WriteLine(difference);
    }
}




//---------------------------------------------------------------------------------------



int n = int.Parse(Console.ReadLine());
string s = Console.ReadLine();

int minOps = 2;

for (int i = 0; i < n - 1; i++)
{
    if (s[i] == '!' && s[i + 1] == 'v')
    {
        minOps = 0;
        break;
    }
}
if (minOps == 0)
{
    Console.WriteLine(0);
    return;
}

for (int i = 0; i < n - 1; i++)
{
    if (s[i] == 'v' && s[i + 1] == '!')
    {
        minOps = 1;
        break;
    }
    if ((s[i] == '!' && s[i + 1] != 'v') || (s[i] != '!' && s[i + 1] == 'v'))
    {
        minOps = 1;
        break;
    }
}

for (int i = 0; i < n - 2; i++)
{
    if (s[i] == '!' && s[i + 2] == 'v')
    {
        minOps = 1;
        break;
    }
}

//Console.WriteLine(minOps);




//---------------------------------------------------------------------------------------




int CountChar(string s, char c)
{
    int count = 0;
    foreach(char ch in s)
        if (ch == c) count++;
    return count;
}
//Console.WriteLine(CountChar("scanian", 'n'));




//---------------------------------------------------------------------------------------



void ReverseInPlace(int[] arr)
{
    int i = 0, j = arr.Length - 1;
    while (i < j)
    {
        int tmp = arr[i];
        arr[i] = arr[j];
        arr[j] = tmp;
        i++;
        j--;
    }
}
int[] array = new int[] {1,2,3,4,5,6,7,8,9};
ReverseInPlace(array);
//Console.WriteLine(string.Join(", ", array));

int[] numbersN = { 1, 2, 3 };
numbersN = numbersN.Concat(new int[] { 4 }).ToArray();
int[] newNum = numbersN;
ReverseInPlace(newNum);
foreach (int i in newNum)
{
    //Console.WriteLine(i);
}




//---------------------------------------------------------------------------------------



int Max(int[] arr)
{
    int max = arr[0];
    foreach (int x in arr)
        if (x > max) max = x;
    return max;
}
//Console.WriteLine(Max([100,1,2, 3]));




//---------------------------------------------------------------------------------------



void FizzBuzz(int n)
{
    for (int i = 1; i <= n; i++)
    {
        if (i % 15 == 0) Console.WriteLine("FizzBuzz");
        else if (i % 3 == 0) Console.WriteLine("Fizz");
        else if (i % 5 == 0) Console.WriteLine("Buzz");
        else Console.WriteLine(i);
    }
}
//FizzBuzz(15);




//---------------------------------------------------------------------------------------



bool HasDuplicates(int[] arr)
{
    for (int i = 0; i < arr.Length; i++)
    {
        for (int j = i + 1; j < arr.Length; j++)
        {
            if (arr[i] == arr[j]) return true;
        }
    }
    return false;
}

//Console.WriteLine(HasDuplicates([1, 2, 3, 4, 1, 5, 6,2]));




//---------------------------------------------------------------------------------------




string text = "This is a free text";
char[] charArray = text.ToCharArray();
Array.Reverse(charArray);
foreach (char c in charArray)
{
    //Console.WriteLine(c);
}




//---------------------------------------------------------------------------------------



int SumE(int[] arr)
{
    Random random = new Random();
    int sum = 0;
    foreach (int i in arr)
    {
        int myRandom = random.Next(1, 10);
        Console.WriteLine($"Random number: {myRandom}");
        sum += i + myRandom;
    }
    return sum;
}

int[] numbers = [1, 2, 3, 4];
int result = SumE(numbers);
//Console.WriteLine($"Total sum: {result}");



