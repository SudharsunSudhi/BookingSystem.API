# 🚀 Online Booking System

A full-stack web application built with **ASP.NET Core 8 Web API** and **Angular 21**, designed to manage room reservations efficiently while preventing scheduling conflicts.

---

## 📘 Project Description

The **Online Booking System** is a modern full-stack application developed to simulate a real-world reservation platform.  
It allows users to securely authenticate, browse available rooms, create bookings, and manage reservations through an intuitive and responsive interface.

This project focuses on solving a common business problem:

> **How to schedule resources without time conflicts**

The system ensures accurate date/time handling, prevents overlapping reservations, and provides real-time feedback to users.

---

## 🎯 Project Objectives

This project was created to demonstrate:

- Secure authentication using JWT
- RESTful API design
- Database interaction with EF Core
- Booking conflict detection logic
- Angular standalone component architecture
- UI/UX using Angular Material

---

## 🏗 Architecture Overview

### 🔹 Backend – ASP.NET Core 8 Web API

Responsible for:

✔ Business logic & validation  
✔ Booking conflict detection  
✔ JWT authentication  
✔ Database operations  
✔ RESTful endpoints  

**Technologies Used**

- ASP.NET Core 8
- Entity Framework Core
- SQL Server
- JWT Authentication
- Swagger / OpenAPI

---

### 🔹 Frontend – Angular 21

Responsible for:

✔ User Interface  
✔ Form validation  
✔ API communication  
✔ Snackbar notifications  
✔ Conflict feedback  

**Technologies Used**

- Angular 21 (Standalone Components)
- Angular Material
- HttpClient
- Reactive / Template Forms

---

## 🔐 Security Features

The application uses **JWT (JSON Web Token)** for secure access.

✔ Token-based authentication  
✔ Protected API endpoints  
✔ Authorization headers  
✔ Session persistence  

---

## 📅 Booking Features

✔ Create new bookings  
✔ Edit existing bookings  
✔ Delete bookings  
✔ View reservations  
✔ Conflict detection  

The system prevents:

❌ Double bookings  
❌ Overlapping time slots  

---

## 🧠 Core Functionalities

### ✅ Authentication
- User login
- JWT token generation
- Token storage

---

### ✅ Room Management
- View available rooms
- Seeded default rooms

---

### ✅ Booking Management
- Create / Update / Delete bookings
- Availability checks
- Conflict validation

---

### ✅ Validation & UX
- Form validation
- Snackbar notifications
- Error handling

---

## 🛠 Technical Highlights

This project demonstrates:

✔ Clean REST API architecture  
✔ EF Core data modeling  
✔ JWT authentication flow  
✔ Angular standalone components  
✔ Angular Material integration  
✔ Date/time scheduling logic  
✔ CORS configuration  

---

## 🌍 Real-World Use Cases

This system reflects features used in:

🏢 Meeting room booking  
🏥 Appointment scheduling  
🏨 Hotel reservations  
🏫 Resource allocation systems  

---

## 📈 Learning Outcomes

Through this project:

- Designed RESTful APIs
- Implemented JWT authentication
- Practiced EF Core & SQL Server
- Built Angular standalone UI
- Handled date/time logic
- Implemented conflict detection
- Improved debugging skills

---

## ⚙️ Setup Instructions

### 🔹 Backend (ASP.NET Core 8)

```bash
dotnet restore
dotnet run
