# MUNICIPAL SERVICES APPLICATION

A comprehensive Windows Forms application for South African municipalities that enables citizens to report issues, browse local events, and track service requests. Part 2 introduces advanced data structures and smart recommendation systems.

---

## DESCRIPTION

Part 2 introduces:
- Advanced data structures
- Smart event recommendations
- Custom data structures: SmartEventRecommender and CircularBuffer
- Multiple data structure implementations (Stacks, Queues, HashSets, Dictionaries)
- Service request status tracking
- Enhanced navigation between all application modules

---

## PART 2 NEW FEATURES

- Local Events & Announcements with advanced data structures
- Smart Event Recommendations using custom algorithms
- Custom Data Structures: SmartEventRecommender and CircularBuffer
- Multiple Data Structure Implementations: Stacks, Queues, HashSets, Dictionaries
- Service Request Status tracking system
- Enhanced navigation between all application modules

---

## TECHNICAL FEATURES

### CORE FUNCTIONALITY
- Modern, responsive UI design with professional styling
- Multi-form navigation system with BaseForm inheritance
- Comprehensive input validation and error handling
- Real-time progress tracking with encouragement messages

### DATA STRUCTURES IMPLEMENTED
- Stacks: Browsing history tracking (LIFO)
- Queues: Upcoming events management (FIFO)
- HashSets: Unique category management
- Dictionaries: Efficient data lookup and storage
- Custom SmartEventRecommender: Advanced recommendation engine
- Custom CircularBuffer: Fixed-size recent items storage

### SMART RECOMMENDATION SYSTEM
- Weighted scoring algorithm combining frequency and recency
- Real-time adaptation to user behavior
- Trending categories based on recent activity
- Professional UI integration with live updates

---

## COMPILATION INSTRUCTIONS

1. Open Visual Studio 2019 or newer
2. Open `MunicipalServicesApp.sln` solution file
3. Ensure .NET Framework 4.8 is installed
4. Build Solution (Ctrl + Shift + B)
5. Run Application (F5)

---

## HOW TO USE

### MAIN MENU NAVIGATION
1. **REPORT ISSUES**: Access the issue reporting system (Part 1)
2. **LOCAL EVENTS & ANNOUNCEMENTS**: Browse and search municipal events
3. **SERVICE REQUEST STATUS**: Check status of submitted reports (Part 3 placeholder)
4. **EXIT**: Close the application

### LOCAL EVENTS MODULE
1. **SEARCH**: Enter keywords to find specific events
2. **BROWSE**: View all events in chronological order
3. **INTERACT**: Double-click events to view details and build recommendations
4. **DATA STRUCTURES DEMONSTRATION**
   - **Queue**: "Show Next Upcoming" — demonstrates FIFO behavior
   - **Stack**: "Browsing History" — demonstrates LIFO behavior
   - **Circular Buffer**: "View Recent" — shows fixed-size buffer
   - **Smart Recommendations**: Live updates based on user behavior

### EVENT INTERACTION FEATURES
- **Smart Search**: Records search patterns for recommendations
- **Event Viewing**: Tracks viewed events for personalized suggestions
- **Trending Analysis**: Identifies popular categories in real-time
- **Progress Tracking**: Monitors user engagement with the system

---

## CUSTOM DATA STRUCTURES

### SmartEventRecommender
- **Purpose**: Advanced event recommendation engine
- **Algorithm**: Weighted scoring (70% frequency + 30% recency)
- **Features**: Trending categories, user behavior analysis
- **Integration**: Seamlessly connected to search and view actions

### CircularBuffer
- **Purpose**: Efficient fixed-size storage for recent items
- **Capacity**: Configurable size (default: 5 items)
- **Behavior**: Automatically overwrites oldest items when full
- **Usage**: Tracks recently viewed events

---

## TECHNICAL ARCHITECTURE

### FOLDER STRUCTURE
MunicipalServicesApp/
├── CustomStructures/  # Custom data structures
│   ├── SmartEventRecommender.cs
│   └── CircularBuffer.cs
├── Forms/  # Application forms
│   ├── BaseForm.cs
│   ├── MainForm.cs
│   ├── LocalEventsForm.cs
│   ├── ServiceStatusForm.cs
│   └── ReportIssueForm.cs
├── Models/  # Data models
│   └── EventInfo.cs
└── Program.cs  # Application entry point

### DATA STRUCTURES DEMONSTRATED
- Stack<EventInfo>  — Browsing history (Last-In-First-Out)
- Queue<EventInfo>  — Upcoming events (First-In-First-Out)
- HashSet<string>  — Unique categories
- Dictionary<string, int>  — Category weights and preferences
- List<EventInfo>  — Event storage and management
- Custom CircularBuffer<EventInfo>  — Recent events tracking
- Custom SmartEventRecommender  — Intelligent recommendations

---

## VIDEO PRESENTATION REQUIREMENTS

- Duration: 3-5 minutes
- Content: Demonstrate custom data structures and their integration
- Focus: Show SmartEventRecommender and CircularBuffer functionality
- Demonstration: Live interaction with all data structure features

---

## SUBMISSION REQUIREMENTS

- Complete source code on GitHub
- Properly structured repository
- Demonstration video (3-5 minutes)
- Working application with all features
- Custom data structures implemented and documented

---

## TROUBLESHOOTING

- Build Errors: Ensure .NET Framework 4.8 is installed
- Navigation Issues: Check event handlers are properly wired
- Recommendation System: Interact with events to build data
- File Issues: Delete any duplicate .Designer.cs files

---

## SUPPORT

For technical support contact: ITDepartment@municipality.gov.za

---

**VERSION**: 2.0.0  
**PART 2 COMPLETION DATE**: 2025  
**.NET FRAMEWORK**: 4.8  
**DATA STRUCTURES**: 7+ Implemented (including 2 custom)