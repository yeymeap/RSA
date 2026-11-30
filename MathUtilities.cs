using System.Numerics;
using System.Reflection;
using System.Security.Cryptography;

namespace MyCrypto;

public static class MathUtilities
{
    private static readonly int[] smallPrimes = {2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47, 53, 59, 61, 67, 71, 73, 79, 83, 89, 97, 101, 103, 107, 109, 113, 127, 131, 137, 139, 149, 151, 157, 163, 167, 173, 179, 181, 191, 193, 197, 199, 211, 223, 227, 229, 233, 239, 241, 251, 257, 263, 269, 271, 277, 281, 283, 293, 307, 311, 313, 317, 331, 337, 347, 349, 353, 359, 367, 373, 379, 383, 389, 397, 401, 409, 419, 421, 431, 433, 439, 443, 449, 457, 461, 463, 467, 479, 487, 491, 499, 503, 509, 521, 523, 541, 547, 557, 563, 569, 571, 577, 587, 593, 599, 601, 607, 613, 617, 619, 631, 641, 643, 647, 653, 659, 661, 673, 677, 683, 691, 701, 709, 719, 727, 733, 739, 743, 751, 757, 761, 769, 773, 787, 797, 809, 811, 821, 823, 827, 829, 839, 853, 857, 859, 863, 877, 881, 883, 887, 907, 911, 919, 929, 937, 941, 947, 953, 967, 971, 977, 983, 991, 997 };
    private static BigInteger Gcd(BigInteger a, BigInteger b)
    {
        while (b != 0)
        {
            BigInteger temp = b;
            b = a % b;
            a = temp;
        }
        return BigInteger.Abs(a);
    }

    internal static BigInteger ModInverse(BigInteger  a, BigInteger m)
    {
        BigInteger r0 = a;
        BigInteger r1 = m;
        BigInteger s0 = 1;
        BigInteger s1 = 0;

        while (r1 != 0)
        {
            BigInteger q = r0 / r1;
            
            BigInteger tempr = r1;
            r1 = r0 - q * r1;
            r0 = tempr;

            BigInteger temps = s1;
            s1 = s0 - q * s1;
            s0 = temps;
        }

        if (r0 != 1)
        {
            throw new ArgumentException("Not coprime!");
        }

        return ((s0 % m) + m) % m;
    }

    internal static bool IsProbablePrime(BigInteger n, int rounds = 20)
    { 
        BigInteger d = n - 1; 
        int s = 0;

        if (n < 2)
        {
            return false;
        }
        if (n == 2 || n == 3)
        {
            return true;
        }

        if (n % 2 == 0)
        {
            return false;
        }

        foreach (int sp in smallPrimes)
        {
            if (n % sp == 0)
            {
                return n == sp;
            }
        }
        
        while (d % 2 == 0)
        {
            d /= 2;
            s++;
        }

        for (int i = 0; i < rounds; i++)
        {
            byte[] bytes = new byte[n.GetByteCount() + 8];
            RandomNumberGenerator.Fill(bytes);
            BigInteger a = new BigInteger(bytes, isUnsigned: true);
            a = (a % (n - 3)) + 2;
            BigInteger x = BigInteger.ModPow(a, d, n);
            
            if (x == 1 || x == n - 1)
            {
                continue;
            }

            bool passed = false;
            for (int j = 0; j < s - 1; j++)
            {
                x = (x * x) % n;
                if (x == n - 1)
                {
                    passed = true;
                    break;
                }
            }

            if (!passed)
            {
                return false;
            }
        }

        return true;
    }

    internal static BigInteger GeneratePrime(int bits)
    {
        if (bits < 2)
        {
            throw new ArgumentOutOfRangeException(nameof(bits), "Need at least 2 bits.");
        }

        while (true)
        {
            byte[] bytes = RandomNumberGenerator.GetBytes((bits + 7) / 8);
            BigInteger candidate = new BigInteger(bytes, isUnsigned: true, isBigEndian: true);
            candidate &= (BigInteger.One << bits ) - 1;
            candidate |= BigInteger.One << (bits - 1);
            candidate |= BigInteger.One << (bits - 2);
            candidate |= 1;
            
            if (IsProbablePrime(candidate))
            {
                return candidate;
            }
        }
    }
}