using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SearchPaymentCreditCardDetailsInput</c> input.</summary>
public class SearchPaymentCreditCardDetailsInput
{
	[JsonProperty("number")]
	public SearchCreditCardNumberInput? Number { get; set; }

	[JsonProperty("expirationDate")]
	public SearchCreditCardExpirationDateInput? ExpirationDate { get; set; }

	[JsonProperty("uniqueNumberIdentifier")]
	public SearchTextInput? UniqueNumberIdentifier { get; set; }

	[JsonProperty("cardholderName")]
	public SearchTextInput? CardholderName { get; set; }

	[JsonProperty("brandCode")]
	public SearchCreditCardBrandCodeInput? BrandCode { get; set; }

	[JsonProperty("customerLocation")]
	public SearchCreditCardCustomerLocationInput? CustomerLocation { get; set; }
}
