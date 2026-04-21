# 🏥 AI-Powered Hospital Simulation System

An advanced simulation system that models real-world hospital emergency room operations using C# and .NET, enhanced with an AI-based data extraction model to automatically interpret and structure simulation scenarios.

---

## 🚀 Key Features

### 🤖 AI Model Integration
- Uses an AI-based extractor to automatically detect scenario types
- Converts raw input into structured JSON simulation data
- Handles ambiguity in service times and patient classification
- Supports intelligent scenario parsing (Basic / Triage / Inventory)

---

### 🏥 Basic Hospital Scenario
- Patient arrival simulation
- Fixed number of doctors
- FIFO queue system (FCFS scheduling)
- Service time processing per patient

---

### ⚕️ Triage Doctor Scenario
- Priority-based emergency handling
- Different doctor types and capabilities
- Variable service time per doctor
- Smart patient classification (Emergency vs General)

---

### 📦 Medicine Inventory Scenario
- Demand simulation over time
- Cost, selling price, and salvage value analysis
- Profit/loss optimization
- Inventory decision modeling

---

## 🧠 Core Concepts

- Object-Oriented Programming (OOP)
- AI-powered data extraction model
- Queueing Theory & Scheduling Algorithms
- System Simulation Design
- JSON structured data processing
- Real-world hospital workflow modeling

---

## ⚙️ Tech Stack

- C#
- .NET
- AI Model (Custom Simulation Extractor)
- JSON Parsing
- Console-based Simulation Engine

---

## 🧩 System Architecture

1. Input Layer
   - Raw scenario description

2. AI Extraction Layer
   - Detects scenario type
   - Converts data into structured JSON

3. Simulation Engine
   - Processes queues / doctors / inventory logic

4. Output Layer
   - Results: waiting time, service time, performance metrics

---

## 📊 Example Workflow

- Patients arrive at different times
- AI model extracts structured simulation data
- System builds queue automatically
- Doctors assigned based on availability
- Simulation runs step-by-step
- Performance metrics generated

---

## 🎯 Project Goals

- Simulate real hospital emergency systems
- Reduce waiting time using optimized scheduling
- Demonstrate AI-assisted system design
- Compare different operational strategies
- Build scalable simulation architecture

---

## 🧠 AI Contribution in This Project

This project integrates an AI-based model that:
- Automatically detects scenario type
- Extracts structured parameters from unstructured input
- Handles uncertain values (ranges, missing data)
- Normalizes simulation data for processing engine

---

## 📜 License

Educational and portfolio project for simulation and AI system design demonstration.
