// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
function showConfirmation(event) {
    var isConfirmed = confirm("Are you sure you want to proceed?");
    if (isConfirmed) {
        // Do something
    } else {
        event.preventDefault();
        alert("Action cancelled.");
    }
}