const $ = id => document.getElementById(id);
async function show(url, options, target) {
    try {
        const response = await fetch(url, options);
        $(target).textContent = JSON.stringify(await response.json(), null, 2);
    } catch (error) {
        $(target).textContent = 'Błąd połączenia: ' + error.message;
    }
}
$('search').addEventListener('submit', event => {
    event.preventDefault();
    show('/api/search?name=' + encodeURIComponent($('name').value), {}, 'searchResult');
});
$('passwordForm').addEventListener('submit', event => {
    event.preventDefault();
    show('/api/password', { method: 'POST', headers: {'Content-Type': 'application/json'},
        body: JSON.stringify({password: $('password').value}) }, 'passwordResult');
});
$('commentForm').addEventListener('submit', event => {
    event.preventDefault();
    // LIVE 3: replace innerHTML with textContent.
    $('commentResult').innerHTML = $('comment').value;
});
