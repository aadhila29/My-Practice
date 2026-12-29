import { useState,useEffect } from "react";
import apiRequest from "../services/api.js";


function Students() {
    const [students, setStudents] = useState([]);
//exsisting state
const[name,setName]=useState("");
const[age,setAge]=useState("");


 async function getStudents(){
    try{
        const data=await apiRequest("/students");
        const formatedStudent=data.map(student=>({
            id:student.student_id,
            name:student.student_name,
            age:student.age
        }));


        setStudents(formatedStudent);
        console.log(formatedStudent);

    }
    

     catch(error){
        console.log(error.message);
     }
 }


    useEffect(()=>{getStudents();},
[]);




//ADD STUDENTS

/*function addStudent(event){
    event.preventDefault();


    const parseAge=Number(age);

    if(
        !name.trim() ||
        !Number.isInteger(parseAge) ||
        parseAge < 16 ||
        parseAge > 30 
    )
    {
        return;
    }

const newstudent={
    id: crypto.randomUUID(),
    name:name.trim(),
    age:parseAge
    
};

setStudents(previousStudents => [
    ...previousStudents, newstudent]);

    setName("");
    setAge("");
}

function deleteStudent(id){
    setStudents(previousStudents => previousStudents.filter(student => student.id !== id));
}

return(
    <div>
        <h1>
            Student Managment System
        </h1>

        <button onClick={getStudents}></button>

        <form onSubmit={addStudent}>
            <input
                placeholder="Student Name"
                value={name}
                onChange={(e) => setName(e.target.value)}
                required />
            
            <input
                type="number"
                placeholder=" Age"
                value={age}
                onChange={(e) => setAge(e.target.value)}
                min="16"
                max="30"
                required/>
            <button type="submit">Add Student</button>

            <h2>Student list</h2>
            <table border="1">
                <thead>
                    <tr>
                        <th>
                            Name
                        </th>
                        <th>
                            Age
                        </th>
                        <th>
                            Action
                        </th>
                    </tr>
                </thead>
                



<tbody>
    {students.length === 0 ? (
      <tr>
        <td colSpan="3">No Students Found</td>
      </tr>

    ) : (
            students.map((student) => (
                <tr key={student.id}>
                    <td>{student.name}</td>
                    <td>{student.age}</td>
                    <td>
                        <button type="button" onClick={() => deleteStudent(student.id)}>
                            Delete
                        </button>
                    </td>
                </tr>
            ))
        )}
</tbody>

            </table>

        </form>
    </div>
);


}

export default Students;
*/

async function addStudent(event){
    event.eventDefault();
    const parseAge=Number(age);
    const parseCourseId=Number(courseId);

    if(
        !name.trim()||
        !email.trim()||
        !Number.isInteger(parseAge)
        parseAge < 16 ||
        parseAge >30 ||
        !Number.isFinite(parseCourseId) ||
        parseCourseId)<=0

(
    )}

   { alert("Please enter valid student details");
    return;
   }

}




