using System.Numerics;
using System.Reflection;

namespace MyCrypto;

public static class MathUtilities
{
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
    
}