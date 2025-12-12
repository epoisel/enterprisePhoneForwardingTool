# Ten4 Phone Forward Automation System - Project Overview

## Project Summary
An automated phone forwarding management system for help desk agents to schedule and manage phone forwards across multiple clinic locations using the Ten4 phone system API. The application eliminates manual unforwarding tasks by automating scheduled removal of phone forwards.

## Problem Statement
Currently, help desk agents manually forward clinic phones via the Ten4 web interface and must wait on tickets in queue to unforward at specified times. This creates unnecessary manual overhead and potential for missed unforward requests.

## Solution
A web-based application with scheduled automation that:
- Allows agents to quickly set up phone forwards with destination numbers
- Automatically removes forwards at scheduled times
- Provides error handling and notifications for failed operations
- Maintains audit trail of all forward/unforward operations

---

## Technology Stack

### Frontend
- **Framework:** React 18+ with TypeScript
- **Build Tool:** Vite
- **State Management:** React Query (for server state) + Context API (for UI state)
- **UI Library:** Tailwind CSS + shadcn/ui components
- **Form Handling:** React Hook Form with Zod validation
- **Date/Time:** date-fns for date manipulation
- **HTTP Client:** Axios

### Backend
- **Framework:** ASP.NET Core 8.0 Web API
- **Language:** C# 12
- **Database:** SQL Server (for scheduling and audit logs)
- **ORM:** Entity Framework Core
- **Background Jobs:** Hangfire (for scheduled unforward operations)
- **API Integration:** HttpClient for Ten4 API calls
- **Logging:** Serilog
- **Authentication:** JWT tokens

### Infrastructure
- **Database:** SQL Server
- **Scheduling:** Hangfire with persistent storage
- **Notifications:** Email/SMS for error alerts
- **Monitoring:** Application Insights (optional)

---

## Core Features

### 1. Phone Forward Management
**User Workflow:**
1. Agent enters Oracle number for clinic site
2. System searches and displays matching Oracle records with phone numbers
3. Agent selects the correct Oracle entry
4. Agent selects phone/extension (if multiple exist)
5. Agent enters destination phone number for forward
6. Agent selects date and time for automatic unforward
7. System confirms forward creation and scheduled unforward

**Business Rules:**
- Validate Oracle numbers exist in Ten4 system
- Prevent forwarding phones that are already forwarded
- Require future date/time for unforward schedule
- Store forward destination number for reference
- Validate phone number formats

### 2. Scheduled Unforward Automation
- Background job processor checks for scheduled unforwards
- Executes Ten4 API call to remove forward at specified time
- Retries on failure (configurable retry policy)
- Logs all operations for audit trail
- Sends notifications on success/failure

### 3. Active Forwards Dashboard
- View all currently forwarded phones
- See scheduled unforward times
- Manually unforward if needed (override schedule)
- Filter by clinic/Oracle number
- Search by phone number or destination

### 4. Error Handling & Notifications
**Error Scenarios:**
- Forward operation fails
- Scheduled unforward fails
- API connection issues
- Invalid phone numbers or Oracle numbers
- Phone already forwarded to different number

**Notification Methods:**
- Email alerts to help desk team
- Dashboard notifications/badges
- Audit log entries
- Retry mechanism with exponential backoff

### 5. Audit Trail
- Log all forward operations (who, what, when)
- Log all unforward operations (manual and scheduled)
- Log all failures and retries
- Maintain history for compliance and troubleshooting

---

## Database Schema (Initial Design)

### Tables

