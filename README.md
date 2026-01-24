# Chakveta's ATM Simulator

A clean, console-based ATM application written in C# to refresh and strengthen my programming skills after a period away from coding.  
The project simulates essential banking operations with proper input validation, object-oriented design, and persistent storage so that changes (PIN and balance) are retained between sessions.

## Key Features
- Secure PIN-based login with a 3-attempt limit
- View current account balance
- Deposit funds (positive amounts only)
- Withdraw funds (with sufficient balance check)
- Request a loan (range: 1,000 – 50,000 GEL, with confirmation step)
- Change PIN (requires verification of the old PIN)
- **Persistent storage**: PIN and balance are saved to a simple text file (`save.txt`) and automatically loaded on startup

## Technical Highlights & Improvements
- Refactored from a single-file prototype into a well-organized structure:
  - `Models/User.cs` for data representation
  - `Services/ATM.cs` for business logic and user interaction
- Applied core OOP principles: encapsulation, properties, constructors, and methods
- Replaced unsafe `int.Parse` with `int.TryParse` / `decimal.TryParse` for robust input handling
- Resolved property access issues by using `internal set` where appropriate
- Implemented basic file I/O for persistence (save after every change, load on initialization)
- Eliminated duplicate logic and improved code clarity and maintainability

## How to Run
1. Clone the repository:
   ```bash
   git clone https://github.com/yourusername/atm-simulator.git
