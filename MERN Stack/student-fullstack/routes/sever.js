import express from "express";
import morgan from "morgan";

import studentRoutes from "./routes/studentRoutes.js";
import courseRoutes from "./routes/courseRoutes.js";

import errorHandler from "./middleware/errorHandler.js";

const app = express();

// Middleware
app.use(express.json());
app.use(express.urlencoded({ extended: true }));
app.use(morgan("dev"));
app.use(express.static("public"));

// Home Route
app.get("/", (req, res) => {
    res.send("Welcome to Student Management API");
});

// Student Routes
app.use("/api/students", studentRoutes);

// Course Routes
app.use("/api/courses", courseRoutes);

// 404 Route
app.use((req, res) => {
    res.status(404).json({
        message: "API endpoint not found"
    });
});

// Error Handler Middleware
app.use(errorHandler);

// Server Port
const PORT = process.env.PORT || 3000;

app.listen(PORT, () => {
    console.log(`Server running on port ${PORT}`);
});