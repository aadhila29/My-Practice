import pool from "./db.js";


try {
    const result=await pool.query("SELECT * FROM project_students");

    console.log("Database connected sucessfully");

    console.table(result.rows);

}
catch (error) {
    console.error(error.message);
    process.exitCode = 1;

}

finally{
    await pool.end();
}