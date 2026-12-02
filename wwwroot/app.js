
$(function () {
    const tokenKey = "collegeAuthToken";
    const isDashboard = window.location.pathname.toLowerCase().endsWith("/dashboard.html");

    // ================= COMMON HELPERS =================

    function token() {
        return sessionStorage.getItem(tokenKey);
    }

    function errorMessage(xhr, fallback) {
        const body = xhr.responseJSON;

        if (body?.message) return body.message;
        if (body?.title) return body.title;

        if (body?.errors) {
            return Object.values(body.errors).flat().join(" ");
        }

        if (xhr.responseText && xhr.responseText.length < 250) {
            return xhr.responseText;
        }

        return fallback;
    }

    function request(url, method = "GET", data) {
        const options = {
            url: url,
            method: method,
            headers: {
                Authorization: "Bearer " + token()
            }
        };

        if (data !== undefined) {
            options.contentType = "application/json";
            options.data = JSON.stringify(data);
        }

        return $.ajax(options);
    }

    function records(response) {
        if (Array.isArray(response)) return response;
        if (Array.isArray(response?.$values)) return response.$values;
        if (Array.isArray(response?.data)) return response.data;
        if (Array.isArray(response?.items)) return response.items;

        throw new Error("The API response does not contain a list of records.");
    }

    function authError(error) {
        if (error.status === 401 || error.status === 403) {
            sessionStorage.removeItem(tokenKey);
            window.location.replace("index.html");
        }
    }

    function showMessage(id, text, isError = false) {
        $("#" + id)
            .text(text)
            .toggleClass("error", isError)
            .toggleClass("success", !isError);
    }

    // ================= REGISTRATION =================

    $("#registerForm").on("submit", async function (event) {
        event.preventDefault();

        const button = $(this).find('[type="submit"]');
        button.prop("disabled", true);

        try {
            const result = await request("/api/Auth/register", "POST", {
                username: $("#username").val().trim(),
                email: $("#email").val().trim(),
                password: $("#password").val()
            });

            $("#message").text(
                result?.message || "Registration successful. Please log in."
            );

            setTimeout(function () {
                window.location.href = "index.html";
            }, 1200);

        } catch (error) {
            $("#message").text(
                errorMessage(error, "Registration failed.")
            );
        } finally {
            button.prop("disabled", false);
        }
    });

    // ================= LOGIN =================

    $("#loginForm").on("submit", async function (event) {
        event.preventDefault();

        const button = $(this).find('[type="submit"]');
        button.prop("disabled", true);

        try {
            const result = await $.ajax({
                url: "/api/Auth/login",
                method: "POST",
                contentType: "application/json",
                dataType: "text",
                data: JSON.stringify({
                    email: $("#email").val().trim(),
                    password: $("#password").val()
                })
            });

            const jwt = result.trim();

            if (jwt.split(".").length !== 3) {
                throw new Error("Login did not return a valid token.");
            }

            sessionStorage.setItem(tokenKey, jwt);
            window.location.href = "dashboard.html";

        } catch (error) {
            $("#message").text(
                error.status
                    ? errorMessage(error, "Login failed. Check your credentials.")
                    : error.message
            );
        } finally {
            button.prop("disabled", false);
        }
    });

    // ================= CRUD CONFIGURATION =================

    const configs = {
        student: {
            title: "Student",
            list: "/api/Student/GetAllStudents",
            create: "/api/Student/CreateStudent",
            update: id => "/api/Student/UpdateStudent/" + id,
            remove: id => "/api/Student/DeleteStudent/" + id,

            table: "studentTable",
            form: "studentForm",
            container: "studentFormContainer",
            formTitle: "studentFormTitle",
            saveButton: "saveStudentButton",
            addButton: "addStudentButton",
            cancelButton: "cancelStudentButton",
            message: "studentMessage",
            count: "studentCount",
            id: "studentId",

            columns: [
                { key: "studentId", label: "ID" },
                { key: "studentName", label: "Name" },
                { key: "email", label: "Email" },
                { key: "dateOfBirth", label: "Date of Birth", date: true },
                { key: "departmentId", label: "Department ID" }
            ],

            fields: [
                { property: "studentName", input: "studentName", type: "text", required: true },
                { property: "email", input: "studentEmail", type: "text", required: true },
                { property: "dateOfBirth", input: "studentDob", type: "date", required: true },
                { property: "departmentId", input: "studentDepartmentId", type: "number", required: true }
            ]
        },

        department: {
            title: "Department",
            list: "/api/Department/GetAllDepartments",
            create: "/api/Department/CreateDepartment",
            update: id => "/api/Department/UpdateDepartment/" + id,
            remove: id => "/api/Department/DeleteDepartment/" + id,

            table: "departmentTable",
            form: "departmentForm",
            container: "departmentFormContainer",
            formTitle: "departmentFormTitle",
            saveButton: "saveDepartmentButton",
            addButton: "addDepartmentButton",
            cancelButton: "cancelDepartmentButton",
            message: "departmentMessage",
            count: "departmentCount",
            id: "departmentId",

            columns: [
                { key: "departmentId", label: "ID" },
                { key: "departmentName", label: "Department Name" },
                { key: "description", label: "Description" }
            ],

            fields: [
                { property: "departmentName", input: "departmentName", type: "text", required: true },
                { property: "description", input: "departmentDescription", type: "text", required: false }
            ]
        },

        faculty: {
            title: "Faculty",
            list: "/api/Faculty/GetAllFaculty",
            create: "/api/Faculty/CreateFaculty",
            update: id => "/api/Faculty/UpdateFaculty/" + id,
            remove: id => "/api/Faculty/DeleteFaculty/" + id,

            table: "facultyTable",
            form: "facultyForm",
            container: "facultyFormContainer",
            formTitle: "facultyFormTitle",
            saveButton: "saveFacultyButton",
            addButton: "addFacultyButton",
            cancelButton: "cancelFacultyButton",
            message: "facultyMessage",
            count: "facultyCount",
            id: "facultyId",

            columns: [
                { key: "facultyId", label: "ID" },
                { key: "facultyName", label: "Name" },
                { key: "email", label: "Email" },
                { key: "designation", label: "Designation" },
                { key: "departmentId", label: "Department ID" }
            ],

            fields: [
                { property: "facultyName", input: "facultyName", type: "text", required: true },
                { property: "email", input: "facultyEmail", type: "text", required: true },
                { property: "designation", input: "facultyDesignation", type: "text", required: true },
                { property: "departmentId", input: "facultyDepartmentId", type: "number", required: true }
            ]
        },

        course: {
            title: "Course",
            list: "/api/Course",
            create: "/api/Course",
            update: id => "/api/Course/" + id,
            remove: id => "/api/Course/" + id,

            table: "courseTable",
            form: "courseForm",
            container: "courseFormContainer",
            formTitle: "courseFormTitle",
            saveButton: "saveCourseButton",
            addButton: "addCourseButton",
            cancelButton: "cancelCourseButton",
            message: "courseMessage",
            count: "courseCount",
            id: "courseId",

            columns: [
                { key: "courseId", label: "ID" },
                { key: "courseName", label: "Course Name" },
                { key: "courseCode", label: "Course Code" },
                { key: "credits", label: "Credits" },
                { key: "departmentId", label: "Department ID" }
            ],

            fields: [
                { property: "courseName", input: "courseName", type: "text", required: true },
                { property: "courseCode", input: "courseCode", type: "text", required: true },
                { property: "credits", input: "courseCredits", type: "number", required: true },
                { property: "departmentId", input: "courseDepartmentId", type: "number", required: true }
            ]
        },

        enrollment: {
            title: "Enrollment",
            list: "/api/Enrollment",
            create: "/api/Enrollment",
            update: id => "/api/Enrollment/" + id,
            remove: id => "/api/Enrollment/" + id,

            table: "enrollmentTable",
            form: "enrollmentForm",
            container: "enrollmentFormContainer",
            formTitle: "enrollmentFormTitle",
            saveButton: "saveEnrollmentButton",
            addButton: "addEnrollmentButton",
            cancelButton: "cancelEnrollmentButton",
            message: "enrollmentMessage",
            id: "enrollmentId",

            columns: [
                { key: "enrollmentId", label: "ID" },
                { key: "studentId", label: "Student ID" },
                { key: "courseId", label: "Course ID" },
                { key: "enrollmentDate", label: "Enrollment Date", date: true },
                { key: "status", label: "Status" }
            ],

            fields: [
                { property: "studentId", input: "enrollmentStudentId", type: "number", required: true },
                { property: "courseId", input: "enrollmentCourseId", type: "number", required: true },
                { property: "enrollmentDate", input: "enrollmentDate", type: "date", required: true },
                { property: "status", input: "enrollmentStatus", type: "text", required: true }
            ]
        }
    };

    // ================= LOAD RECORDS =================

    async function loadEntity(key) {
        const config = configs[key];
        const tbody = $("#" + config.table).empty();

        showMessage(
            config.message,
            "Loading " + config.title.toLowerCase() + " records..."
        );

        try {
            const result = records(await request(config.list));

            if (config.count) {
                $("#" + config.count).text(result.length);
            }

            showMessage(
                config.message,
                result.length + " record(s) retrieved."
            );

            if (result.length === 0) {
                $("<tr>")
                    .append(
                        $("<td>")
                            .attr("colspan", config.columns.length + 1)
                            .text("No records found.")
                    )
                    .appendTo(tbody);

                return;
            }

            result.forEach(record => {
                const row = $("<tr>");

                config.columns.forEach(column => {
                    let value = record[column.key];

                    if (value == null) value = "";
                    if (column.date && value) {
                        value = String(value).slice(0, 10);
                    }

                    $("<td>").text(value).appendTo(row);
                });

                const actions = $("<td>");

                $("<button>")
                    .attr("type", "button")
                    .addClass("edit-button")
                    .text("Edit")
                    .on("click", () => openForm(key, record))
                    .appendTo(actions);

                $("<button>")
                    .attr("type", "button")
                    .addClass("delete-button")
                    .text("Delete")
                    .on("click", () => removeEntity(key, record))
                    .appendTo(actions);

                row.append(actions);
                tbody.append(row);
            });

        } catch (error) {
            console.error("Loading failed:", config.title, error);

            showMessage(
                config.message,
                errorMessage(error, "Unable to load records."),
                true
            );

            $("<tr>")
                .append(
                    $("<td>")
                        .attr("colspan", config.columns.length + 1)
                        .text("Could not load records.")
                )
                .appendTo(tbody);

            authError(error);
        }
    }

    // ================= ADD / EDIT FORM =================

    function openForm(key, record = null) {
        const config = configs[key];

        $("#" + config.form)[0].reset();

        $("#" + config.id).val(
            record ? record[config.columns[0].key] : ""
        );

        config.fields.forEach(field => {
            let value = record ? record[field.property] : "";

            if (value == null) value = "";
            if (field.type === "date" && value) {
                value = String(value).slice(0, 10);
            }

            $("#" + field.input).val(value);
        });

        $("#" + config.formTitle).text(
            (record ? "Edit " : "Add ") + config.title
        );

        $("#" + config.saveButton).text(
            record ? "Update " + config.title : "Create " + config.title
        );

        $("#" + config.container).prop("hidden", false);

        $("#" + config.container)[0].scrollIntoView({
            behavior: "smooth",
            block: "start"
        });
    }

    function readForm(config) {
        const data = {};

        config.fields.forEach(field => {
            const raw = $("#" + field.input).val();

            if (field.type === "number") {
                data[field.property] = raw === "" ? null : Number(raw);
            } else {
                data[field.property] =
                    typeof raw === "string" ? raw.trim() : raw;
            }
        });

        return data;
    }

    // ================= CREATE / UPDATE =================

    async function saveEntity(key, event) {
        event.preventDefault();

        const config = configs[key];
        const id = $("#" + config.id).val();
        const data = readForm(config);

        for (const field of config.fields) {
            const value = data[field.property];

            if (
                field.required &&
                (value === "" || value === null || value === undefined)
            ) {
                showMessage(
                    config.message,
                    "Please fill in all required fields.",
                    true
                );
                return;
            }

            if (
                field.type === "number" &&
                field.required &&
                (!Number.isFinite(value) || value < 1)
            ) {
                showMessage(
                    config.message,
                    "Please enter a valid positive number.",
                    true
                );
                return;
            }
        }

        const button = $("#" + config.saveButton);
        button.prop("disabled", true).text("Saving...");

        try {
            const url = id
                ? config.update(encodeURIComponent(id))
                : config.create;

            await request(url, id ? "PUT" : "POST", data);

            $("#" + config.container).prop("hidden", true);
            $("#" + config.form)[0].reset();
            $("#" + config.id).val("");

            await loadEntity(key);

            showMessage(
                config.message,
                config.title + (id ? " updated" : " created") + " successfully."
            );

        } catch (error) {
            console.error("Saving failed:", config.title, error);

            showMessage(
                config.message,
                errorMessage(error, "Unable to save record."),
                true
            );

            authError(error);

        } finally {
            button.prop("disabled", false);

            button.text(
                $("#" + config.id).val()
                    ? "Update " + config.title
                    : "Create " + config.title
            );
        }
    }

    // ================= DELETE =================

    async function removeEntity(key, record) {
        const config = configs[key];
        const id = record[config.columns[0].key];
        const name = record[config.columns[1].key] ?? config.title;

        if (!window.confirm('Are you sure you want to delete "' + name + '"?')) {
            return;
        }

        try {
            await request(
                config.remove(encodeURIComponent(id)),
                "DELETE"
            );

            await loadEntity(key);

            showMessage(
                config.message,
                config.title + " deleted successfully."
            );

        } catch (error) {
            console.error("Deleting failed:", config.title, error);

            showMessage(
                config.message,
                errorMessage(error, "Unable to delete record."),
                true
            );

            authError(error);
        }
    }

    // ================= CONNECT CRUD FOR ALL ENTITIES =================

    Object.keys(configs).forEach(key => {
        const config = configs[key];

        $("#" + config.addButton).on("click", function () {
            openForm(key);
        });

        $("#" + config.cancelButton).on("click", function () {
            $("#" + config.form)[0].reset();
            $("#" + config.id).val("");
            $("#" + config.container).prop("hidden", true);

            showMessage(config.message, "Changes cancelled.");
        });

        $("#" + config.form).on("submit", function (event) {
            saveEntity(key, event);
        });
    });

    // ================= LINQ REPORTS =================

    async function loadReports() {
        const area = $("#reportResults").empty();

        const reports = [
            {
                title: "Students and Departments",
                url: "/api/StudentDepartment"
            },
            {
                title: "Student Count by Department",
                url: "/api/DepartmentQuery/student-count"
            },
            {
                title: "Enrollment Count by Course",
                url: "/api/CourseQuery/enrollment-count"
            }
        ];

        for (const report of reports) {
            const card = $("<div>").addClass("report-card");

            $("<h3>").text(report.title).appendTo(card);

            const output = $("<pre>").text("Loading report...");
            card.append(output);
            area.append(card);

            try {
                const result = await request(report.url);
                output.text(JSON.stringify(result, null, 2));

            } catch (error) {
                output.text(
                    errorMessage(error, "Unable to load report.")
                );

                authError(error);
            }
        }
    }

    // ================= DASHBOARD NAVIGATION =================

    const pages = {
        overview: ["Dashboard", "College administration overview"],
        students: ["Students", "Manage student records"],
        departments: ["Departments", "Manage department records"],
        faculty: ["Faculty", "Manage faculty records"],
        courses: ["Courses", "Manage course records"],
        enrollments: ["Enrollments", "Manage enrollment records"],
        reports: ["LINQ Reports", "Advanced database query results"]
    };

    const sectionEntity = {
        students: "student",
        departments: "department",
        faculty: "faculty",
        courses: "course",
        enrollments: "enrollment"
    };

    $(".nav-link").on("click", async function (event) {
        event.preventDefault();

        const section = $(this).data("section");

        if (!pages[section]) return;

        $(".nav-link").removeClass("active");
        $(this).addClass("active");

        $(".content-section").prop("hidden", true);
        $("#" + section + "Section").prop("hidden", false);

        $("#pageTitle").text(pages[section][0]);
        $("#pageSubtitle").text(pages[section][1]);

        if (section === "overview") {
            await Promise.all([
                loadEntity("student"),
                loadEntity("department"),
                loadEntity("faculty"),
                loadEntity("course")
            ]);

        } else if (section === "reports") {
            await loadReports();

        } else {
            await loadEntity(sectionEntity[section]);
        }
    });

    // ================= LOGOUT =================

    $("#logoutButton").on("click", function () {
        sessionStorage.removeItem(tokenKey);
        window.location.replace("index.html");
    });

    // ================= INITIALIZE DASHBOARD =================

    if (isDashboard) {
        if (!token()) {
            window.location.replace("index.html");
            return;
        }

        loadEntity("student");
        loadEntity("department");
        loadEntity("faculty");
        loadEntity("course");
        loadEntity("enrollment");
    }
});
