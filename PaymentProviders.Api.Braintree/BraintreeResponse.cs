using System.Net;

namespace PaymentProviders.Api.Braintree;

/// <summary>The outcome of one Braintree call. API errors are returned here, not thrown.</summary>
public partial class BraintreeResponse
{
	/// <summary>HTTP status. Braintree answers 200 also for calls that fail, so check <see cref="IsSuccess"/>.</summary>
	public HttpStatusCode StatusCode { get; set; }

	/// <summary>The errors Braintree returned, when the call failed.</summary>
	public BraintreeError? Error { get; set; }

	/// <summary><c>extensions.requestId</c>, the identifier to quote to Braintree support.</summary>
	public string? RequestId { get; set; }

	public bool IsSuccess => Error == null && (int)StatusCode >= 200 && (int)StatusCode < 300;
}
