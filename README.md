# 🎵 Spotify Clone - ASP.NET Core MVC

A comprehensive music management and streaming platform built using **ASP.NET Core MVC**. This project allows users to upload music, manage playlists, like songs, and explore a dynamic music library.

## 🚀 Key Features

* **Music Upload & Metadata Analysis:** Upload `.mp3` files and album covers. The system automatically extracts genre and duration using the `TagLib` library [cite: HomeController.cs].
* **User Authentication:** * **Admin Panel:** Secure login for administrators using custom `PasswordHasher` and session-based management [cite: HomeController.cs].
    * **User System:** Full registration and login functionality powered by **ASP.NET Core Identity** [cite: AccountController.cs].
* **Advanced Like System:**
    * **Admin Likes:** Persistent likes stored in the database [cite: HomeController.cs].
    * **Public Likes:** Anonymous users can like songs using a unique `BrowserId` stored in cookies [cite: HomeController.cs].
* **Dynamic Music Exploration:**
    * **Top Liked Songs:** View the most popular tracks based on user engagement [cite: HomeController.cs].
    * **Search & Filter:** Real-time, asynchronous song filtering using AJAX/JSON [cite: HomeController.cs].
* **Management Tools:** Detect and manage duplicate tracks and maintain a "Saved Songs" list for quick access [cite: HomeController.cs].

## 🛠️ Built With

* **Framework:** ASP.NET Core MVC
* **Language:** C#
* **Database:** Entity Framework Core (Code-First)
* **Identity Management:** ASP.NET Core Identity & Sessions
* **Media Processing:** TagLib# (Metadata extraction)
* **Frontend:** Razor Pages (HTML5, CSS3, JavaScript/AJAX)
* **IDE:** Visual Studio

## 📁 Project Structure

* `Controllers/`: Business logic handling (e.g., `HomeController`, `AccountController`).
* `Models/` & `ViewModels/`: Database entities and view-specific data transfer objects.
* `Views/`: UI templates for dashboards, song lists, and registration.
* `wwwroot/`: Static files. Uploaded music is stored in `wwwroot/songs` and covers in `wwwroot/images/covers`.

## ⚙️ Setup & Installation (Visual Studio)

1.  **Clone the Repository:**
    ```bash
    git clone https://github.com/Osama534-png/spotify_proje.git
    ```
2.  **Open in Visual Studio:**
    Launch Visual Studio and open the `spotify_proje.sln` file.
3.  **Configure Database:**
    Update the `ConnectionStrings` in `appsettings.json` to point to your SQL Server instance.
4.  **Apply Migrations:**
    Open the **Package Manager Console** and run:
    ```powershell
    Update-Database
    ```
5.  **Run the Project:**
    Press `F5` or click the **Start** button in Visual Studio.

## 📸 Screenshots

