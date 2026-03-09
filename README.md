# ♾️ Instaloop - Full-Stack Desktop Social Network

![C#](https://img.shields.io/badge/c%23-%23239120.svg?style=for-the-badge&logo=c-sharp&logoColor=white)
![.Net](https://img.shields.io/badge/.NET-5C2D91?style=for-the-badge&logo=.net&logoColor=white)
![Supabase](https://img.shields.io/badge/Supabase-3ECF8E?style=for-the-badge&logo=supabase&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/postgresql-4169e1?style=for-the-badge&logo=postgresql&logoColor=white)

**Instaloop** is a robust, fully-functional desktop social media application built to demonstrate advanced backend integration, relational database management, and asynchronous operations. 

Initially developed as an academic project, it showcases a complete social media ecosystem including user authentication, content sharing, social graphing (followers), and real-time interaction features.

## 🚀 Key Features

* **Secure Authentication:** User registration and login utilizing **BCrypt** for robust password hashing.
* **Media Management:** Seamless image uploading and processing via **ImageKit.io** API integration.
* **Social Graphing:** Follow/Unfollow mechanism to build personalized user feeds.
* **Post & Story System:** * Upload and share posts with descriptions.
    * Publish ephemeral 24-hour Stories with integrated timers.
* **Interactive Feed:** Like and comment on posts with real-time updates.
* **Notification Engine:** Tracking and displaying user activities (new followers, likes, comments) sorted by time.
* **Smart Search:** Find other users via dynamic database querying.

## 🛠️ Technology Stack

* **Frontend / UI:** C# (.NET 6.0 Windows Forms)
* **Backend / Database:** Supabase (PostgreSQL)
* **Media CDN:** ImageKit API
* **Security:** BCrypt.Net-Next

## 🗄️ Database Architecture

The application relies on a highly optimized relational database schema mapped via Supabase C# Client:
* `Users` (Handles profiles and secure credentials)
* `Posts` & `Stories` (Content delivery)
* `Likes` & `Comments` (User engagement tied to Post IDs)
* `Followers` (Many-to-many relationship for social graph)

## 💡 Technical Highlights

This project emphasizes clean backend communication:
- Extensive use of **Async/Await** patterns to ensure non-blocking UI during API calls.
- Strict mapping of C# Models to PostgreSQL tables using Data Annotations (`[Table]`, `[Column]`, `[PrimaryKey]`).
- Centralized API configuration and singleton client instantiations.
