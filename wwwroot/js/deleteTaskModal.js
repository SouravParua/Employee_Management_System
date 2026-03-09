function openDeleteTaskMode(taskId) {
    document.getElementById("deleteForm").action =
        "/EmpTaskReports/DeleteTask?taskId=" + taskId;

    var modal = new bootstrap.Modal(
        document.getElementById('deleteTaskModal')
    );
    modal.show();
}