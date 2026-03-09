document.addEventListener("DOMContentLoaded", function () {

    const roleRadios = document.querySelectorAll("input[name='Role']");
    const departmentDropdown = document.getElementById("departmentDropdown");
    const designationDropdown = document.getElementById("designationDropdown");
    const salaryDiv = document.getElementById("salaryDiv");

    const fullNameInput = document.getElementById("FullName");
    const phoneInput = document.getElementById("PhoneNumber");
    const salaryInput = document.getElementById("Salary");

    // Hide salary initially
    if (salaryDiv) salaryDiv.style.display = "none";

    // Data for designations
    const data = {
        Admin: {
            1: [{ id: 1, name: "HR Manager" }, { id: 2, name: "HR Head" }],
            2: [{ id: 3, name: "IT Manager" }, { id: 4, name: "System Admin" }]
        },
        Employee: {
            3: [{ id: 5, name: "HR Executive" }],
            4: [{ id: 6, name: "Software Engineer" }, { id: 7, name: "System Analyst" }]
        }
    };

    // Data for departments
    const departments = {
        Admin: [{ id: 1, name: "HR" }, { id: 2, name: "IT" }],
        Employee: [{ id: 3, name: "HR" }, { id: 4, name: "IT" }]
    };

    // Role change
    roleRadios.forEach(radio => {
        radio.addEventListener("change", function () {
            const role = this.value;

            // Show salary only for Employee
            if (salaryDiv) salaryDiv.style.display = (role === "Employee") ? "block" : "none";

            // Reset dropdowns
            if (departmentDropdown) departmentDropdown.innerHTML = '<option value="">--Select Department--</option>';
            if (designationDropdown) designationDropdown.innerHTML = '<option value="">--Select Designation--</option>';

            // Fill department dropdown
            departments[role].forEach(dept => {
                const option = document.createElement("option");
                option.value = dept.id;
                option.text = dept.name;
                departmentDropdown.appendChild(option);
            });
        });
    });

    //Department change 
    if (departmentDropdown) {
        departmentDropdown.addEventListener("change", function () {
            const role = document.querySelector("input[name='Role']:checked")?.value;
            const deptId = this.value;

            if (designationDropdown) designationDropdown.innerHTML = '<option value="">--Select Designation--</option>';

            if (data[role] && data[role][deptId]) {
                data[role][deptId].forEach(des => {
                    const option = document.createElement("option");
                    option.value = des.id;
                    option.text = des.name;
                    designationDropdown.appendChild(option);
                });
            }
        });
    }



    // Block numbers/special chars in Full Name
    if (fullNameInput) {
        fullNameInput.addEventListener("keypress", function (e) {
            const char = String.fromCharCode(e.which);
            if (!/[a-zA-Z\s]/.test(char)) e.preventDefault();
        });
    }

    // Allow only digits and max 10 for phone
    if (phoneInput) {
        phoneInput.addEventListener("input", function () {
            this.value = this.value.replace(/\D/g, '');
            if (this.value.length > 10) this.value = this.value.slice(0, 10);
        });
    }

    // Prevent negative salary
    if (salaryInput) {
        salaryInput.addEventListener("input", function () {
            if (this.value < 0) this.value = 0;
        });
    }

});