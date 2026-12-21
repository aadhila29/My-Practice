// const errorhandlre =(err,req,res,next)=>{
//     console.log
// };

// export const getStudentById = (req, res, next) => {

//     const id = Number(req.params.id);

//     const student = students.find((s) => s.id === id);

//     if (!student) {

//         const error = new Error("Student not found");

//         error.status = 404;

//         return next(error);
//     }

//     res.status(200).json(student);
// };


const errorHandler = (error, req, res, next) => {
    console.error(error);

    if (res.headersSent) {
        return next(error);
    }

    // Invalid JSON request
    if (error.type === "entity.parse.failed") {
        return res.status(400).json({
            message: "Invalid data format!"
        });
    }

    // Unique constraint violation
    if (error.code === "23505") {
        return res.status(409).json({
            message: "Duplicate value found!"
        });
    }

    // Foreign key violation
    if (error.code === "23503") {
        return res.status(400).json({
            message: "Invalid related record"
        });
    }

    // Unexpected server error
    return res.status(500).json({
        message: "Internal server error"
    });
};

export default errorHandler;
