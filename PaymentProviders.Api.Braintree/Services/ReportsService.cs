using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Braintree.Documents;
using PaymentProviders.Api.Braintree.Models;
using PaymentProviders.Api.Braintree.Transport;

namespace PaymentProviders.Api.Braintree.Services;

/// <summary>Report operations.</summary>
public sealed class ReportsService
{
	private readonly BraintreeTransport _transport;

	internal ReportsService(BraintreeTransport transport) => _transport = transport;

	/// <summary>The <c>report.paymentLevelFees</c> query. The value carries the address to download the report from.</summary>
	/// <param name="date">Day of the report, as <c>yyyy-MM-dd</c>.</param>
	/// <param name="merchantAccountId">Merchant account to report on.</param>
	/// <param name="requestOptions">Options of this call.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<BraintreeResponse<PaymentLevelFeeReport>> GetPaymentLevelFeesAsync(string date, string? merchantAccountId = null,
		BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default)
	{
		if (date == null)
			throw new ArgumentNullException(nameof(date));

		var variables = new JObject { ["date"] = date };
		if (merchantAccountId != null)
			variables["merchantAccountId"] = merchantAccountId;

		// The report is one level below the root field.
		var document = ReportDocuments.PaymentLevelFees + " {\n"
			+ (requestOptions?.Selection ?? ReportDocuments.PaymentLevelFeesSelection) + "\n} } }";
		var request = BraintreeTransport.Request(BraintreeTransport.Json(BraintreeTransport.Body(document, variables)));
		return _transport.SendAsync<PaymentLevelFeeReport>(request,
			data => (data["report"] as JObject)?["paymentLevelFees"], cancellationToken);
	}
}
