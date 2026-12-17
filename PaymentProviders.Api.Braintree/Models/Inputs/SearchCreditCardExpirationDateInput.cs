using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SearchCreditCardExpirationDateInput</c> input.</summary>
public class SearchCreditCardExpirationDateInput
{
	[JsonProperty("is")]
	public SearchCreditCardExpirationMonthYearInput? Is { get; set; }

	[JsonProperty("isNot")]
	public SearchCreditCardExpirationMonthYearInput? IsNot { get; set; }
}
