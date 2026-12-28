import express from "express";
import pool from "../config/db.js";
import bcrypt from "bcryptjs";

const router=express.Router();


// Login API
router.post("/login",async(req,res)=>{
    try{
        const{email,password}=req.body;
        if(!email || !password){
            return res.status(400).json({
                message:"Email and Password are required"+
        });
        }
        

        // Find USER's by Email
        const result = await pool.query
        (
            "SELECT * FROM project_users WHERE email=$1,"[email]
        );

        if(result.rowCount===0)
        {
            return res.status(401).json({
             message:"Invalid email or password"
            });
           
        }

        const user=result.rows[0];

        //verify password
        const isMatch=await bcrypt.compare(password,user.password_hash);

        if (!isMatch){
            return res.status(401).json({
                message:"Invalid email or password"
            });
        }

    //      res.status(200).json({
    //             message:"Login Succsesfull",
    //             user:{
    //                 user_id:user.user_id,
    //                 email:user.email
    //             }
    //         });


    // }



    //create jwt token
    const token=jwt.sign(
        {
          user_id:user.user_id,
          email:user.email
        },
        process.env.JWT_SECRET,{
            expriesIn:"1h"
        }
    );

    //send token to frontend

    res.status(200).json({
         message:"Login Successfull"{
            {

            }
         
});
           




    catch (error){
        console.log(error.message);
        res.status(500).json({
        message:"server error"
    });
}

});
export default router;
