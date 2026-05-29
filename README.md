# CyberGuard Bot - README

## Overview

CyberGuard Bot is a cybersecurity awareness chatbot developed in C# using Windows Forms. The application helps users learn about online safety through interactive conversations about passwords, phishing, scams, privacy, malware, and safe browsing.

The chatbot includes:

* A graphical user interface (GUI)
* Voice greeting functionality
* Keyword recognition
* Random cybersecurity tips
* Conversation flow handling
* Memory and recall
* Sentiment detection
* Error handling
* Object-Oriented Programming principles

---

# Features

## 1. GUI Interface

The chatbot uses a modern Windows Forms interface with:

* Dark cybersecurity theme
* Chat display area
* Input textbox
* Send button
* User information panel
* Memory tracking panel
* Quick topics section

---

## 2. Voice Greeting

When the application launches, a WAV audio greeting automatically plays.

Example greeting:

```text
Hello! Welcome to the Cybersecurity Awareness Bot.
I'm here to help you stay safe online.
```

The project uses:

```csharp
System.Media.SoundPlayer
```

to play the audio file.

---

## 3. Keyword Recognition

The chatbot recognises cybersecurity-related keywords such as:

* Password
* Privacy
* Phishing
* Scam
* Malware
* Safe Browsing

Example:

```text
User: Tell me about password safety

Bot: Use strong passwords with letters, numbers, and symbols.
```

---

## 4. Random Responses

The chatbot randomly selects responses from a list to keep conversations engaging.

Example:

```text
User: Give me a phishing tip

Bot: Always verify the sender email address.
```

or

```text
Bot: Avoid downloading unknown email attachments.
```

---

## 5. Conversation Flow

The chatbot continues conversations naturally using follow-up prompts such as:

* "another tip"
* "tell me more"
* "explain more"

Example:

```text
User: Give me another tip

Bot: Here is another tip:
Avoid public WiFi for sensitive transactions.
```

---

## 6. Memory and Recall

The chatbot stores:

* User name
* Favourite cybersecurity topic
* Last discussed topic

Example:

```text
User: I'm interested in privacy

Bot: Great! I'll remember that privacy is your favourite topic.
```

Later:

```text
Bot: Since you are interested in Privacy, this advice may help you even more.
```

---

## 7. Sentiment Detection

The chatbot detects basic sentiments including:

* Worried
* Curious
* Frustrated

Example:

```text
User: I'm worried about online scams

Bot: It is understandable to feel worried about cybersecurity threats.
```

---

## 8. Error Handling

The chatbot handles invalid or unknown input safely.

Example:

```text
I'm not sure I understand. Can you try rephrasing?
```

The voice greeting also uses try-catch blocks to prevent crashes.

---

# Technologies Used

* C#
* Windows Forms
* .NET Framework
* System.Media
* Object-Oriented Programming

---

# Project Structure

```text
CyberGuardBot
│
├── ChatBot.cs
├── MainForm.cs
├── MainForm.Designer.cs
├── MemoryManager.cs
├── ResponseSystem.cs
├── SentimentAnalyzer.cs
├── User.cs
├── Program.cs
│
├── resources
│   └── greeting.wav
│
└── messages.txt
```

---

# How to Run the Project

## Step 1

Open the solution in Visual Studio.

---

## Step 2

Ensure the WAV greeting file is inside:

```text
resources/greeting.wav
```

---

## Step 3

Build the solution.

---

## Step 4

Run the application.

---

# Example Interactions

## Password Topic

```text
User: Tell me about passwords

Bot: Use strong passwords with letters, numbers, and symbols.
```

---

## Favourite Topic Memory

```text
User: I'm interested in phishing

Bot: Great! I'll remember that phishing awareness is your favourite topic.
```

---

## Follow-up Conversation

```text
User: Tell me more

Bot: Here is another tip:
Phishing scams often pretend to be banks or companies.
```

---

# Object-Oriented Design

The application follows OOP principles using separate classes for:

| Class             | Purpose                 |
| ----------------- | ----------------------- |
| ChatBot           | Main chatbot logic      |
| ResponseSystem    | Handles responses       |
| MemoryManager     | Stores user memory      |
| SentimentAnalyzer | Detects user emotions   |
| MainForm          | GUI functionality       |
| User              | Tracks user information |

---

# Future Improvements

Potential future enhancements include:

* AI-generated responses
* Database storage
* Login system
* User accounts
* Speech recognition
* Advanced sentiment analysis
* Internet connectivity

---

# Author

CyberGuard Bot Project
Developed in C# using Windows Forms.

```
```
