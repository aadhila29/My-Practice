// import Navbar from "./components/studentCard.jsx";

// function App() {
//     return (
//         <>
//         <studentCard
//         name="Raja"
//         age={22}
//         course="SE"
//         />
        
//         <studentCard
//         name="Priya"
//         age={20}
//         course="CS"
//         />
//         </>
// );
// }
// export default App;
        
// import  {useState} from "react";

// function App () {
//     const [isLoggedIn,setIsLoggedIn] = useState(false);

//     return (
//         <>
//             {
//                 isLoggedIn ? (
//                     <h1>Welcome to Dashboard</h1>
//                 ) :
//                 (<h1>Please log in</h1>)
//             }

//             <button onClick={()=> setIsLoggedIn (v=>!v)}>
//                 {isLoggedIn ? "Log Out" : "Log In"}
//             </button>
//         </>
//     );
// }
// export default App;

//list rendering

// function App(){
//     const students=[
//         {id:1,name:"Raja"},
//         {id:2,name:"Priya"},
//         {id:3,name:"Arun"},
//          {id:4,name:"Arunaya"},

//     ];

//     return(
//         <>
//         <h1>Student List</h1>
//         {students.map(student =>(<p key={student.id}>{student.name}</p>))}
//         </>
//     );
// }
// export default App;

//react router

import {Routes,Route,Link,useNavigate} from "react-router";
import Students from "./pages/student.jsx";


function Home (){
    return <h1>Home</h1>;
}

function Student (){
    return <h1>Student</h1>
}

function About (){
    return <h1>About</h1>
}

function App (){
    return (
    <>
   <nav>
    <Link to="/">Home</Link>
    {"|"}
    <Link to="/student">Student</Link>
    {"|"}
    <Link to="/about">About</Link>
   </nav>

   <Routes>
    <Route path="/" element={<Home />} />
    <Route path="/student" element={<Student />} />
    <Route path="/about" element={<About />} />
   </Routes>
    </>
    );
}
export default App;

