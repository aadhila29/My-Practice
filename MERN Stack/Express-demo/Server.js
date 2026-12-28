
import express from "express";

import morgan from "morgan";
import studentRoutes from "./Routes/student Routes.js";
import errorHandler from "./middleware/errorHandler.js";


const app = express();


// EJS Configuration
app.set("view engine", "ejs");
app.set("views", "./views");

// Middleware
app.use(express.json());
app.use(express.urlencoded({ extended: true }));
app.use(morgan("dev"));
app.use(express.static("public"));

// Custom middleware
const requestlogger = (req, res, next) => {
    console.log(error.message);
    console.log("Request Method:", req.method);
    console.log("Request URL:", req.url);
    console.log("Request Time:", new Date().toLocaleString());
    next();
};

app.use(requestlogger);

// Student API routes
app.use("/api/students", studentRoutes);

// Home route
app.get("/", (req, res) => {
    res.send("Welcome to Student API");
});

// Welcome page
app.get("/welcome", (req, res) => {
    res.render("welcome", {
        name: "John",
        course: "Node.js",
        title: "Welcome Page"
    });
});

// Student info page
app.get("/student-info", (req, res) => {
    res.render("student-info", {
        name: "John",
        course: "Node.js",
        email: "john@example.com",
        title: "Student Information"
    });
});

// About page
app.get("/about", (req, res) => {
    res.render("about", {
        title: "About Us"
    });
});

// Registration page
app.get("/register", (req, res) => {
    res.render("register", {
        title: "Student Registration Form"
    });
});

// Registration form submission
app.post("/register", (req, res) => {
    const { name, age, course } = req.body;

    const parsedAge = Number(age);

    if (
        typeof name !== "string" || name.trim() === "" ||
        !Number.isInteger(parsedAge) || parsedAge <= 0 ||
        typeof course !== "string" ||
        !["SE", "CS", "IT"].includes(course)
    ) {
        return res.status(400).send("Invalid input data");
    }

    res.send("Registration successful");
});

// Contact page
app.get("/contact", (req, res) => {
    res.render("contact", {
        title: "Contact Us"
    });
});

// Contact form submission
app.post("/contact", (req, res) => {
    const { name, email, message } = req.body;

    if (
        typeof name !== "string" || name.trim() === "" ||
        typeof email !== "string" || email.trim() === "" ||
        typeof message !== "string" || message.trim() === ""
    ) {
        return res.status(400).send("Please enter all details");
    }

    res.send("Thank you! Your message has been received.");
});

// Student EJS page
app.get("/student-page", (req, res) => {
    res.render("student", {
        students: [],
        title: "Student List"
    });
});

// 404 - Page Not Found
app.use((req, res) => {
    res.status(404).json({
        message: "API endpoint not found"
    });
});

// Error handling middleware (must be last)
app.use(errorHandler);

// Start server
app.listen(5000, () => {
    console.log("Server running at http://localhost:5000");
});


