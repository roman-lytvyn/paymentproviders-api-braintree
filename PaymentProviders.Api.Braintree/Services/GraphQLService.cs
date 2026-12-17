using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Braintree.Transport;

namespace PaymentProviders.Api.Braintree.Services;

/// <summary>Requests written by the caller, for fields and combinations the typed operations do not cover.</summary>
public sealed class GraphQLService
{
	private readonly BraintreeTransport _transport;

	internal GraphQLService(BraintreeTransport transport) => _transport = transport;

	/// <summary>
	/// Sends a query or mutation. The value is the whole <c>data</c> object of the answer, read as
	/// <typeparamref name="T"/>; use <see cref="JObject"/> to get it as it came.
	/// </summary>
	/// <param name="document">The GraphQL document.</param>
	/// <param name="variables">Object whose properties are the variables of the document.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<BraintreeResponse<T>> SendAsync<T>(string document, object? variables = null,
		CancellationToken cancellationToken = default)
	{
		if (document == null)
			throw new ArgumentNullException(nameof(document));

		var body = BraintreeTransport.Body(document, variables == null ? null : BraintreeTransport.Token(variables));
		return _transport.SendAsync<T>(BraintreeTransport.Request(BraintreeTransport.Json(body)), data => data, cancellationToken);
	}
}
