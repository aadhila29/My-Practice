import {useState} from "react";

function Login(){
    const [email,setemail]=useState("");
    const[password,setPassword]=useState("");

    function handleLogin(event){
        event.praventDefault();
        console.log ("Email",email);
        console.log ("Password",password);

    }

return(
    <div>
        <h1>
            student managment login
        </h1>

        <form onSubmit={handleLogin}>
            <input
            type="email"
            placeholder="enter email"
            value="email"
            onChange={e=>setemail(e.target.value)}
            required/>
<br /><br/>


        </form>
        </div>
    
);



}


export default Login;