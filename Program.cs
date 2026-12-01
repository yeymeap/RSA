using System.Diagnostics;
using System.Numerics;
using MyCrypto;

//byte[] data = "Hello World!"u8.ToArray();

//Console.WriteLine(Convert.ToHexString(SHA256.Hash(data)));
//Console.WriteLine(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(data)));
//Console.WriteLine(SHA256.Hash(data).AsSpan().SequenceEqual(System.Security.Cryptography.SHA256.HashData(data)));

/* try
{
    MathUtilities.ModInverse(6, 9);
}
catch (ArgumentException e)
{
    Console.WriteLine(e.Message);
    Console.WriteLine("threw, good");
}

for (int a = 1; a < 7919; a++)
{
    BigInteger inv = MathUtilities.ModInverse(a, 7919);
    if ((a * inv) % 7919 != 1 || inv < 0 || inv >= 7919)
    {
        Console.WriteLine(a);
    }

    if (a == 7918)
    {
        Console.WriteLine("test done");
    } 

}*/

bool IsPrimeSlow(int n)
{
    if (n < 2)
    {
        return false;
    }
    for (int i = 2; i * i <= n; i++)
    {
        if (n % i == 0)
        {
            return false;
        }
    }
    return true;
}

/*for(int i  = 0; i < 10000; i++)
{
    if (MathUtilities.IsProbablePrime(i) != IsPrimeSlow(i))
    {
        Console.WriteLine($"Mismatch at {i}");
    }
}
Console.WriteLine("done"); */


/*int failures = 0;
for (int i = 0; i < 1000; i++)
{
    BigInteger p = MathUtilities.GeneratePrime(16);
    if (!(IsPrimeSlow((int)p) && p.GetBitLength() == 16 && (p >> 14) == 3))
    {
        Console.WriteLine($"Bad result: {p}");
        failures++;
    }
}
Console.WriteLine($"done, {failures} failures"); */

/*double average = 0.0;
double min = double.MaxValue;
double max  = double.MinValue;
int reps = 10;

for (int i = 0; i < reps; i++)
{
    Stopwatch stopwatch = new Stopwatch();
    stopwatch.Start();
    MathUtilities.GeneratePrime(2048);
    stopwatch.Stop();
    Console.WriteLine($"{stopwatch.ElapsedMilliseconds} ms");
    average += stopwatch.ElapsedMilliseconds;
    min = Math.Min(min, stopwatch.ElapsedMilliseconds);
    max = Math.Max(max, stopwatch.ElapsedMilliseconds);
}

average /= reps;
Console.WriteLine($"average: {average} ms");
Console.WriteLine($"min: {min} ms");
Console.WriteLine($"max: {max} ms");*/

Console.WriteLine(Rsa.GenerateKeyPair(512));