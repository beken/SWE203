const searchBox = document.getElementById("searchBox");
const results = document.getElementById("searchResults");

async function searchMovies() {
    const q = searchBox.value.trim();
    if (q.length < 2) { results.innerHTML = ""; return; }

    const response = await fetch(`/api/movies/search?q=${encodeURIComponent(q)}`);
    const movies = await response.json();

    results.innerHTML = movies.map(m =>
        `<a href="/Movie/Details/${m.id}" class="list-group-item list-group-item-action">
            ${m.title} (${m.releaseYear})</a>`).join("");
}

//searchBox.addEventListener("input", searchMovies);
let timer;
searchBox.addEventListener("input", () => {
    clearTimeout(timer);                     // cancel the previous wait
    timer = setTimeout(searchMovies, 300);   // start a new 300 ms wait
});

// close the list when the user clicks somewhere else
document.addEventListener("click", e => {
    if (!searchBox.parentElement.contains(e.target)) results.innerHTML = "";
});