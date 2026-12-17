namespace PaymentProviders.Api.Braintree.Documents;

internal static class ExchangeRatesDocuments
{
	public const string GenerateExchangeRateQuote = "mutation GenerateExchangeRateQuote($input: GenerateExchangeRateQuoteInput!) { generateExchangeRateQuote(input: $input)";

	public const string GenerateExchangeRateQuoteSelection =
		@"clientMutationId
quotes {
  id
  baseAmount {
    value
    currencyCode
  }
  quoteAmount {
    value
    currencyCode
  }
  exchangeRate
  tradeRate
  expiresAt
  refreshesAt
}";
}
