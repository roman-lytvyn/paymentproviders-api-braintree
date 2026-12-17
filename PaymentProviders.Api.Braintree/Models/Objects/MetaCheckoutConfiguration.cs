using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>MetaCheckoutConfiguration</c> type.</summary>
public class MetaCheckoutConfiguration
{
	[JsonProperty("partnerId")]
	public string? PartnerId { get; set; }

	[JsonProperty("partnerMerchantId")]
	public string? PartnerMerchantId { get; set; }

	[JsonProperty("supportedContainers")]
	public List<string>? SupportedContainers { get; set; }

	[JsonProperty("acquirerCountryCode")]
	public string? AcquirerCountryCode { get; set; }
}
