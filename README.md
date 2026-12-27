# CET2007_Assignment
# Task & Project Tracker

A C# console application for small software teams to manage projects and tasks. Created for CET2007 System Design and Development.

**Status:** In Development

## Features 

- [ ] Create and view projects
- [ ] Create, view, edit and delete tasks
- [ ] Save and lod data (JSON)
- [ ] Log actions to a text file
- [ ] Search tasks
- [ ] sort tasks by priority or due date
- [ ] Overdue and upcoming report (CSV)
- [ ] Unit tests

## Design Patterns

- **Repositary:** keeps saving and loading separate from the main logic
- **Strategy:** lets the user switch between sorting methods
- **Singleton:** one shared logger for the whole application

## Diagrams

### Class Diagram
![Class diagram](docs/TaskTracker-ClassDiagram.drawio.png)

### Sequence diagram
![Sequence diagram](docs/SequenceDiagram.drawio.png)

## How to Run
```bash
dotnet run --project CET2007_Assignment
```
