function App() {
    const students = [
        { id: 1, name: "Raja" },
        { id: 2, name: "Priya" },
        { id: 3, name: "Arun" },
        { id: 4, name: "Arunaya" }
    ];

    return (
        <>
            <h1>Student List</h1>
            {students.map((student) => (
                <p key={student.id}>{student.name}</p>
            ))}
        </>
    );
}

export default App;
