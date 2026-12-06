using PaymentProviders.Api.Braintree.Documents;
using PaymentProviders.Api.Braintree.Models;
using PaymentProviders.Api.Braintree.Transport;

namespace PaymentProviders.Api.Braintree.Services;

/// <summary>Exchange rate operations.</summary>
public partial class ExchangeRatesService
{
	private readonly BraintreeTransport _transport;

	internal ExchangeRatesService(BraintreeTransport transport) => _transport = transport;

	/// <summary>The <c>generateExchangeRateQuote</c> mutation.</summary>
	public Task<BraintreeResponse<ExchangeRateQuotePayload>> GenerateExchangeRateQuoteAsync(GenerateExchangeRateQuoteInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<ExchangeRateQuotePayload>("generateExchangeRateQuote", ExchangeRatesDocuments.GenerateExchangeRateQuote, ExchangeRatesDocuments.GenerateExchangeRateQuoteSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);
}
