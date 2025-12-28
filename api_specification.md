# REST API Specification for InteractionResults Web Application

## Overview
This document defines the complete REST API specification for the web-based conversion of the InteractionResults Windows Forms application. All endpoints follow RESTful principles and return JSON responses.

## Base Configuration
- **Base URL**: `https://api.example.com/api`
- **API Version**: v1
- **Content-Type**: `application/json`
- **Authentication**: Bearer Token (JWT)
- **Response Format**: JSON with standard envelope

## Standard Response Format

### Success Response
```json
{
  "success": true,
  "data": { /* response data */ },
  "timestamp": "2025-12-28T10:30:00Z",
  "version": "1.0.0"
}
```

### Paginated Response
```json
{
  "success": true,
  "data": [ /* array of items */ ],
  "pagination": {
    "pageNumber": 1,
    "pageSize": 100,
    "totalCount": 5234,
    "totalPages": 53
  },
  "timestamp": "2025-12-28T10:30:00Z"
}
```

### Error Response
```json
{
  "success": false,
  "error": {
    "code": "INTERACTION_NOT_FOUND",
    "message": "The requested interaction does not exist",
    "details": { /* optional error details */ }
  },
  "timestamp": "2025-12-28T10:30:00Z"
}
```

---

## Authentication Endpoints

### POST /auth/login
**Description**: Authenticate user and receive JWT token

**Request**:
```json
{
  "username": "agent@company.com",
  "password": "securePassword123"
}
```

**Response** (200 OK):
```json
{
  "success": true,
  "data": {
    "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "refreshToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "expiresIn": 3600,
    "user": {
      "userId": 123,
      "username": "agent@company.com",
      "firstName": "John",
      "lastName": "Doe",
      "email": "john.doe@company.com"
    }
  }
}
```

**Error** (401 Unauthorized):
```json
{
  "success": false,
  "error": {
    "code": "INVALID_CREDENTIALS",
    "message": "Invalid username or password"
  }
}
```

---

### POST /auth/refresh
**Description**: Refresh expired access token using refresh token

