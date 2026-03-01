# Simple To-Do List Application

## Overview
This is a lightweight desktop application built using C# and Windows Forms (.NET). It allows users to manage their daily tasks efficiently. The application automatically saves tasks to a local text file, ensuring that your data is not lost when you close the program, and remembers whether a task was marked as completed or pending.

## Features
* **Add Tasks:** Quickly add new tasks to your list. Prevents adding empty or duplicate tasks.
* **Delete Tasks:** Remove individual selected tasks.
* **Clear All:** Delete every task in the list with a single click (includes a safety confirmation prompt).
* **Clear Completed:** Easily clean up your list by deleting only the tasks you have checked off as completed.
* **Persistent Storage:** Tasks and their statuses (Checked/Unchecked) are automatically saved to a local `tasks.txt` file upon closing and reloaded when the app is launched.

## How It Works (Data Storage Logic)
The application handles data persistence using a straightforward formatting system within a standard text file (`tasks.txt`):

* `[1] Task Name` represents a **Completed** (checked) task.
* `[0] Task Name` represents a **Pending** (unchecked) task.

When the application loads, it parses this text file and populates the interface accordingly. When the form closes, it iterates through the list and overwrites the text file with the latest tasks and their current states.

## UI Components Required
If you are recreating this project from scratch, you will need to add the following controls to your `Form1` design view:

* **`txtTask`**: A `TextBox` for typing in new tasks.
* **`chkBoxTasks`**: A `CheckedListBox` to display the tasks and their checkboxes.
* **`btnAddTask`**: A `Button` to trigger adding the task.
* **`btnDeleteTask`**: A `Button` to delete the currently selected task.
* **`btnClearTasks`**: A `Button` to clear the entire list.
* **`btnClearCompletedTask`**: A `Button` to delete only the completed (checked) tasks. 

## Installation & Setup
1. Clone or download the repository.
2. Open the solution file (`.sln`) in Visual Studio.
3. Build the project to restore dependencies (if any).
4. Click **Start** (or press `F5`) to compile and run the application.

> **Note:** A `tasks.txt` file will be automatically generated in the executable's directory (`bin/Debug/` or `bin/Release/`) the first time you close the app with active tasks.

## Requirements
* Visual Studio (2022 or newer recommended)
* .NET Framework 