#### PhoneForwards
- Id (PK)
- OracleNumber (string)
- OracleName (string)
- PhoneNumber (string)
- Extension (string, nullable)
- DestinationNumber (string)
- ForwardedAt (datetime)
- ForwardedBy (string - user email/name)
- ScheduledUnforwardAt (datetime)
- UnforwardedAt (datetime, nullable)
- Status (enum: Active, Completed, Failed, Cancelled)
- Ten4ForwardId (string, nullable - Ten4's internal ID)
- CreatedAt (datetime)
- UpdatedAt (datetime)

#### AuditLogs
- Id (PK)
- PhoneForwardId (FK)
- Action (enum: ForwardCreated, ForwardApplied, UnforwardScheduled, UnforwardCompleted, ForwardFailed, UnforwardFailed, ForwardCancelled)
- PerformedBy (string - user or "System")
- PerformedAt (datetime)
- Details (json - additional context)
- ErrorMessage (string, nullable)

#### ErrorNotifications
- Id (PK)
- PhoneForwardId (FK)
- ErrorType (enum)
- ErrorMessage (string)
- NotificationSent (bool)
- NotificationSentAt (datetime, nullable)
- ResolvedAt (datetime, nullable)
- ResolvedBy (string, nullable)
- CreatedAt (datetime)

---

## API Structure (Backend)

### Controllers

#### PhoneForwardsController
```
POST   /api/phone-forwards          - Create new phone forward
GET    /api/phone-forwards          - Get all active forwards (with filters)
GET    /api/phone-forwards/{id}     - Get specific forward details
DELETE /api/phone-forwards/{id}     - Manually cancel/unforward
PUT    /api/phone-forwards/{id}     - Update scheduled unforward time
```

#### OracleSearchController
```
GET    /api/oracle-search?number={oracleNumber}  - Search Oracle by number
GET    /api/oracle-search/{id}/phones            - Get phones for Oracle ID
```

#### AuditLogsController
```
GET    /api/audit-logs?forwardId={id}  - Get audit trail for forward
GET    /api/audit-logs                  - Get all audit logs (paginated)
```

#### NotificationsController
```
GET    /api/notifications              - Get unresolved error notifications
PUT    /api/notifications/{id}/resolve - Mark notification as resolved
```

### Background Jobs (Hangfire)

#### UnforwardScheduler
- Runs every minute
- Checks for forwards where `ScheduledUnforwardAt <= NOW AND Status = Active`
- Calls Ten4 API to remove forward
- Updates database status
- Sends notifications on failure
- Implements retry logic (3 attempts with exponential backoff)

---

## Frontend Structure

### Pages/Views
1. **Dashboard** - Active forwards overview
2. **Create Forward** - Multi-step wizard for setting up forwards
3. **Forward History** - Past forwards with audit trail
4. **Error Notifications** - Failed operations requiring attention
5. **Settings** - Configuration options

### Key Components
- **OracleSearch** - Search and select Oracle number
- **PhoneSelector** - Select phone/extension from available options
- **ForwardForm** - Input destination number and schedule
- **ActiveForwardsList** - Table of currently forwarded phones
- **NotificationBadge** - Alert icon for errors
- **AuditLogViewer** - Timeline view of operations

---

## Ten4 API Integration (Placeholder)

### Required API Endpoints (To Be Implemented)
```
GET    /api/v1/oracles?search={number}        - Search for Oracle entries
GET    /api/v1/oracles/{id}/phones            - Get phones for Oracle
POST   /api/v1/phones/{id}/forward            - Create phone forward
DELETE /api/v1/phones/{id}/forward            - Remove phone forward
GET    /api/v1/phones/{id}/forward-status     - Check forward status
```

### API Client (Backend)
- Create `Ten4ApiClient` service with HttpClient
- Implement retry policy with Polly
- Handle authentication (API key or OAuth)
- Mock responses for development until API access granted

---

## Security Considerations

### Authentication & Authorization
- JWT-based authentication for help desk agents
- Role-based access control (future: restrict by clinic/region)
- API key security for Ten4 API calls
- Audit all user actions

### Data Protection
- Encrypt sensitive data at rest (phone numbers, API keys)
- Use HTTPS for all communications
- Implement rate limiting to prevent abuse
- Sanitize all user inputs

### Error Handling
- Never expose internal errors to frontend
- Log detailed errors server-side
- Return generic error messages to users
- Implement circuit breaker for Ten4 API calls

---

## Development Phases

### Phase 1: Foundation (Current)
- [x] Project setup and structure
- [ ] Database schema and migrations
- [ ] Basic API controllers (CRUD)
- [ ] React app with routing
- [ ] Mock Ten4 API client

### Phase 2: Core Functionality
- [ ] Create forward workflow (frontend + backend)
- [ ] Oracle search integration
- [ ] Phone selection logic
- [ ] Schedule storage and validation
- [ ] Basic dashboard

### Phase 3: Automation
- [ ] Hangfire setup and configuration
- [ ] Scheduled unforward job
- [ ] Retry logic implementation
- [ ] Error notification system

### Phase 4: Production Readiness
- [ ] Ten4 API integration (once access granted)
- [ ] Comprehensive error handling
- [ ] Email/SMS notifications
- [ ] Audit log viewer
- [ ] Testing (unit + integration)
- [ ] Deployment configuration

### Phase 5: Enhancements
- [ ] Bulk forward operations
- [ ] Forward templates/presets
- [ ] Reporting and analytics
- [ ] Mobile responsive design
- [ ] Advanced filtering and search

---

## Deployment Considerations

### Environment Variables
- Database connection strings
- Ten4 API credentials
- SMTP settings for email notifications
- JWT signing keys
- Application URLs

### Monitoring
- Application performance monitoring
- Failed job alerts
- API error rate tracking
- Database performance
- User activity logs

### Backup & Recovery
- Regular database backups
- Failed job recovery mechanisms
- Manual override capabilities
- Rollback procedures

---

## Success Metrics
- Reduction in manual unforward tickets
- Average time to set up forward (should be < 2 minutes)
- Successful automated unforward rate (target: 99%+)
- Average resolution time for errors
- User adoption rate among help desk agents

---

## Open Questions / Future Decisions
1. Ten4 API authentication method
2. Ten4 API rate limits and quotas
3. Notification preferences (email vs. SMS vs. both)
4. User authentication method (AD integration vs. local accounts)
5. Multi-tenant considerations (separate clinics/organizations)
6. Forward duration limits or business rules
7. Phone number validation rules
8. Time zone handling for scheduled unforwards

---

## Next Steps
1. Set up development environment
2. Create React app with Vite + TypeScript
3. Create ASP.NET Core Web API project
4. Set up SQL Server database
5. Implement basic CRUD operations
6. Build mock Ten4 API client for development
7. Create first UI screens (Oracle search + Forward creation)

---

**Document Version:** 1.0  
**Last Updated:** December 12, 2025  
**Project Status:** Planning & Initial Setup

