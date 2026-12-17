using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>Customer</c> type.</summary>
public class Customer
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("legacyId")]
	public string? LegacyId { get; set; }

	[JsonProperty("company")]
	public string? Company { get; set; }

	[JsonProperty("createdAt")]
	public string? CreatedAt { get; set; }

	[JsonProperty("customFields")]
	public List<CustomField>? CustomFields { get; set; }

	[JsonProperty("defaultPaymentMethod")]
	public PaymentMethod? DefaultPaymentMethod { get; set; }

	[JsonProperty("email")]
	public string? Email { get; set; }

	[JsonProperty("firstName")]
	public string? FirstName { get; set; }

	[JsonProperty("lastName")]
	public string? LastName { get; set; }

	[JsonProperty("phoneNumber")]
	public string? PhoneNumber { get; set; }

	[JsonProperty("fax")]
	public string? Fax { get; set; }

	[JsonProperty("website")]
	public string? Website { get; set; }

	[JsonProperty("paymentMethods")]
	public PaymentMethodConnection? PaymentMethods { get; set; }

	[JsonProperty("transactions")]
	public TransactionConnection? Transactions { get; set; }
}
