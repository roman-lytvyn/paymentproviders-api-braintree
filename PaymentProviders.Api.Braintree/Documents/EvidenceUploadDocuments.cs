namespace PaymentProviders.Api.Braintree.Documents;

internal static class EvidenceUploadDocuments
{
	public const string CreateDisputeFileEvidence = "mutation CreateDisputeFileEvidence($input: CreateDisputeFileEvidenceInput!) { createDisputeFileEvidence(input: $input)";

	public const string CreateDisputeFileEvidenceSelection =
		@"clientMutationId
evidence {
  id
  legacyId
  createdAt
  sentToProcessorAt
  url
  category
}
dispute {
  id
  legacyId
  amountDisputed {
    value
    currencyCode
  }
  amountWon {
    value
    currencyCode
  }
  caseNumber
  createdAt
  receivedDate
  referenceNumber
  responseDeadline
  replyByDate
  type
  evidence {
    __typename
    ... on DisputeFileEvidence {
      id
      legacyId
      createdAt
      sentToProcessorAt
      url
      category
    }
    ... on DisputeTextEvidence {
      id
      legacyId
      createdAt
      sentToProcessorAt
      content
      category
    }
  }
  processorResponse {
    processorComments
    reason
    reasonCode
    reasonDescription
    receivedDate
    referenceNumber
  }
  status
  statusHistory {
    disbursementDate
    status
    timestamp
    effectiveDate
  }
  transaction {
    id
    legacyId
    createdAt
    merchantId
    merchantAccountId
    merchantName
    orderId
    purchaseOrderNumber
    status
    channel
    source
    scaExemptionRequested
    discountAmount
    surchargeAmount
    retried
    upcomingRetryDate
    paymentInitiatedAt
    processingMode
    partiallyAuthorized
  }
  protectionLevel
  preDisputeProgram
  remainingFileEvidenceStorage
}";
}
