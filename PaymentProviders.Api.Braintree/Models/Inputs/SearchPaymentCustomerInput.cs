using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SearchPaymentCustomerInput</c> input.</summary>
public class SearchPaymentCustomerInput
{
	[JsonProperty("id")]
	public SearchValueInput? Id { get; set; }

	[JsonProperty("firstName")]
	public SearchTextInput? FirstName { get; set; }

	[JsonProperty("lastName")]
	public SearchTextInput? LastName { get; set; }

	[JsonProperty("company")]
	public SearchTextInput? Company { get; set; }

	[JsonProperty("email")]
	public SearchTextInput? Email { get; set; }

	[JsonProperty("fax")]
	public SearchTextInput? Fax { get; set; }

	[JsonProperty("phone")]
	public SearchTextInput? Phone { get; set; }

	[JsonProperty("website")]
	public SearchTextInput? Website { get; set; }
}
