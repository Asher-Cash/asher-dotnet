using System.Text.Json.Serialization;

namespace Asher.Models;

/// <summary>
/// How the fee on a payment was worked out, in the payment's local currency.
/// </summary>
public sealed record FeeBreakdown
{
    /// <summary>
    /// Who paid the fee: "merchant" (you) or "customer".
    /// </summary>
    [JsonPropertyName("fee_bearer")]
    public string FeeBearer { get; init; } = string.Empty;

    /// <summary>
    /// The price before any fee was added.
    /// </summary>
    [JsonPropertyName("base_amount")]
    public double BaseAmount { get; init; }

    /// <summary>
    /// Asher's fee, before VAT.
    /// </summary>
    [JsonPropertyName("platform_fee")]
    public double PlatformFee { get; init; }

    /// <summary>
    /// VAT, charged on the platform fee only.
    /// </summary>
    [JsonPropertyName("vat_amount")]
    public double VatAmount { get; init; }

    /// <summary>
    /// VAT rate applied, e.g. 7.5.
    /// </summary>
    [JsonPropertyName("vat_percent")]
    public double VatPercent { get; init; }

    /// <summary>
    /// What the customer paid on top of <see cref="BaseAmount"/>, VAT included, when they bore the fee.
    /// </summary>
    [JsonPropertyName("processing_fee")]
    public double ProcessingFee { get; init; }

    /// <summary>
    /// What the customer was charged in total.
    /// </summary>
    [JsonPropertyName("total_charged")]
    public double TotalCharged { get; init; }

    /// <summary>
    /// What you receive after fees.
    /// </summary>
    [JsonPropertyName("merchant_settlement")]
    public double MerchantSettlement { get; init; }
}
