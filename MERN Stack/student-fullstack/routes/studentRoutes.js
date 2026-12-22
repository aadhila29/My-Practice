
import express from "express";
import pool from "../db.js";
import errorHandler from "./middleware/errorHandler.js";

const router = express.Router();

// GET all students
router.get("/", async (req, res) => {
    try {
        const result = await pool.query(
            "SELECT * FROM project_students"
        );
        res.json(result.rows);
    } catch (error) {
        res.status(500).json({ message: error.message });
    }
});

// GET student by ID
router.get("/:id", async (req, res) => {
    try {
        const { id } = req.params;

        const result = await pool.query(
            "SELECT * FROM project_students WHERE student_id=$1",
            [id]
        );

        if (result.rowCount === 0) {
            return res.status(404).json({
                message: "Student not found"
            });
        }

        res.json(result.rows[0]);
    } catch (error) {
        res.status(500).json({ message: error.message });
    }
});

// UPDATE student
router.put("/:id", async (req, res) => {
    try {
        const { id } = req.params;
        const { student_name, age, email, course_id } = req.body;

        const result = await pool.query(
            `UPDATE project_students
             SET student_name=$1,
                 age=$2,
                 email=$3,
                 course_id=$4
             WHERE student_id=$5
             RETURNING *`,
            [student_name, age, email, course_id, id]
        );

        if (result.rowCount === 0) {
            return res.status(404).json({
                message: "Student not found"
            });
        }

        res.status(200).json({
            message: "Student updated successfully",
            student: result.rows[0]
        });
    } catch (error) {
        res.status(500).json({ message: error.message });
    }
});

// ADD student
router.post("/", async (req, res) => {
    try {
        const { student_name, age, email, course_id } = req.body;

        const result = await pool.query(
            `INSERT INTO project_students
             (student_name, age, email, course_id)
             VALUES ($1, $2, $3, $4)
             RETURNING *`,
            [student_name, age, email, course_id]
        );

        res.status(201).json({
            message: "Student added successfully",
            student: result.rows[0]
        });

    } catch (error) {
        res.status(500).json({
            message: error.message
        });
    }
});

export default router;
