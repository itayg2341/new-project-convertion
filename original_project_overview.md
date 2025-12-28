# InteractionResults Project Overview

This is a C# Windows Forms application for managing and analyzing interactions (calls, chats, emails, etc.). 

## Project Description

**InteractionResults** is part of the NBA (Next Best Action) Client - a contact center quality management and analytics system by NiceApplications. It's a sophisticated Windows Forms UI component that displays and manages interaction records (customer interactions like calls, emails, chats, video sessions, etc.).

## Key Features

### 1. Interaction Management
- Displays interactions in a grid view with filtering and searching capabilities
- Supports pagination with a maximum of 100 interactions per request

### 2. Multiple Interaction Types
- Voice calls
- Screen sharing
- Video
- Chat
- Email
- SMS
- Web interactions
- Email (original/forwarded)
- Verbatim recordings

### 3. Quality Management Tools
- **Play/Preview** - Play back recorded interactions
- **Evaluation** - Evaluate agent or customer performance
- **Coaching** - Create coaching packages and training materials
- **Quality Assurance** - Mark interactions for QM review
- **Clip Creation** - Generate clips from interactions
- **Business Data** - Add and track business-related data

### 4. Advanced Analysis
- **Evaluation Forms** - Comprehensive evaluation framework
- **Feedback System** - View customer feedback and ratings (Fizzback integration)
- **Transcription Viewing** - STT (Speech-to-Text) analysis
- **Chat Metrics** - Response time analysis (max and average response times)
- **Fraud Prevention** - Manual fraud prevention alerts and anomaly detection
- **Investigations** - Investigation task management and flagging
- **Performance Metrics** - System scores, excitement, productivity, and quality ratings

### 5. Administration Features
- **User Privileges** - Role-based access control with extensive privilege system
- **Licensing Control** - Feature enablement based on license type
  - NBA Clips
  - NBA Coaching (including NPM coaching)
  - NBA Evaluation
  - NBA NIF (Feedback)
  - NBA Transcription
  - Fraud Prevention
  - Enrollment Services
- **Litigation Hold** - Legal compliance and data retention management
- **Task Flagging** - Categorize and manage interactions with task flags
- **Retention Management** - Extend and manage data retention policies
- **Enrollment Status** - Confirm or reject enrollment status for interactions

### 6. Search & Filtering
- **Free-text Search** - Search within interaction content with keyword matching
- **Advanced Query Builder** - Complex filtering and search criteria
- **Chart Visualizations** - Multiple view types:
  - Scatter plots
  - Time-based views
  - Duration analysis
  - Quantity/volume analysis

### 7. Additional Capabilities
- **Email Operations** - Send, save, and retrieve email interactions
- **Related Calls** - Show related interactions in call chains
- **App Launcher Link** - Generate links for external application access
- **Context Menu Operations** - Rich right-click menu with multiple actions
- **User Flags** - Color-coded flagging system (red, blue, green, yellow, orange, purple)
- **Preview** - Quick preview of interactions before full playback
- **Manager Approval** - Required manager approval workflow support

## Architecture

### Technology Stack
- **Framework** - Windows Forms (.NET)
- **UI Controls** - DevExpress controls and custom styled components
- **Data Access** - SQL Server databases
- **Serialization** - Newtonsoft.Json for JSON handling

### Database Schema
- **Primary Database** - nice_interactions
  - Tables: tblInteractionXX, tblContactXX, tblTextInteractionXX, tblInteractionsPublicFlagsXX, tblReservedXX, tblFbkSurveyResultXX
- **Additional Databases**:
  - nice_ca (Enrollment and Fraud Prevention)
  - Related qualification and scoring databases

### Component Hierarchy
- Inherits from `SharedInteractionResults` base class
- Implements extensive privilege checking and license validation
- Integrates with multiple enterprise plugins

### Key Namespaces
- NiceApplications.NBAClient.InteractionQuery - Main namespace
- NiceApplications.UnifiedQuery - Unified query framework
- NiceApplications.DevExpressControls - Custom DevExpress extensions
- NiceApplications.WinControls - Styled Windows Forms controls
- NiceApplications.NotificationService - Notification system
- NiceApplications.Investigations - Investigation framework

## Column Definitions

The interaction grid displays the following columns:
- **Interaction ID** - Unique identifier
- **Start Time** - GMT interaction start time
- **Duration** - Interaction length
- **Initiator User ID** - User who initiated the interaction
- **First Name / Last Name** - Agent information
- **Formatted Name** - Display name
- **System Score** - Automated scoring
- **Excitement** - Customer sentiment metric
- **Productivity** - Agent productivity metric
- **Quality** - Quality assessment metric
- **Site ID** - Site/location identifier
- **Server ID** - Server identifier
- **Type** - Interaction type (voice, chat, email, etc.)
- **Customer ID** - Customer identifier (with "Unknown" fallback)

## User Privileges and Roles

The system implements granular privilege control including:
- Play interactions
- Preview interactions
- Analyze on demand
- Evaluate agents/customers
- Create coaching materials
- Save and send email interactions
- View transcriptions
- Create clips
- Mark as QM
- Add business data
- Manage litigation holds
- Extend retention
- Add fraud prevention alerts
- Manage enrollment status
- And many more...

## Integration Points

- **Coaching Tool** - Integration with coaching package creation
- **Evaluation Forms** - Integration with evaluation framework
- **Playback System** - Integration with recording playback
- **System Administrator** - Integration with system configuration
- **Communication Layer** - Network communication infrastructure
- **Query Client** - Integration with advanced query tools

This project is a critical component of the NBA suite, providing enterprise-grade contact center analytics and quality management capabilities.
