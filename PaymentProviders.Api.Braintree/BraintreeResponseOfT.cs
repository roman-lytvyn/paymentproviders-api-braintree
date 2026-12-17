namespace PaymentProviders.Api.Braintree;

/// <summary>The outcome of a Braintree call that answers with a body.</summary>
public class BraintreeResponse<T> : BraintreeResponse
{
	/// <summary>The parsed body of a successful call; empty when Braintree answered without one.</summary>
	public T? Value { get; set; }
}
