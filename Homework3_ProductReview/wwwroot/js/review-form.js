// review-form.js
// Sends the review form on the product detail page (Views/Products/Details.cshtml)
// to POST /api/reviews as JSON, without reloading the page (AJAX with fetch).
// This file is complete; you only need to implement the API endpoint (Feature 1).
document.getElementById("review-form").addEventListener("submit", async function (e) {
    // Stop the browser from submitting the form in the normal way (page reload).
    e.preventDefault();

    // Build the request body. These property names must match the
    // properties of the class your POST action receives.
    const body = {
        productId: parseInt(document.getElementById("productId").value),
        visitorName: document.getElementById("visitorName").value,
        rating: parseInt(document.getElementById("rating").value),
        text: document.getElementById("text").value
    };

    const result = document.getElementById("review-result");

    try {
        // Send the request. Content-Type tells ASP.NET Core that the body is JSON.
        const response = await fetch("/api/reviews", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(body)
        });

        // Only the status code is used here: 201 means the review was saved.
        if (response.status === 201) {
            result.className = "alert alert-success";
            result.textContent = "Review saved (HTTP 201). Refresh the page to see it in the list.";
            this.reset();
        } else {
            result.className = "alert alert-danger";
            result.textContent = "Review was not saved (HTTP " + response.status + ").";
        }
    } catch (err) {
        // Network error (for example, the application is not running).
        result.className = "alert alert-danger";
        result.textContent = "Request failed: " + err;
    }
});
