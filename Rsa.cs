using System.Numerics;

namespace MyCrypto;

public static class Rsa
{
    private const int e = 65537;
    public static RsaKeyPair GenerateKeyPair(int bits)
    {
        if (bits < 512 || bits % 2 == 1)
        {
            throw new ArgumentOutOfRangeException(nameof(bits));
        }
        
        BigInteger p, q, n, d, phi;
        
        do
        {
            p = MathUtilities.GeneratePrime(bits / 2);
            q = MathUtilities.GeneratePrime(bits / 2);
            phi = (p - 1) *  (q - 1);
        } while (p == q || MathUtilities.Gcd(e, phi) != 1);

        n = p * q;
        d = MathUtilities.ModInverse(e, phi);

        return new RsaKeyPair(e, d, n);
    }
}