import express from "express";
import pool from "./db.js";

const app = express();
app.use(express.json());

app.get("/", (req, res) => {
    res.send("Students Management API");
});

app.get("/api/students", async (req, res) => {
    try {
        const { rows } = await pool.query("SELECT * FROM project_students");
        res.status(200).json(rows);
        
    } catch (error) {
        console.error(error.message);
        res.status(500).json({message:"Error fetching students"});
    }
});

const PORT =process.env.PORT || 3000;
app.listen(PORT, () => {
    console.log(`Server is running on port ${PORT}`);
});