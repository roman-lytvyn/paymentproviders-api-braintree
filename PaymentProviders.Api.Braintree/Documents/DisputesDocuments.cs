namespace PaymentProviders.Api.Braintree.Documents;

internal static class DisputesDocuments
{
	public const string AcceptDispute = "mutation AcceptDispute($input: AcceptDisputeInput!) { acceptDispute(input: $input)";

	public const string AcceptDisputeSelection =
		@"clientMutationId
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

	public const string FinalizeDispute = "mutation FinalizeDispute($input: FinalizeDisputeInput!) { finalizeDispute(input: $input)";

	public const string FinalizeDisputeSelection =
		@"clientMutationId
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

	public const string CreateDisputeTextEvidence = "mutation CreateDisputeTextEvidence($input: CreateDisputeTextEvidenceInput!) { createDisputeTextEvidence(input: $input)";

	public const string CreateDisputeTextEvidenceSelection =
		@"clientMutationId
evidence {
  id
  legacyId
  createdAt
  sentToProcessorAt
  content
  category
}";

	public const string DeleteDisputeEvidence = "mutation DeleteDisputeEvidence($input: DeleteDisputeEvidenceInput!) { deleteDisputeEvidence(input: $input)";

	public const string DeleteDisputeEvidenceSelection =
		@"clientMutationId";

	public const string SubmitDisputeFeedback = "mutation SubmitDisputeFeedback($input: SubmitDisputeFeedbackInput!) { submitDisputeFeedback(input: $input)";

	public const string SubmitDisputeFeedbackSelection =
		@"clientMutationId";

	public const string Disputes = "query Disputes($input: DisputeSearchInput!, $first: Int, $after: String) { disputes(input: $input, first: $first, after: $after)";

	public const string DisputesSelection =
		@"edges {
  cursor
  node {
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
  }
}
pageInfo {
  hasNextPage
  hasPreviousPage
  startCursor
  endCursor
}";
}
