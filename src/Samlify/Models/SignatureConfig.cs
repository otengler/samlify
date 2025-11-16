namespace Samlify.Models;

/// <summary>
/// Configuration for XML signature placement
/// </summary>
public class SignatureConfig
{
    /// <summary>
    /// Namespace prefix for the signature
    /// </summary>
    public string? Prefix { get; set; }

    /// <summary>
    /// Location configuration for signature placement
    /// </summary>
    public SignatureLocation? Location { get; set; }
}

/// <summary>
/// Specifies where to place the signature in the XML document
/// </summary>
public class SignatureLocation
{
    /// <summary>
    /// Reference element for signature placement
    /// </summary>
    public string? Reference { get; set; }

    /// <summary>
    /// Action to take relative to the reference element
    /// </summary>
    public SignatureLocationAction Action { get; set; } = SignatureLocationAction.Append;
}

/// <summary>
/// Action for signature placement
/// </summary>
public enum SignatureLocationAction
{
    Append,
    Prepend,
    Before,
    After
}
