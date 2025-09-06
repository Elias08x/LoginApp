document.getElementById('loginForm').addEventListener('submit', async function(e) {
    e.preventDefault();

    const username = document.getElementById('username').value;
    const password = document.getElementById('password').value;

    const response = await fetch('http://localhost:5000/api/login', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ username, password })
    });

    if (response.ok) {
        const result = await response.json();
        document.getElementById('message').textContent = result.message;
        document.getElementById('message').style.color = "green";
    } else {
        const error = await response.json();
        document.getElementById('message').textContent = error.message || "Innlogging feilet!";
        document.getElementById('message').style.color = "red";
    }
});
