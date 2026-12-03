-- insert courses
INSERT INTO project_courses (course_name, duration) VALUES
    ('Introduction to Programming', 12),
    ('Advanced JavaScript', 16),
    ('Database Design', 14);
ON CONFLICT (course_name) DO NOTHING;


-- insert students
INSERT INTO project_students (students_name,email,course_id) VALUES
('Raja','raja@example.com', (SELECT course_id FROM project_courses WHERE course_name ='Introduction to Programming')),
('Priya','priya@example.com', (SELECT course_id FROM project_courses WHERE course_name ='Advanced JavaScript')),
('Kumar','kumar@example.com', (SELECT course_id FROM project_courses WHERE course_name ='Database Design'));
ON CONFLICT (email) DO NOTHING;