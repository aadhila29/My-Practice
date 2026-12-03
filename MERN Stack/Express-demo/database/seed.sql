-- insert courses
INSERT INTO project_courses (course_name, duration)
VALUES 
    ('Introduction to Programming', 12),
    ('Advanced JavaScript', 16),
    ('Database Design', 14);

-- insert students
INSERT INTO project_students (student_name, email, age, course_id)
VALUES 
    ('Alice Johnson', 'alice@example.com', 20, 1),
    ('Bob Smith', 'bob@example.com', 22, 2),
    ('Charlie Brown', 'charlie@example.com', 21, 3);
    