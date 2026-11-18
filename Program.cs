using System.Numerics;
using MyCrypto;

//byte[] data = "Hello World!"u8.ToArray();

//Console.WriteLine(Convert.ToHexString(SHA256.Hash(data)));
//Console.WriteLine(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(data)));
//Console.WriteLine(SHA256.Hash(data).AsSpan().SequenceEqual(System.Security.Cryptography.SHA256.HashData(data)));

try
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
}

