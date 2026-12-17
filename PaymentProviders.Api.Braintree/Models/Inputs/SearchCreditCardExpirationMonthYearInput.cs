using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SearchCreditCardExpirationMonthYearInput</c> input.</summary>
public class SearchCreditCardExpirationMonthYearInput
{
	[JsonProperty("expirationMonth")]
	public string? ExpirationMonth { get; set; }

	[JsonProperty("expirationYear")]
	public string? ExpirationYear { get; set; }
}
