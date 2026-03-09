console.log("TaskTableReportView.js loaded");

function loadTasks(status, btn) {

    document.querySelectorAll('.btn-group button')
        .forEach(b => b.classList.remove('active'));

    if (btn) {
        btn.classList.add('active');
    }

    fetch('/EmpTaskReports/EmployeeTaskReportView?status=' + status)
        .then(res => res.text())
        .then(html => {
            document.getElementById('taskReportContainer').innerHTML = html;
        })
        .catch(err => console.error(err));
}

// DEFAULT LOAD → Pending
document.addEventListener("DOMContentLoaded", function () {
    const defaultBtn = document.querySelector('.btn-warning');
    if (defaultBtn) {
        loadTasks('Pending', defaultBtn);
    }
});
