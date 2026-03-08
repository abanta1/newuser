# User Folder Provisioning System

> An automated VB.NET tool for bulk-provisioning network directories and managing NTFS permissions.

[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
[![Build Status](https://img.shields.io/badge/build-passing-brightgreen.svg)](https://github.com/username/projectname/actions)

## 📖 About

This tool was designed for system administrators to automate the creation of user home directories on network shares. It handles the three-step process of creating the folder, setting granular NTFS permissions (ACLs) using cacls, and assigning ownership to the end-user via an embedded utility.

## ✨ Key Features

*   **Bulk Provisioning:** Combines directory creation and permission setting into one action.
*   **Permission Hardening:** Grants specific Full Control rights to both the user and service accounts.
*   **Ownership Verification:** Automatically checks the resulting ```NTAccount``` owner after the process completes.

## 🛠️ Tech Stack

*   **Language:** VB.NET (Visual Studio 2005/2008 era)
*   **Framework:** .NET Framework 2.0+
*   **Tools:** Integrated ```cacls.exe``` and legacy ```Own.exe``` helper

## 🚀 Getting Started

Follow these instructions to get a local copy of the project up and running.

### Prerequisites

*   .NET Framework 2.0 or higher.
*   Network permissions to manage target storage shares.

### Installation

1.  Clone the repository
    ```sh
    git clone https://github.com/abanta1/newuser.git
    ```
2.  Navigate to the project directory
    ```sh
    cd NewUser
    ```
3.  Open ```NewUser.vbproj``` in the .NET IDE.
    
4.  Go to ```File > Make NewUser.exe```
    
## 💡 Usage

Run NewUser.exe. Enter username and File Server share information. Click Create.