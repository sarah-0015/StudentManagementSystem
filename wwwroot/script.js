const form = document.getElementById("studentForm");
const table = document.getElementById("studentTable");
const message = document.getElementById("message");

let students = [];

// DISPLAY MESSAGE
function showMessage(text, isError = false) {
    message.textContent = text;
    message.style.color = isError ? "red" : "green";
}

// LOAD STUDENTS
async function loadStudents() {
    try {
        const response = await fetch("/students");

        if (!response.ok) {
            throw new Error("Failed to load students");
        }

        students = await response.json();

        table.innerHTML = "";

        students.forEach(student => {
            const row = document.createElement("tr");

            const values = [
                student.id,
                student.name,
                student.email,
                student.course,
                student.age
            ];

            values.forEach(value => {
                const cell = document.createElement("td");
                cell.textContent = value;
                row.appendChild(cell);
            });

            const actions = document.createElement("td");

            const editButton = document.createElement("button");
            editButton.textContent = "Edit";
            editButton.className = "edit-btn";
            editButton.onclick = () => editStudent(student.id);

            const deleteButton = document.createElement("button");
            deleteButton.textContent = "Delete";
            deleteButton.className = "delete-btn";
            deleteButton.onclick = () => deleteStudent(student.id);

            actions.append(editButton, deleteButton);
            row.appendChild(actions);

            table.appendChild(row);
        });
    } catch (error) {
        showMessage(error.message, true);
    }
}

// ADD OR UPDATE STUDENT
form.addEventListener("submit", async function (event) {
    event.preventDefault();

    const id = document.getElementById("studentId").value;

    const student = {
        name: document.getElementById("name").value.trim(),
        email: document.getElementById("email").value.trim(),
        course: document.getElementById("course").value.trim(),
        age: Number(document.getElementById("age").value)
    };

    const url = id ? `/students/${id}` : "/students";
    const method = id ? "PUT" : "POST";

    try {
        const response = await fetch(url, {
            method: method,
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(student)
        });

        if (!response.ok) {
            throw new Error("Unable to save student");
        }

        resetForm();

        showMessage(
            id ? "Student updated successfully!" :
                 "Student added successfully!"
        );

        await loadStudents();
    } catch (error) {
        showMessage(error.message, true);
    }
});

// EDIT STUDENT
function editStudent(id) {
    const student = students.find(s => s.id === id);

    if (!student) {
        showMessage("Student not found", true);
        return;
    }

    document.getElementById("studentId").value = student.id;
    document.getElementById("name").value = student.name;
    document.getElementById("email").value = student.email;
    document.getElementById("course").value = student.course;
    document.getElementById("age").value = student.age;

    document.getElementById("saveButton").textContent =
        "Update Student";

    window.scrollTo({ top: 0, behavior: "smooth" });
}

// DELETE STUDENT
async function deleteStudent(id) {
    if (!confirm("Are you sure you want to delete this student?")) {
        return;
    }

    try {
        const response = await fetch(`/students/${id}`, {
            method: "DELETE"
        });

        if (!response.ok) {
            throw new Error("Unable to delete student");
        }

        showMessage("Student deleted successfully!");

        await loadStudents();
    } catch (error) {
        showMessage(error.message, true);
    }
}

// RESET FORM
function resetForm() {
    form.reset();

    document.getElementById("studentId").value = "";

    document.getElementById("saveButton").textContent =
        "Save Student";
}

// LOAD DATA WHEN PAGE OPENS
loadStudents();