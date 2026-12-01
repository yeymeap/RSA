using System.Numerics;

namespace MyCrypto;

public record RsaKeyPair(BigInteger E, BigInteger D, BigInteger N);