**Request**:
```json
{
  "refreshToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

**Response** (200 OK):
```json
{
  "success": true,
  "data": {
    "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "expiresIn": 3600
  }
}
```

---

### POST /auth/logout
**Description**: Invalidate current session/token

**Request**: No body required

**Response** (200 OK):
```json
{
  "success": true,
  "data": {
    "message": "Successfully logged out"
  }
}
```

---

## User Endpoints

### GET /user/profile
**Description**: Get current logged-in user's profile information

**Authentication**: Required (Bearer Token)

**Response** (200 OK):
```json
{
  "success": true,
  "data": {
    "userId": 123,
    "username": "agent@company.com",
    "firstName": "John",
    "lastName": "Doe",
    "email": "john.doe@company.com",
    "siteId": 5,
    "serverId": 2,
    "department": "Customer Service",
    "role": "Quality Manager",
    "lastLoginTime": "2025-12-28T10:15:00Z"
  }
}
```

---

### GET /user/privileges
**Description**: Get all privileges assigned to the current user

**Authentication**: Required

**Query Parameters**:
- `includeDetails` (optional, boolean): Include privilege descriptions

**Response** (200 OK):
```json
{
  "success": true,
  "data": {
    "privileges": [
      "Play",
      "Preview",
      "EvaluateAgent",
      "EvaluateCustomer",
      "CreateCoaching",
      "CreateClip",
      "SaveEmailInteractions",
      "ViewTranscription",
      "AddBusinessData",
      "LockForLitigation",
      "ExtendRetention",
      "SendFraudPreventionAlert"
    ],
    "deniedPrivileges": [
      "AdministerUsers",
      "ManageSystemConfiguration"
    ]
  }
}
```

---

### GET /user/licenses
**Description**: Get all active licenses for the organization

**Authentication**: Required

**Response** (200 OK):
```json
{
  "success": true,
  "data": {
    "licenses": [
      {
        "featureId": "NBA_Clips",
        "featureName": "NBA Clips",
        "isActive": true,
        "expirationDate": "2026-12-31"
      },
      {
        "featureId": "NBA_Coaching",
        "featureName": "NBA Coaching",
        "isActive": true,
        "expirationDate": "2026-12-31"
      },
      {
        "featureId": "NBA_Evaluation",
        "featureName": "NBA Evaluation",
        "isActive": true,
        "expirationDate": "2026-12-31"
      },
      {
        "featureId": "NBA_NIF",
        "featureName": "NBA Feedback",
        "isActive": false,
        "expirationDate": "2024-12-31"
      }
    ]
  }
}
```

---

## Interactions Endpoints

### GET /interactions
**Description**: Get list of interactions with pagination and filtering

**Authentication**: Required

**Query Parameters**:
```
pageNumber: number (default: 1)
pageSize: number (default: 100, max: 100)
sortBy: string (default: "startTime")
sortOrder: "asc" | "desc" (default: "desc")
siteId: number (optional)
serverId: number (optional)
type: string (optional) - e.g., "VOICE", "CHAT", "EMAIL"
dateFrom: ISO8601 (optional)
dateTo: ISO8601 (optional)
search: string (optional) - free text search
```

**Response** (200 OK):
```json
{
  "success": true,
  "data": [
    {
      "interactionId": 54321,
      "startTime": "2025-12-28T09:15:00Z",
      "duration": 840,
      "initiatorUserId": 456,
      "firstName": "Jane",
      "lastName": "Smith",
      "formattedName": "Jane Smith",
      "systemScore": 85,
      "excitement": 4.2,
      "productivity": 3.8,
      "quality": 4.5,
      "siteId": 5,
      "serverId": 2,
      "type": "VOICE",
      "customerId": "CUST-12345",
      "qaDone": false,
      "taskId": null
    },
    {
      "interactionId": 54320,
      "startTime": "2025-12-28T08:45:00Z",
      "duration": 420,
      "initiatorUserId": 456,
      "firstName": "Jane",
      "lastName": "Smith",
      "formattedName": "Jane Smith",
      "systemScore": 92,
      "excitement": 4.8,
      "productivity": 4.3,
      "quality": 4.9,
      "siteId": 5,
      "serverId": 2,
      "type": "CHAT",
      "customerId": "CUST-54321",
      "qaDone": true,
      "taskId": 789
    }
  ],
  "pagination": {
    "pageNumber": 1,
    "pageSize": 100,
    "totalCount": 2847,
    "totalPages": 29
  }
}
```

---

### GET /interactions/:id
**Description**: Get detailed information about a specific interaction

**Authentication**: Required

**Path Parameters**:
- `id`: Interaction ID (number)

**Response** (200 OK):
```json
{
  "success": true,
  "data": {
    "interactionId": 54321,
    "startTime": "2025-12-28T09:15:00Z",
    "endTime": "2025-12-28T09:29:00Z",
    "duration": 840,
    "initiatorUserId": 456,
    "firstName": "Jane",
    "lastName": "Smith",
    "formattedName": "Jane Smith",
    "systemScore": 85,
    "excitement": 4.2,
    "productivity": 3.8,
    "quality": 4.5,
    "siteId": 5,
    "serverId": 2,
    "type": "VOICE",
    "customerId": "CUST-12345",
    "customerName": "John Customer",
    "ani": "+1234567890",
    "dnis": "+0987654321",
    "recordingPath": "\\\\server\\recordings\\2025-12-28\\54321.wav",
    "qaDone": false,
    "taskId": null,
    "fraudsterId": null,
    "fraudsterScore": null,
    "voicePrintId": null,
    "maxResponseTime": null,
    "averageResponseTime": null,
    "businessData": {
      "accountNumber": "ACC-98765",
      "productType": "Premium",
      "issueCategory": "Billing"
    }
  }
}
```

---

### POST /interactions/batch
**Description**: Get multiple interactions by IDs

**Authentication**: Required

**Request**:
```json
{
  "interactionIds": [54321, 54320, 54319]
}
```

**Response** (200 OK):
```json
{
  "success": true,
  "data": [ /* array of interaction objects */ ]
}
```

---

### PUT /interactions/:id
**Description**: Update interaction data

**Authentication**: Required

**Path Parameters**:
- `id`: Interaction ID

**Request**:
```json
{
  "customerId": "CUST-NEW-12345",
  "qaDone": true,
  "taskId": 789,
  "businessData": {
    "accountNumber": "ACC-NEW-98765",
    "notes": "Customer escalation handled"
  }
}
```

**Response** (200 OK):
```json
{
  "success": true,
  "data": { /* updated interaction object */ }
}
```

---

### DELETE /interactions/:id
**Description**: Delete an interaction (if permitted)

**Authentication**: Required

**Response** (200 OK):
```json
{
  "success": true,
  "data": {
    "message": "Interaction successfully deleted"
  }
}
```

---

## Search Endpoints

### POST /search/free-text
**Description**: Free-text search across interactions

**Authentication**: Required

**Request**:
```json
{
  "query": "billing issue",
  "pageNumber": 1,
  "pageSize": 50,
  "dateRange": {
    "from": "2025-12-01T00:00:00Z",
    "to": "2025-12-31T23:59:59Z"
  },
  "filters": {
    "siteId": 5,
    "type": "VOICE",
    "minScore": 80
  }
}
```

**Response** (200 OK):
```json
{
  "success": true,
  "data": [ /* array of matching interactions */ ],
  "pagination": {
    "pageNumber": 1,
    "pageSize": 50,
    "totalCount": 342,
    "totalPages": 7
  },
  "searchMetadata": {
    "executionTimeMs": 234,
    "wordsMatched": ["billing", "issue"]
  }
}
```

---

### POST /search/advanced
**Description**: Advanced query search with complex criteria

**Authentication**: Required

**Request**:
```json
{
  "criteria": {
    "and": [
      { "field": "type", "operator": "eq", "value": "VOICE" },
      { "field": "systemScore", "operator": "gte", "value": 85 },
      {
        "or": [
          { "field": "firstName", "operator": "contains", "value": "Jane" },
          { "field": "lastName", "operator": "contains", "value": "Smith" }
        ]
      },
      { "field": "startTime", "operator": "between", "value": ["2025-12-01", "2025-12-31"] }
    ]
  },
  "pageNumber": 1,
  "pageSize": 50
}
```

**Response** (200 OK):
```json
{
  "success": true,
  "data": [ /* array of matching interactions */ ],
  "pagination": { /* pagination info */ }
}
```

---

### GET /search/suggestions
**Description**: Get auto-complete suggestions for search

**Authentication**: Required

**Query Parameters**:
- `query`: Partial query string (required)
- `type`: Suggestion type - "freeText" | "customer" | "agent" (optional)

**Response** (200 OK):
```json
{
  "success": true,
  "data": {
    "suggestions": [
      { "text": "billing issue", "frequency": 234 },
      { "text": "billing department", "frequency": 167 },
      { "text": "billing inquiry", "frequency": 89 }
    ]
  }
}
```

---

### GET /search/saved
**Description**: Get user's saved searches

**Authentication**: Required

**Response** (200 OK):
```json
{
  "success": true,
  "data": [
    {
      "searchId": 1,
      "name": "High Priority Calls",
      "description": "All voice calls with score > 90",
      "criteria": { /* query criteria */ },
      "createdDate": "2025-12-15T10:00:00Z",
      "lastUsedDate": "2025-12-28T09:00:00Z",
      "resultsCount": 523
    },
    {
      "searchId": 2,
      "name": "Billing Issues",
      "description": "All interactions mentioning billing",
      "criteria": { /* query criteria */ },
      "createdDate": "2025-12-10T14:30:00Z",
      "lastUsedDate": "2025-12-27T16:00:00Z",
      "resultsCount": 891
    }
  ]
}
```

---

### POST /search/saved
**Description**: Save a new search

**Authentication**: Required

**Request**:
```json
{
  "name": "New Saved Search",
  "description": "Search description",
  "criteria": { /* query criteria */ }
}
```

**Response** (201 Created):
```json
{
  "success": true,
  "data": {
    "searchId": 3,
    "name": "New Saved Search",
    "description": "Search description",
    "createdDate": "2025-12-28T10:30:00Z"
  }
}
```

---

### DELETE /search/saved/:id
**Description**: Delete a saved search

**Authentication**: Required

**Response** (200 OK):
```json
{
  "success": true,
  "data": { "message": "Search deleted successfully" }
}
```

---

## Evaluation Endpoints

### POST /evaluations
**Description**: Create a new evaluation for an interaction

**Authentication**: Required

**Request**:
```json
{
  "interactionId": 54321,
  "evaluatorId": 123,
  "formId": 5,
  "scores": {
    "customer_service": 4.5,
    "product_knowledge": 4.0,
    "professionalism": 4.8,
    "resolution": 4.2
  },
  "comments": "Good call, could improve on hold time",
  "categoryId": 3
}
```

**Response** (201 Created):
```json
{
  "success": true,
  "data": {
    "evaluationId": 9876,
    "interactionId": 54321,
    "evaluatorId": 123,
    "evaluationDate": "2025-12-28T10:30:00Z",
    "overallScore": 4.375,
    "status": "COMPLETED"
  }
}
```

---

### GET /evaluations/:interactionId
**Description**: Get all evaluations for an interaction

**Authentication**: Required

**Query Parameters**:
- `includeDetails` (optional, boolean): Include full evaluation details

**Response** (200 OK):
```json
{
  "success": true,
  "data": [
    {
      "evaluationId": 9876,
      "interactionId": 54321,
      "evaluatorId": 123,
      "evaluatorName": "John Manager",
      "evaluationDate": "2025-12-28T10:30:00Z",
      "formId": 5,
      "formName": "Customer Service Evaluation",
      "overallScore": 4.375,
      "status": "COMPLETED",
      "comments": "Good call, could improve on hold time",
      "scores": {
        "customer_service": 4.5,
        "product_knowledge": 4.0,
        "professionalism": 4.8,
        "resolution": 4.2
      }
    }
  ]
}
```

---

### PUT /evaluations/:id
**Description**: Update an evaluation

**Authentication**: Required

**Request**:
```json
{
  "scores": { /* updated scores */ },
  "comments": "Updated comments",
  "status": "IN_REVIEW"
}
```

**Response** (200 OK):
```json
{
  "success": true,
  "data": { /* updated evaluation object */ }
}
```

---

### DELETE /evaluations/:id
**Description**: Delete an evaluation

**Authentication**: Required

**Response** (200 OK):
```json
{
  "success": true,
  "data": { "message": "Evaluation deleted" }
}
```

---

## Coaching Endpoints

### POST /coaching
**Description**: Create a new coaching package

**Authentication**: Required

**Request**:
```json
{
  "interactionId": 54321,
  "creatorId": 123,
  "title": "Call Handling Coaching",
  "description": "Coaching focused on hold time management",
  "evaluationId": 9876,
  "coachingPoints": [
    {
      "timestamp": 120,
      "category": "Hold Time",
      "observation": "Customer was on hold for 2 minutes",
      "suggestion": "Try to minimize hold time or provide updates"
    }
  ],
  "assignedTo": [456, 789],
  "dueDate": "2026-01-10"
}
```

**Response** (201 Created):
```json
{
  "success": true,
  "data": {
    "coachingId": 111,
    "interactionId": 54321,
    "title": "Call Handling Coaching",
    "createdDate": "2025-12-28T10:30:00Z",
    "status": "ACTIVE"
  }
}
```

---

### GET /coaching/:id
**Description**: Get coaching package details

**Authentication**: Required

**Response** (200 OK):
```json
{
  "success": true,
  "data": {
    "coachingId": 111,
    "interactionId": 54321,
    "creatorId": 123,
    "creatorName": "John Manager",
    "title": "Call Handling Coaching",
    "description": "Coaching focused on hold time management",
    "evaluationId": 9876,
    "createdDate": "2025-12-28T10:30:00Z",
    "dueDate": "2026-01-10",
    "status": "ACTIVE",
    "coachingPoints": [ /* array of coaching points */ ],
    "assignedTo": [
      { "userId": 456, "name": "Agent Name", "acknowledged": true }
    ]
  }
}
```

---

### POST /coaching/:id/acknowledge
**Description**: Agent acknowledges coaching package

**Authentication**: Required

**Request**:
```json
{
  "acknowledgmentDate": "2025-12-28T14:00:00Z",
  "notes": "Understood, will work on this"
}
```

**Response** (200 OK):
```json
{
  "success": true,
  "data": {
    "coachingId": 111,
    "acknowledgedBy": 456,
    "acknowledgedDate": "2025-12-28T14:00:00Z"
  }
}
```

---

## Clips Endpoints

### POST /clips
**Description**: Create a clip from an interaction

**Authentication**: Required

**Request**:
```json
{
  "interactionId": 54321,
  "creatorId": 123,
  "title": "Best Practice Call",
  "description": "Excellent example of customer service",
  "startTime": 30,
  "endTime": 300,
  "tags": ["best-practice", "customer-service"],
  "visibility": "PRIVATE",
  "sharedWith": [456, 789]
}
```

**Response** (201 Created):
```json
{
  "success": true,
  "data": {
    "clipId": 222,
    "interactionId": 54321,
    "title": "Best Practice Call",
    "createdDate": "2025-12-28T10:30:00Z",
    "duration": 270,
    "clipPath": "\\\\server\\clips\\2025-12-28\\222.wav"
  }
}
```

---

### GET /clips/:id
**Description**: Get clip details

**Authentication**: Required

**Response** (200 OK):
```json
{
  "success": true,
  "data": {
    "clipId": 222,
    "interactionId": 54321,
    "title": "Best Practice Call",
    "description": "Excellent example of customer service",
    "creatorId": 123,
    "creatorName": "John Manager",
    "createdDate": "2025-12-28T10:30:00Z",
    "duration": 270,
    "startTime": 30,
    "endTime": 300,
    "tags": ["best-practice", "customer-service"],
    "visibility": "PRIVATE",
    "viewCount": 5,
    "downloadCount": 2
  }
}
```

---

## Business Data Endpoints

### POST /business-data
**Description**: Add or update business data for an interaction

**Authentication**: Required

**Request**:
```json
{
  "interactionId": 54321,
  "data": {
    "accountNumber": "ACC-98765",
    "productType": "Premium",
    "issueCategory": "Billing",
    "resolutionType": "Refund Issued",
    "customField1": "Value1",
    "customField2": "Value2"
  }
}
```

**Response** (200 OK):
```json
{
  "success": true,
  "data": {
    "businessDataId": 333,
    "interactionId": 54321,
    "createdDate": "2025-12-28T10:30:00Z",
    "lastModifiedDate": "2025-12-28T10:30:00Z"
  }
}
```

---

### GET /business-data/:interactionId
**Description**: Get business data for an interaction

**Authentication**: Required

**Response** (200 OK):
```json
{
  "success": true,
  "data": {
    "businessDataId": 333,
    "interactionId": 54321,
    "data": {
      "accountNumber": "ACC-98765",
      "productType": "Premium",
      "issueCategory": "Billing",
      "resolutionType": "Refund Issued",
      "customField1": "Value1"
    },
    "createdDate": "2025-12-28T10:30:00Z",
    "createdBy": 456,
    "lastModifiedDate": "2025-12-28T11:00:00Z",
    "lastModifiedBy": 123
  }
}
```

---

## Fraud Prevention Endpoints

### POST /fraud-alerts
**Description**: Send manual fraud prevention alert

**Authentication**: Required

**Request**:
```json
{
  "interactionId": 54321,
  "creatorId": 123,
  "fraudsterId": "FRAUDSTER-789",
  "voicePrintId": "VP-456",
  "score": 95,
  "category": "Known Fraudster",
  "description": "Voice pattern matches known fraudster profile",
  "recommendedAction": "Call transfer to fraud investigation"
}
```

**Response** (201 Created):
```json
{
  "success": true,
  "data": {
    "alertId": 444,
    "interactionId": 54321,
    "fraudsterId": "FRAUDSTER-789",
    "score": 95,
    "createdDate": "2025-12-28T10:30:00Z",
    "status": "OPEN"
  }
}
```

---

### GET /fraud-alerts
**Description**: Get fraud alerts (with filtering)

**Authentication**: Required

**Query Parameters**:
- `pageNumber`: Page number (default: 1)
- `pageSize`: Page size (default: 50)
- `status`: "OPEN" | "RESOLVED" | "DISMISSED"
- `scoreMin`: Minimum score
- `scoreMax`: Maximum score
- `dateFrom`: ISO8601
- `dateTo`: ISO8601

**Response** (200 OK):
```json
{
  "success": true,
  "data": [ /* array of fraud alerts */ ],
  "pagination": { /* pagination info */ }
}
```

---

### PUT /fraud-alerts/:id
**Description**: Update fraud alert status

**Authentication**: Required

**Request**:
```json
{
  "status": "RESOLVED",
  "resolutionNotes": "Investigated and confirmed fraudulent activity",
  "actionTaken": "Account suspended"
}
```

**Response** (200 OK):
```json
{
  "success": true,
  "data": {
    "alertId": 444,
    "status": "RESOLVED",
    "resolvedDate": "2025-12-28T14:00:00Z",
    "resolvedBy": 123
  }
}
```

---

## Litigation Hold Endpoints

### POST /litigation-hold
**Description**: Place interaction on litigation hold

**Authentication**: Required (requires LockForLitigation privilege)

**Request**:
```json
{
  "interactionIds": [54321, 54320, 54319],
  "reason": "Legal case #2025-12345",
  "caseNumber": "2025-12345",
  "requesterName": "Legal Department"
}
```

**Response** (201 Created):
```json
{
  "success": true,
  "data": {
    "holdId": 555,
    "interactionCount": 3,
    "createdDate": "2025-12-28T10:30:00Z",
    "status": "ACTIVE"
  }
}
```

---

### GET /litigation-hold
**Description**: Get litigation holds

**Authentication**: Required

**Query Parameters**:
- `status`: "ACTIVE" | "RELEASED" | "ALL"
- `pageNumber`: Page number
- `pageSize`: Page size

**Response** (200 OK):
```json
{
  "success": true,
  "data": [
    {
      "holdId": 555,
      "reason": "Legal case #2025-12345",
      "caseNumber": "2025-12345",
      "createdDate": "2025-12-28T10:30:00Z",
      "createdBy": 123,
      "status": "ACTIVE",
      "interactionCount": 3
    }
  ]
}
```

---

### PUT /litigation-hold/:id
**Description**: Release litigation hold

**Authentication**: Required

**Request**:
```json
{
  "status": "RELEASED",
  "releaseReason": "Case settled"
}
```

**Response** (200 OK):
```json
{
  "success": true,
  "data": {
    "holdId": 555,
    "status": "RELEASED",
    "releasedDate": "2025-12-28T14:00:00Z"
  }
}
```

---

## Transcription Endpoints

### GET /transcriptions/:interactionId
**Description**: Get transcription for an interaction

**Authentication**: Required (requires ViewTranscription privilege)

**Query Parameters**:
- `format`: "text" | "detailed" | "json" (default: "detailed")

**Response** (200 OK):
```json
{
  "success": true,
  "data": {
    "interactionId": 54321,
    "language": "en-US",
    "confidence": 0.94,
    "segments": [
      {
        "timestamp": 0,
        "speaker": "Agent",
        "text": "Thank you for calling, how can I help you today?",
        "confidence": 0.98,
        "keywords": ["help", "calling"]
      },
      {
        "timestamp": 3,
        "speaker": "Customer",
        "text": "I have a billing issue",
        "confidence": 0.95,
        "keywords": ["billing", "issue"]
      }
    ]
  }
}
```

---

### POST /transcriptions/:interactionId/analyze
**Description**: Analyze transcription for specific criteria

**Authentication**: Required

**Request**:
```json
{
  "analysisType": "sentiment",
  "keywords": ["billing", "complaint", "refund"],
  "detectLanguageShifts": true
}
```

**Response** (200 OK):
```json
{
  "success": true,
  "data": {
    "interactionId": 54321,
    "sentiment": "MIXED",
    "agentSentiment": "POSITIVE",
    "customerSentiment": "NEGATIVE",
    "keywordsFound": ["billing", "complaint"],
    "emotionalShifts": [
      { "timestamp": 45, "from": "NEUTRAL", "to": "FRUSTRATED" }
    ]
  }
}
```

---

## Task & Flag Endpoints

### POST /interactions/:id/task-flag
**Description**: Set task flag on interaction

**Authentication**: Required

**Request**:
```json
{
  "taskId": 789,
  "category": "FOLLOW_UP",
  "priority": "HIGH",
  "dueDate": "2025-12-31",
  "notes": "Needs follow up call"
}
```

**Response** (201 Created):
```json
{
  "success": true,
  "data": {
    "flagId": 666,
    "interactionId": 54321,
    "taskId": 789,
    "category": "FOLLOW_UP",
    "createdDate": "2025-12-28T10:30:00Z"
  }
}
```

---

### DELETE /interactions/:id/task-flag/:flagId
**Description**: Remove task flag from interaction

**Authentication**: Required

**Response** (200 OK):
```json
{
  "success": true,
  "data": { "message": "Task flag removed" }
}
```

---

### POST /interactions/:id/user-flag
**Description**: Add user flag (color-coded)

**Authentication**: Required

**Request**:
```json
{
  "flagColor": "RED",
  "reason": "Escalated case"
}
```

**Response** (201 Created):
```json
{
  "success": true,
  "data": {
    "userFlagId": 777,
    "interactionId": 54321,
    "flagColor": "RED",
    "createdDate": "2025-12-28T10:30:00Z"
  }
}
```

---

### DELETE /interactions/:id/user-flag/:flagId
**Description**: Remove user flag

**Authentication**: Required

**Response** (200 OK):
```json
{
  "success": true,
  "data": { "message": "User flag removed" }
}
```

---

## Retention Management Endpoints

### POST /retention/extend
**Description**: Extend data retention for interactions

**Authentication**: Required (requires ExtendRetention privilege)

**Request**:
```json
{
  "interactionIds": [54321, 54320],
  "extendToDate": "2026-12-31",
  "reason": "Customer dispute investigation"
}
```

**Response** (201 Created):
```json
{
  "success": true,
  "data": {
    "requestId": 888,
    "interactionCount": 2,
    "extendToDate": "2026-12-31",
    "createdDate": "2025-12-28T10:30:00Z",
    "status": "APPROVED"
  }
}
```

---

### GET /retention/requests
**Description**: Get retention extension requests

**Authentication**: Required

**Response** (200 OK):
```json
{
  "success": true,
  "data": [
    {
      "requestId": 888,
      "interactionCount": 2,
      "extendToDate": "2026-12-31",
      "reason": "Customer dispute investigation",
      "createdDate": "2025-12-28T10:30:00Z",
      "createdBy": 123,
      "status": "APPROVED"
    }
  ]
}
```

---

## Enrollment Endpoints

### POST /enrollment/confirm
**Description**: Confirm enrollment status for interactions

**Authentication**: Required

**Request**:
```json
{
  "interactionIds": [54321, 54320],
  "status": "CONFIRMED",
  "confirmationType": "VOICE_VERIFIED"
}
```

**Response** (200 OK):
```json
{
  "success": true,
  "data": {
    "confirmedCount": 2,
    "confirmationDate": "2025-12-28T10:30:00Z"
  }
}
```

---

### POST /enrollment/reject
**Description**: Reject enrollment status for interactions

**Authentication**: Required

**Request**:
```json
{
  "interactionIds": [54321],
  "reason": "Voice quality too low",
  "notes": "Customer background noise"
}
```

**Response** (200 OK):
```json
{
  "success": true,
  "data": {
    "rejectedCount": 1,
    "rejectionDate": "2025-12-28T10:30:00Z"
  }
}
```

---

## Export Endpoints

### POST /export/interactions
**Description**: Export interactions to file

**Authentication**: Required

**Request**:
```json
{
  "interactionIds": [54321, 54320, 54319],
  "format": "CSV",
  "includeColumns": ["id", "startTime", "duration", "agent", "score"],
  "fileName": "interactions_export_2025-12-28"
}
```

**Response** (200 OK):
```json
{
  "success": true,
  "data": {
    "exportId": 999,
    "fileName": "interactions_export_2025-12-28.csv",
    "fileSize": 256000,
    "downloadUrl": "/api/exports/999/download",
    "expiresIn": 3600
  }
}
```

---

### GET /exports/:id/download
**Description**: Download exported file

**Authentication**: Required

**Response**: Binary file (CSV, Excel, PDF, etc.)

---

## Chart/Analytics Endpoints

### POST /analytics/interactions
**Description**: Get analytics data for chart visualization

**Authentication**: Required

**Request**:
```json
{
  "chartType": "SCATTER",
  "dataPoints": ["systemScore", "duration"],
  "filters": {
    "dateRange": ["2025-12-01", "2025-12-31"],
    "type": "VOICE"
  },
  "groupBy": null
}
```

**Response** (200 OK):
```json
{
  "success": true,
  "data": {
    "dataPoints": [
      { "x": 85, "y": 420, "label": "54321" },
      { "x": 92, "y": 240, "label": "54320" },
      { "x": 78, "y": 600, "label": "54319" }
    ],
    "summary": {
      "totalRecords": 1250,
      "averageScore": 85.3,
      "averageDuration": 385
    }
  }
}
```

---

## Error Codes

### Standard Error Codes
| Code | Status | Description |
|------|--------|-------------|
| `UNAUTHORIZED` | 401 | User not authenticated |
| `FORBIDDEN` | 403 | User lacks required privileges |
| `INTERACTION_NOT_FOUND` | 404 | Interaction doesn't exist |
| `INVALID_REQUEST` | 400 | Invalid request format |
| `VALIDATION_ERROR` | 400 | Validation failed |
| `DUPLICATE_ENTRY` | 409 | Duplicate record exists |
| `PRIVILEGE_REQUIRED` | 403 | Specific privilege required |
| `LICENSE_REQUIRED` | 403 | Required license not active |
| `INTERNAL_ERROR` | 500 | Server error |
| `SERVICE_UNAVAILABLE` | 503 | Service temporarily unavailable |

---

## Rate Limiting

### Rate Limit Headers
- `X-RateLimit-Limit`: Requests per window (e.g., 1000)
- `X-RateLimit-Remaining`: Remaining requests
- `X-RateLimit-Reset`: Unix timestamp when limit resets

### Rate Limit Tiers
- **Standard Users**: 1000 requests/hour
- **Premium Users**: 5000 requests/hour
- **Service Accounts**: 10000 requests/hour

### Response (429 Too Many Requests)
```json
{
  "success": false,
  "error": {
    "code": "RATE_LIMIT_EXCEEDED",
    "message": "Rate limit exceeded",
    "retryAfter": 3600
  }
}
```

---

## Pagination Standards

All paginated endpoints support:
- `pageNumber` (default: 1, minimum: 1)
- `pageSize` (default: 50, maximum: 100)
- `sortBy` (default: varies by endpoint)
- `sortOrder` (asc | desc, default: desc)

Response includes:
```json
"pagination": {
  "pageNumber": 1,
  "pageSize": 50,
  "totalCount": 5234,
  "totalPages": 105,
  "hasNextPage": true,
  "hasPreviousPage": false
}
```

---

## Filtering Standards

Common filter operators:
- `eq` - Equals
- `neq` - Not equals
- `gt` - Greater than
- `gte` - Greater than or equal
- `lt` - Less than
- `lte` - Less than or equal
- `contains` - String contains
- `startsWith` - String starts with
- `endsWith` - String ends with
- `in` - In array
- `between` - Between two values

---

## Common Query Parameters

All endpoints support optional:
- `includeMetadata` (boolean) - Include metadata in response
- `language` (string) - Response language (en, es, fr, etc.)
- `timezone` (string) - Timezone for datetime formatting

---

## Authentication Header Format

```
Authorization: Bearer <JWT_TOKEN>
```

## Example cURL Requests

### Login
```bash
curl -X POST https://api.example.com/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"user@example.com","password":"password"}'
```

### Get Interactions
```bash
curl -X GET "https://api.example.com/api/interactions?pageNumber=1&pageSize=50&siteId=5" \
  -H "Authorization: Bearer <token>"
```

### Create Evaluation
```bash
curl -X POST https://api.example.com/api/evaluations \
  -H "Authorization: Bearer <token>" \
  -H "Content-Type: application/json" \
  -d '{"interactionId":54321,"evaluatorId":123,"scores":{"customer_service":4.5}}'
```

---

## Version History

| Version | Date | Changes |
|---------|------|---------|
| 1.0.0 | 2025-12-28 | Initial API specification |

---

## Support & Contact

- **API Documentation**: https://api.example.com/docs
- **Issues & Bugs**: support@company.com
- **Feature Requests**: product@company.com
