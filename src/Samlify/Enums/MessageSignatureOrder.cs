namespace Samlify.Enums;

/// <summary>
/// Order of signature and encryption operations
/// </summary>
public enum MessageSignatureOrder
{
    /// <summary>
    /// Sign then encrypt
    /// </summary>
    SignThenEncrypt,

    /// <summary>
    /// Encrypt then sign
    /// </summary>
    EncryptThenSign
}
