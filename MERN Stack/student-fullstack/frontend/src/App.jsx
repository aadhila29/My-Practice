import { Routes, Route, Link, useNavigate } from "react-router";
import Students from "./pages/student.jsx";

const API_URL=import.meta.env.VITE_API_URL;



// function Home() {
//     return <h1>Home</h1>;
// }

// function Student() {
//     return <h1>Student</h1>;
// }



// function About() {
//     return <h1>About</h1>;
// }


//LOGOUT FUNCTION

function Logout(){
    const navigate=useNavigate();

    function handleLogout({
        {
            localStorage.removeItem("token");
            alert("Logout Successfully");
            navigate("/Login");
        }}
    )
}









// function App() {
//     return (
//         <>
//             <nav>
//                 <Link to="/">Home</Link>
//                 {" | "}
//                 <Link to="/student">Student</Link>
//                 {" | "}
//                 <Link to="/about">About</Link>
//             </nav>
//             <p>Backend API:{API_URL}</p>
//             <Routes>
//                 <Route path="/" element={<Home />} />
//                 <Route path="/student" element={<Students />} />
//                 <Route path="/about" element={<About />} />
//             </Routes>
//         </>
//     );
// }

// export default App;



//mini project
 function App(){
     return(
         <Students />
     );
 }
 export default App;


