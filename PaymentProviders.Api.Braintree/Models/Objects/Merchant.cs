using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>Merchant</c> type.</summary>
public class Merchant
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("status")]
	public string? Status { get; set; }

	[JsonProperty("companyName")]
	public string? CompanyName { get; set; }

	[JsonProperty("website")]
	public string? Website { get; set; }

	[JsonProperty("timezone")]
	public string? Timezone { get; set; }

	[JsonProperty("countryName")]
	public string? CountryName { get; set; }

	[JsonProperty("merchantAccounts")]
	public MerchantAccountConnection? MerchantAccounts { get; set; }
}
